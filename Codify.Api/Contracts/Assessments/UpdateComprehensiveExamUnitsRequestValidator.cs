namespace Codify.Api.Contracts.Assessments;

public class UpdateComprehensiveExamUnitsRequestValidator : AbstractValidator<UpdateComprehensiveExamUnitsRequest>
{
	public UpdateComprehensiveExamUnitsRequestValidator()
	{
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
