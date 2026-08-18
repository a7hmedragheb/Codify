namespace Codify.Api.Contracts.LessonVideos.common;

// NOTE: Unlike images, common video containers (MP4/MOV) do not place their
// signature at byte 0 (the "ftyp" box starts at offset 4), so this validator
// checks ContentType + extension + a best-effort binary signature check
// instead of relying on a plain 2-byte prefix like FileSignatureValidator does.
public class VideoFileSignatureValidator : AbstractValidator<IFormFile>
{
	public VideoFileSignatureValidator()
	{
		RuleFor(x => x)
			.Must(HasAllowedContentType)
			.WithMessage("Invalid content type. Only MP4, MOV, MKV, and WEBM videos are accepted.")
			.When(x => x is not null);

		RuleFor(x => x)
			.Must(HasAllowedExtension)
			.WithMessage("Invalid file extension. Only .mp4, .mov, .mkv, and .webm are accepted.")
			.When(x => x is not null);

		RuleFor(x => x)
			.Must(HasValidSignature)
			.WithMessage("Invalid video file. The file content does not match a supported video format.")
			.When(x => x is not null);
	}

	private static bool HasAllowedContentType(IFormFile file) =>
		VideoFileSettings.AllowedContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase);

	private static bool HasAllowedExtension(IFormFile file) =>
		VideoFileSettings.AllowedExtensions.Contains(Path.GetExtension(file.FileName), StringComparer.OrdinalIgnoreCase);

	private static bool HasValidSignature(IFormFile file)
	{
		using var binary = new BinaryReader(file.OpenReadStream());
		var bytes = binary.ReadBytes(12);

		if (bytes.Length < 12)
			return false;

		// MP4 / MOV: bytes 4-7 spell "ftyp"
		var isMp4OrMov = bytes[4] == 0x66 && bytes[5] == 0x74 && bytes[6] == 0x79 && bytes[7] == 0x70;

		// WEBM / MKV: EBML header 1A 45 DF A3
		var isWebmOrMkv = bytes[0] == 0x1A && bytes[1] == 0x45 && bytes[2] == 0xDF && bytes[3] == 0xA3;

		return isMp4OrMov || isWebmOrMkv;
	}
}
