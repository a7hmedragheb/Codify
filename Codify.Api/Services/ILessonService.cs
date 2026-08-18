using Codify.Api.Contracts.LessonMaterials;
using Codify.Api.Contracts.Lessons;
using Codify.Api.Contracts.LessonVideos;

namespace Codify.Api.Services;

public interface ILessonService
{
	Task<IEnumerable<LessonSummaryResponse>> GetByUnitAsync(Guid unitId, CancellationToken cancellationToken = default);
	Task<Result<LessonResponse>> GetAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Result<LessonResponse>> AddAsync(CreateLessonRequest request, CancellationToken cancellationToken = default);
	Task<Result> UpdateAsync(Guid id, UpdateLessonRequest request, CancellationToken cancellationToken = default);
	Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Result> ReorderAsync(Guid unitId, ReorderLessonsRequest request, CancellationToken cancellationToken = default);

	Task<Result<LessonVideoResponse>> UploadVideoAsync(Guid lessonId, IFormFile video, CancellationToken cancellationToken = default);
	Task<Result> DeleteVideoAsync(Guid lessonId, CancellationToken cancellationToken = default);

	Task<Result<LessonMaterialResponse>> UploadMaterialAsync(Guid lessonId, IFormFile file, CancellationToken cancellationToken = default);
	Task<IEnumerable<LessonMaterialResponse>> GetMaterialsAsync(Guid lessonId, CancellationToken cancellationToken = default);
	Task<Result<LessonMaterialResponse>> GetMaterialAsync(Guid materialId, CancellationToken cancellationToken = default);
	Task<Result> DeleteMaterialAsync(Guid materialId, CancellationToken cancellationToken = default);
}
