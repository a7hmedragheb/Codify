namespace Codify.Api.Contracts.Assessments;

public class CreateComprehensiveExamRequestValidator : AbstractValidator<CreateComprehensiveExamRequest>
{
	public CreateComprehensiveExamRequestValidator()
	{
		RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
		RuleFor(x => x.Description).MaximumLength(1000);
		RuleFor(x => x.TimeLimitMinutes).GreaterThan(0);
		RuleFor(x => x.PassingScore).InclusiveBetween(1, 100);
		RuleFor(x => x.MaxAttempts).GreaterThan(0);

		RuleFor(x => x.UnitIds)
			.NotEmpty();

		RuleFor(x => x.UnitIds)
			.Must(ids => ids.Count >= 2)
			.WithMessage("A comprehensive exam must cover at least two units.")
			.When(x => x.UnitIds is not null);

		RuleFor(x => x.UnitIds)
			.Must(ids => ids.Distinct().Count() == ids.Count)
			.WithMessage("A comprehensive exam cannot contain duplicate units.")
			.When(x => x.UnitIds is not null);
	}
}
