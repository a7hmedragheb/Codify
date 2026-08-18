using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

// Student-facing: published assessments only, never exposes the answer key.
[Route("api/assessments")]
[ApiController]
[Authorize]
public class AssessmentsController : ControllerBase
{
	private readonly IAssessmentAttemptService _attemptService;

	public AssessmentsController(IAssessmentAttemptService attemptService)
	{
		_attemptService = attemptService;
	}

	[HttpGet("lessons/{lessonId}")]
	public async Task<IActionResult> GetByLesson([FromRoute] Guid lessonId, CancellationToken cancellationToken)
	{
		var result = await _attemptService.GetForStudentByLessonAsync(lessonId, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpGet("units/{unitId}")]
	public async Task<IActionResult> GetByUnit([FromRoute] Guid unitId, CancellationToken cancellationToken)
	{
		var result = await _attemptService.GetForStudentByUnitAsync(unitId, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpGet("comprehensive")]
	public async Task<IActionResult> GetComprehensiveExams(CancellationToken cancellationToken)
	{
		var exams = await _attemptService.GetPublishedComprehensiveExamsAsync(cancellationToken);

		return Ok(exams);
	}

	[HttpGet("{assessmentId}")]
	public async Task<IActionResult> Get([FromRoute] Guid assessmentId, CancellationToken cancellationToken)
	{
		var result = await _attemptService.GetForStudentAsync(assessmentId, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}
}
