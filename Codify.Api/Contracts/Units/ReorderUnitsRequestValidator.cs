namespace Codify.Api.Contracts.Units;

public class ReorderUnitsRequestValidator : AbstractValidator<ReorderUnitsRequest>
{
	public ReorderUnitsRequestValidator()
	{
		RuleFor(x => x.OrderedUnitIds)
			.NotEmpty();
	}
}
