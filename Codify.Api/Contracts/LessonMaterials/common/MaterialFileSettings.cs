namespace Codify.Api.Contracts.LessonMaterials.common;

public static class MaterialFileSettings
{
	public const int MaxFileSizeInMB = 25;
	public const long MaxFileSizeInBytes = MaxFileSizeInMB * 1024L * 1024L;
	public const string AllowedContentType = "application/pdf";
	public const string AllowedExtension = ".pdf";
	public const string AllowedSignature = "25-50";
}
