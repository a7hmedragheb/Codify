using Codify.Api.Contracts.Answers;
using Codify.Api.Contracts.Assessments;
using Codify.Api.Contracts.Questions;

namespace Codify.Api.Services;

public interface IQuestionService
{
	Task<Result<QuestionResponse>> AddQuestionAsync(Guid assessmentId, CreateQuestionRequest request, CancellationToken cancellationToken = default);
	Task<Result> UpdateQuestionAsync(Guid questionId, UpdateQuestionRequest request, CancellationToken cancellationToken = default);
	Task<Result> DeleteQuestionAsync(Guid questionId, CancellationToken cancellationToken = default);
	Task<Result> ReorderQuestionsAsync(Guid assessmentId, ReorderQuestionsRequest request, CancellationToken cancellationToken = default);

	Task<Result<AnswerResponse>> AddAnswerAsync(Guid questionId, CreateAnswerRequest request, CancellationToken cancellationToken = default);
	Task<Result> UpdateAnswerAsync(Guid answerId, UpdateAnswerRequest request, CancellationToken cancellationToken = default);
	Task<Result> DeleteAnswerAsync(Guid answerId, CancellationToken cancellationToken = default);
	Task<Result> ReorderAnswersAsync(Guid questionId, ReorderAnswersRequest request, CancellationToken cancellationToken = default);
}
