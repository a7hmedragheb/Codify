namespace Codify.Api.Contracts.Curriculums;

public class UpdateCurriculumRequestValidator : AbstractValidator<UpdateCurriculumRequest>
{
	public UpdateCurriculumRequestValidator()
	{
		RuleFor(x => x.Name)
			.NotEmpty()
			.MaximumLength(200);
	}
}
