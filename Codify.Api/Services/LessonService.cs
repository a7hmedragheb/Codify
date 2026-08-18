using Codify.Api.Contracts.Lessons;
using Codify.Api.Contracts.LessonMaterials;
using Codify.Api.Contracts.LessonVideos;
using Codify.Api.Entities;
using Codify.Api.Errors;

namespace Codify.Api.Services;

// Orchestrates Cloudinary uploads/deletes (via IVideoService/IMaterialService)
// together with the DB writes for a Lesson's video and PDF materials.
public class LessonService : ILessonService
{
	private readonly ApplicationDbContext _context;
	private readonly IVideoService _videoService;
	private readonly IMaterialService _materialService;
	private readonly ILogger<LessonService> _logger;

	public LessonService(
		ApplicationDbContext context,
		IVideoService videoService,
		IMaterialService materialService,
		ILogger<LessonService> logger)
	{
		_context = context;
		_videoService = videoService;
		_materialService = materialService;
		_logger = logger;
	}

	public async Task<IEnumerable<LessonSummaryResponse>> GetByUnitAsync(Guid unitId, CancellationToken cancellationToken = default) =>
		await _context.Lessons
			.Where(l => l.UnitId == unitId)
			.OrderBy(l => l.Order)
			.ProjectToType<LessonSummaryResponse>()
			.ToListAsync(cancellationToken);

	public async Task<Result<LessonResponse>> GetAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var lesson = await _context.Lessons
			.Include(l => l.Materials)
			.SingleOrDefaultAsync(l => l.Id == id, cancellationToken);

		if (lesson is null)
			return Result.Failure<LessonResponse>(LessonErrors.LessonNotFound);

		return Result.Success(lesson.Adapt<LessonResponse>());
	}

	public async Task<Result<LessonResponse>> AddAsync(CreateLessonRequest request, CancellationToken cancellationToken = default)
	{
		var unitExists = await _context.Units.AnyAsync(u => u.Id == request.UnitId, cancellationToken);

		if (!unitExists)
			return Result.Failure<LessonResponse>(LessonErrors.UnitNotFound);

		var name = request.Name.Trim();

		var nameExists = await _context.Lessons
			.AnyAsync(l => l.UnitId == request.UnitId && l.Name == name, cancellationToken);

		if (nameExists)
			return Result.Failure<LessonResponse>(LessonErrors.DuplicatedName);

		var lesson = new Lesson
		{
			UnitId = request.UnitId,
			Name = name,
			Order = request.Order
		};

		await _context.Lessons.AddAsync(lesson, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success(new LessonResponse(lesson.Id, lesson.Name, lesson.Order, lesson.UnitId, lesson.VideoUrl, []));
	}

	public async Task<Result> UpdateAsync(Guid id, UpdateLessonRequest request, CancellationToken cancellationToken = default)
	{
		if (await _context.Lessons.SingleOrDefaultAsync(l => l.Id == id, cancellationToken) is not { } lesson)
			return Result.Failure(LessonErrors.LessonNotFound);

		var name = request.Name.Trim();

		var nameExists = await _context.Lessons
			.AnyAsync(l => l.UnitId == lesson.UnitId && l.Name == name && l.Id != id, cancellationToken);

		if (nameExists)
			return Result.Failure(LessonErrors.DuplicatedName);

		lesson.Name = name;
		lesson.Order = request.Order;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
	{
		if (await _context.Lessons
				.Include(l => l.Materials)
				.SingleOrDefaultAsync(l => l.Id == id, cancellationToken) is not { } lesson)
			return Result.Failure(LessonErrors.LessonNotFound);

		// The Assessment.LessonId -> Lesson FK is a Restrict delete, so this
		// would otherwise surface as a raw DB FK-violation exception instead
		// of a clean business error.
		var hasQuiz = await _context.Assessments.AnyAsync(a => a.LessonId == id, cancellationToken);

		if (hasQuiz)
			return Result.Failure(LessonErrors.HasQuiz);

		if (!string.IsNullOrEmpty(lesson.VideoPublicId))
		{
			try
			{
				await _videoService.DeleteAsync(lesson.VideoPublicId);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to delete video {PublicId} for lesson {LessonId}", lesson.VideoPublicId, lesson.Id);
			}
		}

		foreach (var material in lesson.Materials)
		{
			try
			{
				await _materialService.DeleteAsync(material.PublicId);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to delete material {PublicId} for lesson {LessonId}", material.PublicId, lesson.Id);
			}
		}

		var unitId = lesson.UnitId;

		_context.Lessons.Remove(lesson);
		await _context.SaveChangesAsync(cancellationToken);

		await ResequenceAsync(unitId, cancellationToken);

		return Result.Success();
	}

	public async Task<Result> ReorderAsync(Guid unitId, ReorderLessonsRequest request, CancellationToken cancellationToken = default)
	{
		var lessons = await _context.Lessons
			.Where(l => l.UnitId == unitId)
			.ToListAsync(cancellationToken);

		if (lessons.Count != request.OrderedLessonIds.Count ||
			lessons.Select(l => l.Id).Except(request.OrderedLessonIds).Any())
			return Result.Failure(LessonErrors.LessonNotFound);

		for (var i = 0; i < request.OrderedLessonIds.Count; i++)
		{
			var lesson = lessons.Single(l => l.Id == request.OrderedLessonIds[i]);
			lesson.Order = i + 1;
		}

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result<LessonVideoResponse>> UploadVideoAsync(Guid lessonId, IFormFile video, CancellationToken cancellationToken = default)
	{
		if (await _context.Lessons.SingleOrDefaultAsync(l => l.Id == lessonId, cancellationToken) is not { } lesson)
			return Result.Failure<LessonVideoResponse>(LessonErrors.LessonNotFound);

		// Upload the new video first; only delete the old one after the new
		// upload + DB save succeed, so we never leave the DB pointing at a
		// video that no longer exists in Cloudinary.
		var uploadResult = await _videoService.UploadAsync(video, $"Lessons/{lessonId}/Video", cancellationToken);

		var oldPublicId = lesson.VideoPublicId;

		lesson.VideoUrl = uploadResult.VideoUrl;
		lesson.VideoPublicId = uploadResult.PublicId;

		await _context.SaveChangesAsync(cancellationToken);

		if (!string.IsNullOrEmpty(oldPublicId))
		{
			try
			{
				await _videoService.DeleteAsync(oldPublicId);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to delete previous video {PublicId} for lesson {LessonId}", oldPublicId, lessonId);
			}
		}

		return Result.Success(new LessonVideoResponse(lesson.Id, lesson.VideoUrl));
	}

	public async Task<Result> DeleteVideoAsync(Guid lessonId, CancellationToken cancellationToken = default)
	{
		if (await _context.Lessons.SingleOrDefaultAsync(l => l.Id == lessonId, cancellationToken) is not { } lesson)
			return Result.Failure(LessonErrors.LessonNotFound);

		if (string.IsNullOrEmpty(lesson.VideoPublicId))
			return Result.Failure(LessonErrors.VideoNotFound);

		await _videoService.DeleteAsync(lesson.VideoPublicId);

		lesson.VideoUrl = null;
		lesson.VideoPublicId = null;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result<LessonMaterialResponse>> UploadMaterialAsync(Guid lessonId, IFormFile file, CancellationToken cancellationToken = default)
	{
		if (!await _context.Lessons.AnyAsync(l => l.Id == lessonId, cancellationToken))
			return Result.Failure<LessonMaterialResponse>(LessonErrors.LessonNotFound);

		var uploadResult = await _materialService.UploadAsync(file, $"Lessons/{lessonId}/Materials", cancellationToken);

		var material = new LessonMaterial
		{
			LessonId = lessonId,
			FileName = file.FileName,
			FileUrl = uploadResult.FileUrl,
			PublicId = uploadResult.PublicId,
			ContentType = file.ContentType
		};

		await _context.LessonMaterials.AddAsync(material, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success(material.Adapt<LessonMaterialResponse>());
	}

	public async Task<IEnumerable<LessonMaterialResponse>> GetMaterialsAsync(Guid lessonId, CancellationToken cancellationToken = default) =>
		await _context.LessonMaterials
			.Where(m => m.LessonId == lessonId)
			.OrderBy(m => m.CreatedAt)
			.ProjectToType<LessonMaterialResponse>()
			.ToListAsync(cancellationToken);

	public async Task<Result<LessonMaterialResponse>> GetMaterialAsync(Guid materialId, CancellationToken cancellationToken = default)
	{
		if (await _context.LessonMaterials.SingleOrDefaultAsync(m => m.Id == materialId, cancellationToken) is not { } material)
			return Result.Failure<LessonMaterialResponse>(LessonMaterialErrors.MaterialNotFound);

		return Result.Success(material.Adapt<LessonMaterialResponse>());
	}

	public async Task<Result> DeleteMaterialAsync(Guid materialId, CancellationToken cancellationToken = default)
	{
		if (await _context.LessonMaterials.SingleOrDefaultAsync(m => m.Id == materialId, cancellationToken) is not { } material)
			return Result.Failure(LessonMaterialErrors.MaterialNotFound);

		try
		{
			await _materialService.DeleteAsync(material.PublicId);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Failed to delete material {PublicId} from storage", material.PublicId);
			return Result.Failure(LessonMaterialErrors.DeleteFailed);
		}

		_context.LessonMaterials.Remove(material);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	// Keeps Order contiguous (1..N) after a deletion.
	private async Task ResequenceAsync(Guid unitId, CancellationToken cancellationToken)
	{
		var lessons = await _context.Lessons
			.Where(l => l.UnitId == unitId)
			.OrderBy(l => l.Order)
			.ToListAsync(cancellationToken);

		for (var i = 0; i < lessons.Count; i++)
			lessons[i].Order = i + 1;

		if (lessons.Count > 0)
			await _context.SaveChangesAsync(cancellationToken);
	}
}
