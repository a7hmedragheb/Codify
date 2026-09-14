using Codify.Api.Contracts.AssessmentAttempts;
using Codify.Api.Contracts.Assessments;

namespace Codify.Api.Services;

public interface IAssessmentAttemptService
{
	Task<Result<StudentAssessmentResponse>> GetForStudentAsync(Guid assessmentId, CancellationToken cancellationToken = default);
	Task<Result<StudentAssessmentResponse>> GetForStudentByLessonAsync(Guid lessonId, CancellationToken cancellationToken = default);
	Task<Result<StudentAssessmentResponse>> GetForStudentByUnitAsync(Guid unitId, CancellationToken cancellationToken = default);
	Task<IEnumerable<AssessmentSummaryResponse>> GetPublishedComprehensiveExamsAsync(CancellationToken cancellationToken = default);

	Task<Result<StartAttemptResponse>> StartAttemptAsync(Guid assessmentId, string userId, CancellationToken cancellationToken = default);
	Task<Result<AttemptResultResponse>> SubmitAttemptAsync(Guid attemptId, string userId, SubmitAttemptRequest request, CancellationToken cancellationToken = default);
	Task<IEnumerable<AttemptHistoryResponse>> GetAttemptHistoryAsync(Guid assessmentId, string userId, CancellationToken cancellationToken = default);
	Task<Result<IEnumerable<AdminAttemptResponse>>> GetAdminAttemptsAsync(Guid assessmentId, CancellationToken cancellationToken = default);

	// NEW - Backend Requirements P0 #4 (Student Progress).
	Task<Result<StudentProgressResponse>> GetStudentProgressAsync(int studentCode, CancellationToken cancellationToken = default);
}
