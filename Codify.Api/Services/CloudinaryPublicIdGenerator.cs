namespace Codify.Api.Services;

// Shared by VideoService/MaterialService (and reusable by ImageService) so
// we never rely on the raw client-provided filename as the Cloudinary
// PublicId - that can collide and can also overwrite unrelated assets.
// We keep a sanitized, human-readable slug for debugging in the Cloudinary
// dashboard, plus a version-7 GUID to guarantee uniqueness.
internal static class CloudinaryPublicIdGenerator
{
	public static string Generate(string originalFileName)
	{
		var nameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);

		var safeName = new string(nameWithoutExtension
			.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_')
			.ToArray());

		if (string.IsNullOrWhiteSpace(safeName))
			safeName = "file";

		return $"{safeName}-{Guid.CreateVersion7()}";
	}
}
