namespace Codify.Api.Contracts.Questions;

public class UpdateQuestionRequestValidator : AbstractValidator<UpdateQuestionRequest>
{
	public UpdateQuestionRequestValidator()
	{
		RuleFor(x => x.Text).NotEmpty().MaximumLength(1000);
		RuleFor(x => x.Mark).GreaterThan(0);
		RuleFor(x => x.Order).GreaterThan(0);
	}
}
