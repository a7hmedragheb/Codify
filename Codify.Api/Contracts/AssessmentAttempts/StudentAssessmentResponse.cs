using Codify.Api.Entities;

namespace Codify.Api.Contracts.AssessmentAttempts;

public record StudentAssessmentResponse(
	Guid Id,
	string Title,
	string? Description,
	AssessmentType Type,
	int TimeLimitMinutes,
	int PassingScore,
	IEnumerable<StudentQuestionResponse> Questions
);
