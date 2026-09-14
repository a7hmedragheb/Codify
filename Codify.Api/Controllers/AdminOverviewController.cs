using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

[Route("api/admin/overview-stats")]
[ApiController]
[Authorize(Roles = DefaultRoles.Admin.Name)]
public class AdminOverviewController : ControllerBase
{
	private readonly IAdminOverviewService _overviewService;

	public AdminOverviewController(IAdminOverviewService overviewService)
	{
		_overviewService = overviewService;
	}

	[HttpGet]
	public async Task<IActionResult> Get(CancellationToken cancellationToken)
	{
		var stats = await _overviewService.GetOverviewStatsAsync(cancellationToken);

		return Ok(stats);
	}
}
