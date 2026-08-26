using Codify.Api.Contracts.Lessons;
using Codify.Api.Contracts.LessonMaterials;
using Codify.Api.Contracts.LessonVideos;
using Codify.Api.Errors;
using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

// Class-level [Authorize] only (any authenticated user) because Get/GetByUnit
// are shared with students - every mutating/admin-only action below carries
// its own explicit [Authorize(Roles = Admin)] instead.
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LessonsController : ControllerBase
{
	private readonly ILessonService _lessonService;
	private readonly IUnitAccessService _unitAccessService;

	public LessonsController(ILessonService lessonService, IUnitAccessService unitAccessService)
	{
		_lessonService = lessonService;
		_unitAccessService = unitAccessService;
	}

	[HttpGet("by-unit/{unitId}")]
    
    public async Task<IActionResult> GetByUnit([FromRoute] Guid unitId, CancellationToken cancellationToken)
	{
		if (!User.IsInRole(DefaultRoles.Admin.Name))
		{
			var hasAccess = await _unitAccessService.HasAccessAsync(User.GetUserId()!, unitId, cancellationToken);

			if (!hasAccess)
				return Result.Failure(StudentUnitAccessErrors.UnitAccessDenied).ToProblem();
		}

		var lessons = await _lessonService.GetByUnitAsync(unitId, cancellationToken);

		return Ok(lessons);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _lessonService.GetAsync(id, cancellationToken);

		if (!result.IsSuccess)
			return result.ToProblem();

		if (!User.IsInRole(DefaultRoles.Admin.Name))
		{
			var hasAccess = await _unitAccessService.HasAccessAsync(User.GetUserId()!, result.Value.UnitId, cancellationToken);

			if (!hasAccess)
				return Result.Failure(StudentUnitAccessErrors.UnitAccessDenied).ToProblem();
		}

		return Ok(result.Value);
	}

	[HttpPost("")]
	[Authorize(Roles = DefaultRoles.Admin.Name)]
	public async Task<IActionResult> Add([FromBody] CreateLessonRequest request, CancellationToken cancellationToken)
	{
		var result = await _lessonService.AddAsync(request, cancellationToken);

		return result.IsSuccess
			? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
			: result.ToProblem();
	}

	[HttpPut("{id}")]
	[Authorize(Roles = DefaultRoles.Admin.Name)]
	public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateLessonRequest request, CancellationToken cancellationToken)
	{
		var result = await _lessonService.UpdateAsync(id, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpDelete("{id}")]
	[Authorize(Roles = DefaultRoles.Admin.Name)]
	public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _lessonService.DeleteAsync(id, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPut("reorder/{unitId}")]
	[Authorize(Roles = DefaultRoles.Admin.Name)]
	public async Task<IActionResult> Reorder([FromRoute] Guid unitId, [FromBody] ReorderLessonsRequest request, CancellationToken cancellationToken)
	{
		var result = await _lessonService.ReorderAsync(unitId, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPost("{id}/video")]
	[Authorize(Roles = DefaultRoles.Admin.Name)]
	public async Task<IActionResult> UploadVideo([FromRoute] Guid id, [FromForm] UploadLessonVideoRequest request, CancellationToken cancellationToken)
	{
		var result = await _lessonService.UploadVideoAsync(id, request.Video, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpDelete("{id}/video")]
	[Authorize(Roles = DefaultRoles.Admin.Name)]
	public async Task<IActionResult> DeleteVideo([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _lessonService.DeleteVideoAsync(id, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPost("{id}/materials")]
	[Authorize(Roles = DefaultRoles.Admin.Name)]
	public async Task<IActionResult> UploadMaterial([FromRoute] Guid id, [FromForm] UploadLessonMaterialRequest request, CancellationToken cancellationToken)
	{
		var result = await _lessonService.UploadMaterialAsync(id, request.File, cancellationToken);

		return result.IsSuccess
			? CreatedAtAction(nameof(GetMaterial), new { materialId = result.Value.Id }, result.Value)
			: result.ToProblem();
	}

	[HttpGet("{id}/materials")]
	[Authorize(Roles = DefaultRoles.Admin.Name)]
	public async Task<IActionResult> GetMaterials([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var materials = await _lessonService.GetMaterialsAsync(id, cancellationToken);

		return Ok(materials);
	}

	[HttpGet("materials/{materialId}")]
	[Authorize(Roles = DefaultRoles.Admin.Name)]
	public async Task<IActionResult> GetMaterial([FromRoute] Guid materialId, CancellationToken cancellationToken)
	{
		var result = await _lessonService.GetMaterialAsync(materialId, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpDelete("materials/{materialId}")]
	[Authorize(Roles = DefaultRoles.Admin.Name)]
	public async Task<IActionResult> DeleteMaterial([FromRoute] Guid materialId, CancellationToken cancellationToken)
	{
		var result = await _lessonService.DeleteMaterialAsync(materialId, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}
}
