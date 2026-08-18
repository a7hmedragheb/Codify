using Codify.Api.Entities;

namespace Codify.Api.Contracts.AssessmentAttempts;

public record AttemptHistoryResponse(
	Guid AttemptId,
	int AttemptNumber,
	AttemptStatus Status,
	int Score,
	int TotalMarks,
	double Percentage,
	bool IsPassed,
	DateTime StartedAt,
	DateTime? SubmittedAt
);
