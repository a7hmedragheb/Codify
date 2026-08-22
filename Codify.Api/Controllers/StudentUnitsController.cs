using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

[Route("api/student/units")]
[ApiController]
[Authorize]
public class StudentUnitsController : ControllerBase
{
	private readonly IUnitAccessService _unitAccessService;

	public StudentUnitsController(IUnitAccessService unitAccessService)
	{
		_unitAccessService = unitAccessService;
	}

	[HttpGet]
	public async Task<IActionResult> GetAccessibleUnits(CancellationToken cancellationToken)
	{
		var units = await _unitAccessService.GetAccessibleUnitsAsync(User.GetUserId()!, cancellationToken);

		return Ok(units);
	}
}
