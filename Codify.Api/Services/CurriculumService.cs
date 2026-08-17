using Codify.Api.Contracts.Curriculums;
using Codify.Api.Entities;
using Codify.Api.Errors;

namespace Codify.Api.Services;

public class CurriculumService : ICurriculumService
{
	private readonly ApplicationDbContext _context;

	public CurriculumService(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<IEnumerable<CurriculumSummaryResponse>> GetAllAsync(CancellationToken cancellationToken = default) =>
		await _context.Curriculums
			.Select(c => new CurriculumSummaryResponse(c.Id, c.Name, c.Units.Count))
			.ToListAsync(cancellationToken);

	public async Task<Result<CurriculumResponse>> GetAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var curriculum = await _context.Curriculums
			.Include(c => c.Units.OrderBy(u => u.Order))
			.SingleOrDefaultAsync(c => c.Id == id, cancellationToken);

		if (curriculum is null)
			return Result.Failure<CurriculumResponse>(CurriculumErrors.CurriculumNotFound);

		return Result.Success(curriculum.Adapt<CurriculumResponse>());
	}

	public async Task<Result<CurriculumResponse>> AddAsync(CreateCurriculumRequest request, CancellationToken cancellationToken = default)
	{
		var name = request.Name.Trim();

		var nameExists = await _context.Curriculums.AnyAsync(c => c.Name == name, cancellationToken);

		if (nameExists)
			return Result.Failure<CurriculumResponse>(CurriculumErrors.DuplicatedName);

		var curriculum = new Curriculum
		{
			Name = name
		};

		await _context.Curriculums.AddAsync(curriculum, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success(new CurriculumResponse(curriculum.Id, curriculum.Name, []));
	}

	public async Task<Result> UpdateAsync(Guid id, UpdateCurriculumRequest request, CancellationToken cancellationToken = default)
	{
		if (await _context.Curriculums.SingleOrDefaultAsync(c => c.Id == id, cancellationToken) is not { } curriculum)
			return Result.Failure(CurriculumErrors.CurriculumNotFound);

		var name = request.Name.Trim();

		var nameExists = await _context.Curriculums.AnyAsync(c => c.Name == name && c.Id != id, cancellationToken);

		if (nameExists)
			return Result.Failure(CurriculumErrors.DuplicatedName);

		curriculum.Name = name;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
	{
		if (await _context.Curriculums
				.Include(c => c.Units)
				.SingleOrDefaultAsync(c => c.Id == id, cancellationToken) is not { } curriculum)
			return Result.Failure(CurriculumErrors.CurriculumNotFound);

		if (curriculum.Units.Count > 0)
			return Result.Failure(CurriculumErrors.HasUnits);

		_context.Curriculums.Remove(curriculum);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}
}
