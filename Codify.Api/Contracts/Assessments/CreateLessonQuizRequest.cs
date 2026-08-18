namespace Codify.Api.Contracts.Assessments;

public record CreateLessonQuizRequest(
	string Title,
	string? Description,
	int TimeLimitMinutes,
	int PassingScore,
	int MaxAttempts
);
