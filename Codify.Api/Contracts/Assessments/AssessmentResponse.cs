using Codify.Api.Entities;

namespace Codify.Api.Contracts.Assessments;

// Admin-facing detailed response - includes the answer key. Never expose
// this shape to students; use StudentAssessmentResponse instead.
public record AssessmentResponse(
	Guid Id,
	string Title,
	string? Description,
	AssessmentType Type,
	int TimeLimitMinutes,
	int PassingScore,
	int MaxAttempts,
	bool IsPublished,
	Guid? LessonId,
	Guid? UnitId,
	IEnumerable<Guid> UnitIds,
	IEnumerable<QuestionResponse> Questions
);
