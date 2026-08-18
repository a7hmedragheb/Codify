namespace Codify.Api.Contracts.AssessmentAttempts;

public record StartAttemptResponse(
	Guid AttemptId,
	Guid AssessmentId,
	int AttemptNumber,
	DateTime StartedAt,
	DateTime ExpiresAt,
	int TimeLimitMinutes
);
