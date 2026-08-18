namespace Codify.Api.Contracts.Assessments;

public record CreateComprehensiveExamRequest(
	string Title,
	string? Description,
	int TimeLimitMinutes,
	int PassingScore,
	int MaxAttempts,
	IReadOnlyList<Guid> UnitIds
);
