using Codify.Api.Contracts.UnitAccess;

namespace Codify.Api.Services;

public interface IUnitAccessService
{
	// Centralized access rule (free unit OR active grant) - every
	// student-facing endpoint that guards protected Unit/Lesson content
	// must go through this instead of re-querying StudentUnitAccess itself.
	Task<bool> HasAccessAsync(string userId, Guid unitId, CancellationToken cancellationToken = default);

	Task<Result<UnitAccessResponse>> GrantAccessAsync(Guid unitId, int studentCode, string grantedByUserId, CancellationToken cancellationToken = default);
	Task<Result> RevokeAccessAsync(Guid unitId, int studentCode, CancellationToken cancellationToken = default);
	Task<Result<UnitAccessResponse>> CheckAccessAsync(Guid unitId, int studentCode, CancellationToken cancellationToken = default);
	Task<IEnumerable<StudentUnitResponse>> GetAccessibleUnitsAsync(string userId, CancellationToken cancellationToken = default);
}
