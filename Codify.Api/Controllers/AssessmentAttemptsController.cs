using Codify.Api.Contracts.AssessmentAttempts;
using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

// Student-facing: starting/submitting attempts and viewing own history only.
[Route("api/assessments")]
[ApiController]
[Authorize]
public class AssessmentAttemptsController : ControllerBase
{
	private readonly IAssessmentAttemptService _attemptService;

	public AssessmentAttemptsController(IAssessmentAttemptService attemptService)
	{
		_attemptService = attemptService;
	}

	[HttpPost("{assessmentId}/attempts")]
	public async Task<IActionResult> StartAttempt([FromRoute] Guid assessmentId, CancellationToken cancellationToken)
	{
		var result = await _attemptService.StartAttemptAsync(assessmentId, User.GetUserId()!, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpPost("attempts/{attemptId}/submit")]
	public async Task<IActionResult> SubmitAttempt([FromRoute] Guid attemptId, [FromBody] SubmitAttemptRequest request, CancellationToken cancellationToken)
	{
		var result = await _attemptService.SubmitAttemptAsync(attemptId, User.GetUserId()!, request, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpGet("{assessmentId}/attempts")]
	public async Task<IActionResult> GetHistory([FromRoute] Guid assessmentId, CancellationToken cancellationToken)
	{
		var history = await _attemptService.GetAttemptHistoryAsync(assessmentId, User.GetUserId()!, cancellationToken);

		return Ok(history);
	}
}
