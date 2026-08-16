namespace Codify.Api.Contracts.Users;

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
	public UpdateProfileRequestValidator()
	{
		RuleFor(x => x.FirstName)
					.NotEmpty()
					.Length(min: 2, 9)
					.Matches(RegexPatterns.CharactersOnly)
					.WithMessage("Only letters are allowed.");

		RuleFor(x => x.LastName)
					.NotEmpty()
					.Length(min: 2, 9)
					.Matches(RegexPatterns.CharactersOnly)
					.WithMessage("Only letters are allowed.");


		RuleFor(x => x.PhoneNumber)
					.NotEmpty()
					.Matches(RegexPatterns.PhoneNumber)
					.WithMessage("Invalid mobile number.");
	}
}

