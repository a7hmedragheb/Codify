using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Codify.Api.Contracts.Images;

namespace Codify.Api.Services;

public class ImageService(IOptions<CloudinarySettings> cloudinarySettings) : IImageService
{
	private readonly Cloudinary _cloudinary = new(new Account(
		cloudinarySettings.Value.CloudName,
		cloudinarySettings.Value.ApiKey,
		cloudinarySettings.Value.ApiSecret
	));
	public async Task<UploadImageResult> UploadAsync(IFormFile file, string folder, bool hasThumbnail = false, CancellationToken cancellationToken = default)
	{
		await using var stream = file.OpenReadStream();

		var uploadParams = new ImageUploadParams
		{
			File = new FileDescription(file.FileName, stream),
			Folder = folder,
			UseFilename = true,
		};

		var uploadResult = await _cloudinary.UploadAsync(uploadParams, cancellationToken);

		var imageUrl = uploadResult.SecureUrl.ToString();

		var thumbnailUrl = hasThumbnail ? GetThumbnailUrl(imageUrl) : null;

		return new UploadImageResult(
			imageUrl,
			uploadResult.PublicId,
			thumbnailUrl
		);
	}

	public async Task DeleteAsync(string publicId)
	{
		var deleteParams = new DeletionParams(publicId);
		await _cloudinary.DestroyAsync(deleteParams);
	}

	private static string GetThumbnailUrl(string url)
	{
		var separator = "image/upload/";
		var urlParts = url.Split(separator);
		return $"{urlParts[0]}{separator}c_thumb,w_200,g_face/{urlParts[1]}";
	}

}