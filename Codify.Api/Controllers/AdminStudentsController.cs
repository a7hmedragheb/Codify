using Codify.Api.Contracts.Students;
using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

[Route("api/admin/students")]
[ApiController]
[Authorize(Roles = DefaultRoles.Admin.Name)]
public class AdminStudentsController : ControllerBase
{
	private readonly IUserService _userService;
	private readonly IAssessmentAttemptService _attemptService;

	public AdminStudentsController(IUserService userService, IAssessmentAttemptService attemptService)
	{
		_userService = userService;
		_attemptService = attemptService;
	}

	[HttpGet("")]
	public async Task<IActionResult> GetStudents([FromQuery] StudentsQueryRequest request, CancellationToken cancellationToken)
	{
		var result = await _userService.GetStudentsAsync(request, cancellationToken);

		return Ok(result);
	}

	[HttpGet("{studentCode}")]
	public async Task<IActionResult> GetByCode([FromRoute] int studentCode, CancellationToken cancellationToken)
	{
		var result = await _userService.GetStudentByCodeAsync(studentCode, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	// Backend Requirements P0 #4 - Student Progress, computed from
	// AssessmentAttempt data (see AssessmentAttemptService.GetStudentProgressAsync).
	[HttpGet("{studentCode}/progress")]
	public async Task<IActionResult> GetProgress([FromRoute] int studentCode, CancellationToken cancellationToken)
	{
		var result = await _attemptService.GetStudentProgressAsync(studentCode, cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}
}
