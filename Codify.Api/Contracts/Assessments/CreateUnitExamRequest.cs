namespace Codify.Api.Contracts.Assessments;

public record CreateUnitExamRequest(
	string Title,
	string? Description,
	int TimeLimitMinutes,
	int PassingScore,
	int MaxAttempts
);
