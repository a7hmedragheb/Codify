namespace Codify.Api.Contracts.Lessons;

public class CreateLessonRequestValidator : AbstractValidator<CreateLessonRequest>
{
	public CreateLessonRequestValidator()
	{
		RuleFor(x => x.UnitId)
			.NotEmpty();

		RuleFor(x => x.Name)
			.NotEmpty()
			.MaximumLength(200);

		RuleFor(x => x.Order)
			.GreaterThan(0);
	}
}
