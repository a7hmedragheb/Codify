namespace Codify.Api.Contracts.Answers;

public class UpdateAnswerRequestValidator : AbstractValidator<UpdateAnswerRequest>
{
	public UpdateAnswerRequestValidator()
	{
		RuleFor(x => x.Text).NotEmpty().MaximumLength(500);
		RuleFor(x => x.Order).GreaterThan(0);
	}
}
