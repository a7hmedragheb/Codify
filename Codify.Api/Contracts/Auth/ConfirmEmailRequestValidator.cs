namespace Codify.Api.Contracts.Auth;

public class ConfirmEmailRequestValidator : AbstractValidator<ConfirmEmailRequest>
{
	public ConfirmEmailRequestValidator()
	{
		RuleFor(x => x.UserId)
			.NotEmpty();


		RuleFor(x => x.Code)
		.NotEmpty()
		.Length(6)
		.Matches(RegexPatterns.NumbersOnly)
		.WithMessage("Code must be 6 numbers only.");
	}
}
