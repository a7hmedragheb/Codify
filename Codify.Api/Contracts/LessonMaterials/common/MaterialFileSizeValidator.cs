namespace Codify.Api.Contracts.LessonMaterials.common;

public class MaterialFileSizeValidator : AbstractValidator<IFormFile>
{
	public MaterialFileSizeValidator()
	{
		RuleFor(x => x)
			.Must(file => file.Length > 0 && file.Length <= MaterialFileSettings.MaxFileSizeInBytes)
			.WithMessage($"Max file size is {MaterialFileSettings.MaxFileSizeInMB} MB.")
			.When(x => x is not null);
	}
}
