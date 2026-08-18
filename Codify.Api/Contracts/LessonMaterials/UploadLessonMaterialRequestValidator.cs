using Codify.Api.Contracts.LessonMaterials.common;

namespace Codify.Api.Contracts.LessonMaterials;

public class UploadLessonMaterialRequestValidator : AbstractValidator<UploadLessonMaterialRequest>
{
	public UploadLessonMaterialRequestValidator()
	{
		RuleFor(x => x.File)
			.NotNull()
			.SetValidator(new MaterialFileSizeValidator())
			.SetValidator(new MaterialFileSignatureValidator());
	}
}
