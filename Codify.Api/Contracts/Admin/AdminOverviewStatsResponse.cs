namespace Codify.Api.Contracts.Admin;

public record AdminOverviewStatsResponse(
	int TotalStudents,
	int TotalCurriculums,
	int TotalUnits,
	int TotalLessons,
	int TotalAssessments,
	int PublishedAssessments,
	int TotalAttempts,
	int PassedAttempts,
	double OverallPassRate
);
