namespace Codify.Api.Contracts.Curriculums;

public class CreateCurriculumRequestValidator : AbstractValidator<CreateCurriculumRequest>
{
	public CreateCurriculumRequestValidator()
	{
		RuleFor(x => x.Name)
			.NotEmpty()
			.MaximumLength(200);
	}
}
