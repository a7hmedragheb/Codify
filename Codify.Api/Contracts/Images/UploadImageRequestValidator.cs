using Codify.Api.Contracts.Images.common;

namespace Codify.Api.Contracts.Images;
public class UploadImageRequestValidator : AbstractValidator<UploadImageRequest>
{
	public UploadImageRequestValidator()
	{
		RuleFor(x => x.Image)
			 .NotNull()
			 .SetValidator(new FileSizeValidator())
			 .SetValidator(new FileSignatureValidator());
	}
}
