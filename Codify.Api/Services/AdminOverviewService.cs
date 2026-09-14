using Codify.Api.Contracts.Admin;
using Codify.Api.Entities;

namespace Codify.Api.Services;

// Cross-entity read model for the admin dashboard KPI cards. Deliberately
// its own small service (mirrors the one-service-per-bounded-concern
// pattern already used for Curriculum/Unit/Lesson/Assessment/UnitAccess)
// rather than bolted onto any single existing service, since nothing here
// is owned by one entity.
public class AdminOverviewService : IAdminOverviewService
{
	private readonly ApplicationDbContext _context;

	public AdminOverviewService(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<AdminOverviewStatsResponse> GetOverviewStatsAsync(CancellationToken cancellationToken = default)
	{
		var totalStudents = await (
			from u in _context.Users
			join ur in _context.UserRoles on u.Id equals ur.UserId
			join r in _context.Roles on ur.RoleId equals r.Id
			where r.Name == DefaultRoles.Member.Name
			select u.Id
		).Distinct().CountAsync(cancellationToken);

		var totalCurriculums = await _context.Curriculums.CountAsync(cancellationToken);
		var totalUnits = await _context.Units.CountAsync(cancellationToken);
		var totalLessons = await _context.Lessons.CountAsync(cancellationToken);
		var totalAssessments = await _context.Assessments.CountAsync(cancellationToken);
		var publishedAssessments = await _context.Assessments.CountAsync(a => a.IsPublished, cancellationToken);

		// Counted directly in SQL rather than materializing attempts, since
		// this table can grow large and none of the raw rows are needed here.
		var totalAttempts = await _context.AssessmentAttempts
			.CountAsync(a => a.Status != AttemptStatus.InProgress, cancellationToken);

		var passedAttempts = await _context.AssessmentAttempts
			.CountAsync(a => a.Status != AttemptStatus.InProgress && a.IsPassed, cancellationToken);

		var overallPassRate = totalAttempts > 0
			? Math.Round(passedAttempts / (double)totalAttempts * 100, 2)
			: 0;

		return new AdminOverviewStatsResponse(
			totalStudents,
			totalCurriculums,
			totalUnits,
			totalLessons,
			totalAssessments,
			publishedAssessments,
			totalAttempts,
			passedAttempts,
			overallPassRate
		);
	}
}
