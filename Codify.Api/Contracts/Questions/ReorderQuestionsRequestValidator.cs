namespace Codify.Api.Contracts.Questions;

public class ReorderQuestionsRequestValidator : AbstractValidator<ReorderQuestionsRequest>
{
	public ReorderQuestionsRequestValidator()
	{
		RuleFor(x => x.OrderedQuestionIds).NotEmpty();
	}
}
