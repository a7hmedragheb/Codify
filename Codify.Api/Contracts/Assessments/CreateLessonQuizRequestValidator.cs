namespace Codify.Api.Contracts.Assessments;

public class CreateLessonQuizRequestValidator : AbstractValidator<CreateLessonQuizRequest>
{
	public CreateLessonQuizRequestValidator()
	{
		RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
		RuleFor(x => x.Description).MaximumLength(1000);
		RuleFor(x => x.TimeLimitMinutes).GreaterThan(0);
		RuleFor(x => x.PassingScore).InclusiveBetween(1, 100);
		RuleFor(x => x.MaxAttempts).GreaterThan(0);
	}
}
