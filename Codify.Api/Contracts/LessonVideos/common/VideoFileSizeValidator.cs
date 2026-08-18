namespace Codify.Api.Contracts.LessonVideos.common;

public class VideoFileSizeValidator : AbstractValidator<IFormFile>
{
	public VideoFileSizeValidator()
	{
		RuleFor(x => x)
			.Must(file => file.Length > 0 && file.Length <= VideoFileSettings.MaxFileSizeInBytes)
			.WithMessage($"Video size must be between 1 byte and {VideoFileSettings.MaxFileSizeInMB} MB.")
			.When(x => x is not null);
	}
}
