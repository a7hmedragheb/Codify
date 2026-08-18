using Codify.Api.Contracts.Assessments;
using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

[Route("api/admin/assessments")]
[ApiController]
[Authorize(Roles = DefaultRoles.Admin.Name)]
public class AdminAssessmentsController : ControllerBase
{
	private readonly IAssessmentService _assessmentService;
	private readonly IAssessmentAttemptService _attemptService;

	public AdminAssessmentsController(IAssessmentService assessmentService, IAssessmentAttemptService attemptService)
	{
		_assessmentService = assessmentService;
		_attemptService = attemptService;
	}

	[HttpPost("/api/admin/lessons/{lessonId}/quiz")]
	public async Task<IActionResult> CreateLessonQuiz([FromRoute] Guid lessonId, [FromBody] CreateLessonQuizRequest request, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.CreateLessonQuizAsync(lessonId, request, cancellationToken);

		return result.IsSuccess
			? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
			: result.ToProblem();
	}

	[HttpGet("/api/admin/lessons/{lessonId}/quiz")]
	public async Task<IActionResult> GetByLesson([FromRoute] Guid lessonId, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.GetByLessonAsync(lessonId, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpPost("/api/admin/units/{unitId}/exam")]
	public async Task<IActionResult> CreateUnitExam([FromRoute] Guid unitId, [FromBody] CreateUnitExamRequest request, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.CreateUnitExamAsync(unitId, request, cancellationToken);

		return result.IsSuccess
			? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
			: result.ToProblem();
	}

	[HttpGet("/api/admin/units/{unitId}/exam")]
	public async Task<IActionResult> GetByUnit([FromRoute] Guid unitId, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.GetByUnitAsync(unitId, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpPost("comprehensive")]
	public async Task<IActionResult> CreateComprehensiveExam([FromBody] CreateComprehensiveExamRequest request, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.CreateComprehensiveExamAsync(request, cancellationToken);

		return result.IsSuccess
			? CreatedAtAction(nameof(Get), new { id = result.Value.Id }, result.Value)
			: result.ToProblem();
	}

	[HttpGet("comprehensive")]
	public async Task<IActionResult> GetComprehensiveExams(CancellationToken cancellationToken)
	{
		var exams = await _assessmentService.GetComprehensiveExamsAsync(cancellationToken);

		return Ok(exams);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.GetAsync(id, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateAssessmentRequest request, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.UpdateAsync(id, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPut("{id}/units")]
	public async Task<IActionResult> UpdateComprehensiveExamUnits([FromRoute] Guid id, [FromBody] UpdateComprehensiveExamUnitsRequest request, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.UpdateComprehensiveExamUnitsAsync(id, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.DeleteAsync(id, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPost("{id}/publish")]
	public async Task<IActionResult> Publish([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.PublishAsync(id, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPost("{id}/unpublish")]
	public async Task<IActionResult> Unpublish([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _assessmentService.UnpublishAsync(id, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpGet("{id}/attempts")]
	public async Task<IActionResult> GetAttempts([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _attemptService.GetAdminAttemptsAsync(id, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}
}
