namespace Codify.Api.Contracts.Answers;

public class ReorderAnswersRequestValidator : AbstractValidator<ReorderAnswersRequest>
{
	public ReorderAnswersRequestValidator()
	{
		RuleFor(x => x.OrderedAnswerIds).NotEmpty();
	}
}
