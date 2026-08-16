namespace Codify.Api.Contracts.Auth;
public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
	public RegisterRequestValidator()
	{
		RuleFor(x => x.Email)
					.NotEmpty()
					.EmailAddress();

		RuleFor(x => x.FirstName)
					.NotEmpty()
					.Length(min: 2, 9)
					.Matches(RegexPatterns.CharactersOnly)
					.WithMessage("Only letters are allowed.");

		RuleFor(x => x.LastName)
					.NotEmpty()
					.Length(2, 9)
					.Matches(RegexPatterns.CharactersOnly)
					.WithMessage("Only letters are allowed.");


		RuleFor(x => x.PhoneNumber)
					.NotEmpty()
					.Matches(RegexPatterns.PhoneNumber)
					.WithMessage("Invalid mobile number.");


		RuleFor(x => x.Password)
					.NotEmpty()
					.Matches(RegexPatterns.Password)
					.WithMessage("Password should be at least 8 digits and should contains Lowercase, Uppercase and NonAlphanumeric");

		RuleFor(x => x.ConfirmPassword)
					.NotEmpty()
					.Equal(x => x.Password)
					.WithMessage("Confirm password must be equal password.");
	}
}