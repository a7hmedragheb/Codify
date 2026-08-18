using Codify.Api.Contracts.Answers;
using Codify.Api.Contracts.Questions;
using Codify.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Codify.Api.Controllers;

[Route("api/admin")]
[ApiController]
[Authorize(Roles = DefaultRoles.Admin.Name)]
public class AdminQuestionsController : ControllerBase
{
	private readonly IQuestionService _questionService;

	public AdminQuestionsController(IQuestionService questionService)
	{
		_questionService = questionService;
	}

	[HttpPost("assessments/{assessmentId}/questions")]
	public async Task<IActionResult> AddQuestion([FromRoute] Guid assessmentId, [FromBody] CreateQuestionRequest request, CancellationToken cancellationToken)
	{
		var result = await _questionService.AddQuestionAsync(assessmentId, request, cancellationToken);

		return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
	}

	[HttpPut("questions/{questionId}")]
	public async Task<IActionResult> UpdateQuestion([FromRoute] Guid questionId, [FromBody] UpdateQuestionRequest request, CancellationToken cancellationToken)
	{
		var result = await _questionService.UpdateQuestionAsync(questionId, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpDelete("questions/{questionId}")]
	public async Task<IActionResult> DeleteQuestion([FromRoute] Guid questionId, CancellationToken cancellationToken)
	{
		var result = await _questionService.DeleteQuestionAsync(questionId, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPut("assessments/{assessmentId}/questions/reorder")]
	public async Task<IActionResult> ReorderQuestions([FromRoute] Guid assessmentId, [FromBody] ReorderQuestionsRequest request, CancellationToken cancellationToken)
	{
		var result = await _questionService.ReorderQuestionsAsync(assessmentId, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPost("questions/{questionId}/answers")]
	public async Task<IActionResult> AddAnswer([FromRoute] Guid questionId, [FromBody] CreateAnswerRequest request, CancellationToken cancellationToken)
	{
		var result = await _questionService.AddAnswerAsync(questionId, request, cancellationToken);

		return result.IsSuccess ? StatusCode(StatusCodes.Status201Created, result.Value) : result.ToProblem();
	}

	[HttpPut("answers/{answerId}")]
	public async Task<IActionResult> UpdateAnswer([FromRoute] Guid answerId, [FromBody] UpdateAnswerRequest request, CancellationToken cancellationToken)
	{
		var result = await _questionService.UpdateAnswerAsync(answerId, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpDelete("answers/{answerId}")]
	public async Task<IActionResult> DeleteAnswer([FromRoute] Guid answerId, CancellationToken cancellationToken)
	{
		var result = await _questionService.DeleteAnswerAsync(answerId, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPut("questions/{questionId}/answers/reorder")]
	public async Task<IActionResult> ReorderAnswers([FromRoute] Guid questionId, [FromBody] ReorderAnswersRequest request, CancellationToken cancellationToken)
	{
		var result = await _questionService.ReorderAnswersAsync(questionId, request, cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}
}
