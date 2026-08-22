using Codify.Api.Contracts.UnitAccess;
using Codify.Api.Entities;
using Codify.Api.Errors;

namespace Codify.Api.Services;

public class UnitAccessService : IUnitAccessService
{
	private readonly ApplicationDbContext _context;
	private readonly UserManager<ApplicationUser> _userManager;

	public UnitAccessService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
	{
		_context = context;
		_userManager = userManager;
	}

	public async Task<bool> HasAccessAsync(string userId, Guid unitId, CancellationToken cancellationToken = default)
	{
		var unit = await _context.Units.SingleOrDefaultAsync(u => u.Id == unitId, cancellationToken);

		// No such unit -> nothing to grant access to.
		if (unit is null)
			return false;

		// Free units never need a StudentUnitAccess row - and none should
		// ever be created for one (see GrantAccessAsync - it never checks
		// Price, granting a free unit is simply pointless, not forbidden).
		if (unit.Price == 0)
			return true;

		return await _context.StudentUnitAccesses
			.AnyAsync(a => a.UserId == userId && a.UnitId == unitId && a.IsActive, cancellationToken);
	}

	public async Task<Result<UnitAccessResponse>> GrantAccessAsync(Guid unitId, int studentCode, string grantedByUserId, CancellationToken cancellationToken = default)
	{
		var unitExists = await _context.Units.AnyAsync(u => u.Id == unitId, cancellationToken);

		if (!unitExists)
			return Result.Failure<UnitAccessResponse>(UnitErrors.UnitNotFound);

		var student = await _userManager.Users.SingleOrDefaultAsync(u => u.Code == studentCode, cancellationToken);

		if (student is null)
			return Result.Failure<UnitAccessResponse>(StudentUnitAccessErrors.StudentNotFound);

		var isStudent = await _userManager.IsInRoleAsync(student, DefaultRoles.Member.Name);

		if (!isStudent)
			return Result.Failure<UnitAccessResponse>(StudentUnitAccessErrors.StudentNotEligible);

		var alreadyHasAccess = await _context.StudentUnitAccesses
			.AnyAsync(a => a.UserId == student.Id && a.UnitId == unitId && a.IsActive, cancellationToken);

		if (alreadyHasAccess)
			return Result.Failure<UnitAccessResponse>(StudentUnitAccessErrors.AlreadyHasAccess);

		var access = new StudentUnitAccess
		{
			UserId = student.Id,
			UnitId = unitId,
			GrantedAt = DateTime.UtcNow,
			GrantedById = grantedByUserId,
			IsActive = true
		};

		await _context.StudentUnitAccesses.AddAsync(access, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success(new UnitAccessResponse(studentCode, unitId, true, access.GrantedAt, access.GrantedById));
	}

	public async Task<Result> RevokeAccessAsync(Guid unitId, int studentCode, CancellationToken cancellationToken = default)
	{
		var unitExists = await _context.Units.AnyAsync(u => u.Id == unitId, cancellationToken);

		if (!unitExists)
			return Result.Failure(UnitErrors.UnitNotFound);

		var student = await _userManager.Users.SingleOrDefaultAsync(u => u.Code == studentCode, cancellationToken);

		if (student is null)
			return Result.Failure(StudentUnitAccessErrors.StudentNotFound);

		var access = await _context.StudentUnitAccesses
			.SingleOrDefaultAsync(a => a.UserId == student.Id && a.UnitId == unitId && a.IsActive, cancellationToken);

		if (access is null)
			return Result.Failure(StudentUnitAccessErrors.AccessNotFound);

		// Soft revoke only - the row stays for history, per spec.
		access.IsActive = false;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result<UnitAccessResponse>> CheckAccessAsync(Guid unitId, int studentCode, CancellationToken cancellationToken = default)
	{
		var unitExists = await _context.Units.AnyAsync(u => u.Id == unitId, cancellationToken);

		if (!unitExists)
			return Result.Failure<UnitAccessResponse>(UnitErrors.UnitNotFound);

		var student = await _userManager.Users.SingleOrDefaultAsync(u => u.Code == studentCode, cancellationToken);

		if (student is null)
			return Result.Failure<UnitAccessResponse>(StudentUnitAccessErrors.StudentNotFound);

		// Most recent record for this pair (active or not), so an admin
		// checking a since-revoked student still sees when/by-whom the
		// original grant happened instead of just "no access, no history".
		var access = await _context.StudentUnitAccesses
			.Where(a => a.UserId == student.Id && a.UnitId == unitId)
			.OrderByDescending(a => a.GrantedAt)
			.FirstOrDefaultAsync(cancellationToken);

		var hasAccess = access?.IsActive ?? false;

		return Result.Success(new UnitAccessResponse(studentCode, unitId, hasAccess, access?.GrantedAt, access?.GrantedById));
	}

	public async Task<IEnumerable<StudentUnitResponse>> GetAccessibleUnitsAsync(string userId, CancellationToken cancellationToken = default) =>
		await _context.Units
			.Where(u => u.Price == 0 || _context.StudentUnitAccesses.Any(a => a.UserId == userId && a.UnitId == u.Id && a.IsActive))
			.OrderBy(u => u.Order)
			.ProjectToType<StudentUnitResponse>()
			.ToListAsync(cancellationToken);
}
