using Codify.Api.Contracts.Lessons;
using Codify.Api.Contracts.LessonMaterials;
using Codify.Api.Contracts.LessonVideos;
using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = DefaultRoles.Admin.Name)]
public class LessonsController : ControllerBase
{
	private readonly ILessonService _lessonService;

	public LessonsController(ILessonService lessonService)
	{
		_lessonService = lessonService;
	}

	[HttpGet("by-unit/{unitId}")]
	public async Task<IActionResult> GetByUnit([FromRoute] Guid unitId, CancellationToken cancellationToken)
	{
		var lessons = await _lessonService.GetByUnitAsync(unitId, cancellationToken);

		return Ok(lessons);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _lessonService.GetAsync(id, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpPost("")]
	public async Task<IActionResult> Add([FromBody] CreateLessonRequest request, CancellationToken cancellationToken)
	{
		var result = await _lessonService.AddAsync(request, cancellationToken);

		return result.IsSuccess
			? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
			: result.ToProblem();
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateLessonRequest request, CancellationToken cancellationToken)
	{
		var result = await _lessonService.UpdateAsync(id, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _lessonService.DeleteAsync(id, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPut("reorder/{unitId}")]
	public async Task<IActionResult> Reorder([FromRoute] Guid unitId, [FromBody] ReorderLessonsRequest request, CancellationToken cancellationToken)
	{
		var result = await _lessonService.ReorderAsync(unitId, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPost("{id}/video")]
	public async Task<IActionResult> UploadVideo([FromRoute] Guid id, [FromForm] UploadLessonVideoRequest request, CancellationToken cancellationToken)
	{
		var result = await _lessonService.UploadVideoAsync(id, request.Video, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpDelete("{id}/video")]
	public async Task<IActionResult> DeleteVideo([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _lessonService.DeleteVideoAsync(id, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPost("{id}/materials")]
	public async Task<IActionResult> UploadMaterial([FromRoute] Guid id, [FromForm] UploadLessonMaterialRequest request, CancellationToken cancellationToken)
	{
		var result = await _lessonService.UploadMaterialAsync(id, request.File, cancellationToken);

		return result.IsSuccess
			? CreatedAtAction(nameof(GetMaterial), new { materialId = result.Value.Id }, result.Value)
			: result.ToProblem();
	}

	[HttpGet("{id}/materials")]
	public async Task<IActionResult> GetMaterials([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var materials = await _lessonService.GetMaterialsAsync(id, cancellationToken);

		return Ok(materials);
	}

	[HttpGet("materials/{materialId}")]
	public async Task<IActionResult> GetMaterial([FromRoute] Guid materialId, CancellationToken cancellationToken)
	{
		var result = await _lessonService.GetMaterialAsync(materialId, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpDelete("materials/{materialId}")]
	public async Task<IActionResult> DeleteMaterial([FromRoute] Guid materialId, CancellationToken cancellationToken)
	{
		var result = await _lessonService.DeleteMaterialAsync(materialId, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}
}
