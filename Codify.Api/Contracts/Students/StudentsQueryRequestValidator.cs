namespace Codify.Api.Contracts.Students;

public class StudentsQueryRequestValidator : AbstractValidator<StudentsQueryRequest>
{
	public StudentsQueryRequestValidator()
	{
		RuleFor(x => x.Page)
			.GreaterThan(0);

		RuleFor(x => x.PageSize)
			.InclusiveBetween(1, 100);
	}
}
