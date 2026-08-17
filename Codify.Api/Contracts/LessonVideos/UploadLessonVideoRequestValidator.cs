using Codify.Api.Contracts.LessonVideos.common;

namespace Codify.Api.Contracts.LessonVideos;

public class UploadLessonVideoRequestValidator : AbstractValidator<UploadLessonVideoRequest>
{
	public UploadLessonVideoRequestValidator()
	{
		RuleFor(x => x.Video)
			.NotNull()
			.SetValidator(new VideoFileSizeValidator())
			.SetValidator(new VideoFileSignatureValidator());
	}
}
