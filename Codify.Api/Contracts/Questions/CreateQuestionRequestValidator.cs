namespace Codify.Api.Contracts.Questions;

public class CreateQuestionRequestValidator : AbstractValidator<CreateQuestionRequest>
{
	public CreateQuestionRequestValidator()
	{
		RuleFor(x => x.Text).NotEmpty().MaximumLength(1000);
		RuleFor(x => x.Mark).GreaterThan(0);
		RuleFor(x => x.Order).GreaterThan(0);
	}
}
