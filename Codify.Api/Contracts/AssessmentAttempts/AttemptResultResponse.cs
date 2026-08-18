namespace Codify.Api.Contracts.AssessmentAttempts;

public record AttemptResultResponse(
	Guid AttemptId,
	Guid AssessmentId,
	int Score,
	int TotalMarks,
	double Percentage,
	int PassingScore,
	bool IsPassed,
	DateTime? SubmittedAt
);
