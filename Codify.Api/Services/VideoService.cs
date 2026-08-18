using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Codify.Api.Contracts.Videos;

namespace Codify.Api.Services;

public class VideoService(IOptions<CloudinarySettings> cloudinarySettings) : IVideoService
{
	private readonly Cloudinary _cloudinary = new(new Account(
		cloudinarySettings.Value.CloudName,
		cloudinarySettings.Value.ApiKey,
		cloudinarySettings.Value.ApiSecret
	));

	public async Task<UploadVideoResult> UploadAsync(IFormFile file, string folder, CancellationToken cancellationToken = default)
	{
		await using var stream = file.OpenReadStream();

		var publicId = CloudinaryPublicIdGenerator.Generate(file.FileName);

		var uploadParams = new VideoUploadParams
		{
			File = new FileDescription(file.FileName, stream),
			Folder = folder,
			PublicId = publicId,
			UseFilename = false,
			UniqueFilename = false,
			Overwrite = false
		};

		var uploadResult = await _cloudinary.UploadAsync(uploadParams, cancellationToken);

		if (uploadResult.Error is not null)
			throw new InvalidOperationException($"Cloudinary video upload failed: {uploadResult.Error.Message}");

		return new UploadVideoResult(
			uploadResult.SecureUrl.ToString(),
			uploadResult.PublicId
		);
	}

	public async Task DeleteAsync(string publicId)
	{
		var deleteParams = new DeletionParams(publicId)
		{
			ResourceType = ResourceType.Video
		};

		await _cloudinary.DestroyAsync(deleteParams);
	}
}
