using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

[Route("api/admin/units/{unitId}/students/{studentCode}/access")]
[ApiController]
[Authorize(Roles = DefaultRoles.Admin.Name)]
public class AdminUnitAccessController : ControllerBase
{
	private readonly IUnitAccessService _unitAccessService;

	public AdminUnitAccessController(IUnitAccessService unitAccessService)
	{
		_unitAccessService = unitAccessService;
	}

	[HttpPost]
	public async Task<IActionResult> Grant([FromRoute] Guid unitId, [FromRoute] int studentCode, CancellationToken cancellationToken)
	{
		var result = await _unitAccessService.GrantAccessAsync(unitId, studentCode, User.GetUserId()!, cancellationToken);

		return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
	}

	[HttpDelete]
	public async Task<IActionResult> Revoke([FromRoute] Guid unitId, [FromRoute] int studentCode, CancellationToken cancellationToken)
	{
		var result = await _unitAccessService.RevokeAccessAsync(unitId, studentCode, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpGet]
	public async Task<IActionResult> Check([FromRoute] Guid unitId, [FromRoute] int studentCode, CancellationToken cancellationToken)
	{
		var result = await _unitAccessService.CheckAccessAsync(unitId, studentCode, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}
}
