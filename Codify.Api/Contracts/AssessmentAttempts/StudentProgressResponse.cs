using Codify.Api.Entities;

namespace Codify.Api.Contracts.AssessmentAttempts;

// Progress is deliberately computed from AssessmentAttempt data only - there
// is no separate progress-tracking entity. This is the answer to
// "confirm Quiz Attempts is the source of truth for Student Progress":
// yes, this response IS that confirmation, not a placeholder for something
// else later.
public record StudentProgressResponse(
	int StudentCode,
	int TotalAttempts,
	int PassedAttempts,
	double AverageScorePercentage,
	IEnumerable<StudentProgressAssessmentResponse> Assessments
);

public record StudentProgressAssessmentResponse(
	Guid AssessmentId,
	string AssessmentTitle,
	AssessmentType Type,
	int AttemptsCount,
	double? BestPercentage,
	bool Passed
);
