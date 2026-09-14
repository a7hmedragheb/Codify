using Codify.Api.Contracts.Admin;

namespace Codify.Api.Services;

public interface IAdminOverviewService
{
	Task<AdminOverviewStatsResponse> GetOverviewStatsAsync(CancellationToken cancellationToken = default);
}
