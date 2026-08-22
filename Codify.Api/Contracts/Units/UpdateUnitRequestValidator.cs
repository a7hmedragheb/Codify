namespace Codify.Api.Contracts.Units;

public class UpdateUnitRequestValidator : AbstractValidator<UpdateUnitRequest>
{
	public UpdateUnitRequestValidator()
	{
		RuleFor(x => x.Name)
			.NotEmpty()
			.MaximumLength(200);

		RuleFor(x => x.Order)
			.GreaterThan(0);

		RuleFor(x => x.Price)
			.GreaterThanOrEqualTo(0);
	}
}
