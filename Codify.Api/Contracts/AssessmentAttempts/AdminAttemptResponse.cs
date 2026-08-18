using Codify.Api.Entities;

namespace Codify.Api.Contracts.AssessmentAttempts;

public record AdminAttemptResponse(
	Guid AttemptId,
	string UserId,
	string UserFullName,
	string UserEmail,
	int AttemptNumber,
	AttemptStatus Status,
	int Score,
	int TotalMarks,
	double Percentage,
	bool IsPassed,
	DateTime StartedAt,
	DateTime? SubmittedAt
);
