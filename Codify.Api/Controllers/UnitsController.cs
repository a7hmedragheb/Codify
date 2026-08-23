using Codify.Api.Contracts.Units;
using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = DefaultRoles.Admin.Name)]
public class UnitsController : ControllerBase
{
	private readonly IUnitService _unitService;

	public UnitsController(IUnitService unitService)
	{
		_unitService = unitService;
	}

	[HttpGet("by-curriculum/{curriculumId}")]
	public async Task<IActionResult> GetByCurriculum([FromRoute] Guid curriculumId, CancellationToken cancellationToken)
	{
		var result = await _unitService.GetByCurriculumAsync(curriculumId, cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

	[HttpGet("{id}")]
	public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _unitService.GetAsync(id, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpPost("")]
	public async Task<IActionResult> Add([FromBody] CreateUnitRequest request, CancellationToken cancellationToken)
	{
		var result = await _unitService.AddAsync(request, cancellationToken);

		return result.IsSuccess
			? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
			: result.ToProblem();
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateUnitRequest request, CancellationToken cancellationToken)
	{
		var result = await _unitService.UpdateAsync(id, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _unitService.DeleteAsync(id, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPut("reorder/{curriculumId}")]
	public async Task<IActionResult> Reorder([FromRoute] Guid curriculumId, [FromBody] ReorderUnitsRequest request, CancellationToken cancellationToken)
	{
		var result = await _unitService.ReorderAsync(curriculumId, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}
}
