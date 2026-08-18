namespace Codify.Api.Contracts.Assessments;

public record UpdateAssessmentRequest(
	string Title,
	string? Description,
	int TimeLimitMinutes,
	int PassingScore,
	int MaxAttempts
);
