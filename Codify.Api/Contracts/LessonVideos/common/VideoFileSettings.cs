namespace Codify.Api.Contracts.LessonVideos.common;

public static class VideoFileSettings
{
	public const int MaxFileSizeInMB = 1024;
	public const long MaxFileSizeInBytes = MaxFileSizeInMB * 1024L * 1024L;

	public static readonly string[] AllowedContentTypes =
	[
		"video/mp4",
		"video/quicktime",
		"video/x-matroska",
		"video/webm"
	];

	public static readonly string[] AllowedExtensions =
	[
		".mp4",
		".mov",
		".mkv",
		".webm"
	];
}
