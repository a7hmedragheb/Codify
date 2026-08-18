namespace Codify.Api.Contracts.Lessons;

public class UpdateLessonRequestValidator : AbstractValidator<UpdateLessonRequest>
{
	public UpdateLessonRequestValidator()
	{
		RuleFor(x => x.Name)
			.NotEmpty()
			.MaximumLength(200);

		RuleFor(x => x.Order)
			.GreaterThan(0);
	}
}
