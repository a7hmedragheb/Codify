using Codify.Api.Entities;

namespace Codify.Api.Contracts.Assessments;

public record AssessmentSummaryResponse(
	Guid Id,
	string Title,
	AssessmentType Type,
	bool IsPublished,
	int QuestionsCount
);
