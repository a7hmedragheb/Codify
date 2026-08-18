using Codify.Api.Contracts.Assessments;

namespace Codify.Api.Services;

public interface IAssessmentService
{
	Task<Result<AssessmentResponse>> GetAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Result<AssessmentResponse>> GetByLessonAsync(Guid lessonId, CancellationToken cancellationToken = default);
	Task<Result<AssessmentResponse>> GetByUnitAsync(Guid unitId, CancellationToken cancellationToken = default);
	Task<IEnumerable<AssessmentSummaryResponse>> GetComprehensiveExamsAsync(CancellationToken cancellationToken = default);

	Task<Result<AssessmentResponse>> CreateLessonQuizAsync(Guid lessonId, CreateLessonQuizRequest request, CancellationToken cancellationToken = default);
	Task<Result<AssessmentResponse>> CreateUnitExamAsync(Guid unitId, CreateUnitExamRequest request, CancellationToken cancellationToken = default);
	Task<Result<AssessmentResponse>> CreateComprehensiveExamAsync(CreateComprehensiveExamRequest request, CancellationToken cancellationToken = default);

	Task<Result> UpdateAsync(Guid id, UpdateAssessmentRequest request, CancellationToken cancellationToken = default);
	Task<Result> UpdateComprehensiveExamUnitsAsync(Guid id, UpdateComprehensiveExamUnitsRequest request, CancellationToken cancellationToken = default);
	Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

	Task<Result> PublishAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Result> UnpublishAsync(Guid id, CancellationToken cancellationToken = default);
}
