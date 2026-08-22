namespace Codify.Api.Contracts.Units;

public class CreateUnitRequestValidator : AbstractValidator<CreateUnitRequest>
{
	public CreateUnitRequestValidator()
	{
		RuleFor(x => x.CurriculumId)
			.NotEmpty();

		RuleFor(x => x.Name)
			.NotEmpty()
			.MaximumLength(200);

		RuleFor(x => x.Order)
			.GreaterThan(0);

		RuleFor(x => x.Price)
			.GreaterThanOrEqualTo(0);
	}
}
