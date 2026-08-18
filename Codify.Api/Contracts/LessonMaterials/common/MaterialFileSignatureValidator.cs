namespace Codify.Api.Contracts.LessonMaterials.common;

public class MaterialFileSignatureValidator : AbstractValidator<IFormFile>
{
	public MaterialFileSignatureValidator()
	{
		RuleFor(x => x)
			.Must(file => string.Equals(file.ContentType, MaterialFileSettings.AllowedContentType, StringComparison.OrdinalIgnoreCase))
			.WithMessage("Invalid content type. Only PDF files are accepted.")
			.When(x => x is not null);

		RuleFor(x => x)
			.Must(file => string.Equals(Path.GetExtension(file.FileName), MaterialFileSettings.AllowedExtension, StringComparison.OrdinalIgnoreCase))
			.WithMessage("Invalid file extension. Only .pdf files are accepted.")
			.When(x => x is not null);

		RuleFor(x => x)
			.Must(HasValidSignature)
			.WithMessage("Invalid file. The file content does not match a PDF.")
			.When(x => x is not null);
	}

	private static bool HasValidSignature(IFormFile file)
	{
		using var binary = new BinaryReader(file.OpenReadStream());
		var bytes = binary.ReadBytes(2);
		var fileSequenceHex = BitConverter.ToString(bytes);
		return MaterialFileSettings.AllowedSignature.Equals(fileSequenceHex, StringComparison.OrdinalIgnoreCase);
	}
}
