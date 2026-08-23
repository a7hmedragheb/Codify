using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Codify.Api.Contracts.Videos;
using Microsoft.Extensions.Options;

namespace Codify.Api.Services;

public class VideoService : IVideoService
{
    private readonly Cloudinary _cloudinary;

    public VideoService(IOptions<CloudinarySettings> cloudinarySettings)
    {
        var settings = cloudinarySettings.Value;

        _cloudinary = new Cloudinary(new Account(
            settings.CloudName,
            settings.ApiKey,
            settings.ApiSecret
        ));

        // 10 minutes
        _cloudinary.Api.Timeout = 10 * 60 * 1000;
    }

    public async Task<UploadVideoResult> UploadAsync(IFormFile file,string folder,CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
            throw new ArgumentException(
                "Video file is required.",
                nameof(file));

        await using var stream = file.OpenReadStream();

        var publicId = CloudinaryPublicIdGenerator.Generate(
            file.FileName);

        var uploadParams = new VideoUploadParams
        {
            File = new FileDescription(
                file.FileName,
                stream),

            Folder = folder,

            PublicId = publicId,

            UseFilename = false,

            UniqueFilename = false,

            Overwrite = false
        };

        var uploadResult = await _cloudinary.UploadLargeAsync(
            uploadParams,
            bufferSize: 10 * 1024 * 1024,
            cancellationToken: cancellationToken);

        if (uploadResult.Error is not null)
        {
            throw new InvalidOperationException(
                $"Cloudinary video upload failed: " +
                $"{uploadResult.Error.Message}");
        }

        var secureUrl = uploadResult.SecureUrl?.ToString();

        if (string.IsNullOrWhiteSpace(secureUrl))
        {
            throw new InvalidOperationException(
                "Cloudinary video upload failed: " +
                "no secure URL was returned.");
        }

        return new UploadVideoResult(
            secureUrl,
            uploadResult.PublicId);
    }

    public async Task DeleteAsync(string publicId)
    {
        if (string.IsNullOrWhiteSpace(publicId))
            throw new ArgumentException(
                "Public ID is required.",
                nameof(publicId));

        var deleteParams = new DeletionParams(publicId)
        {
            ResourceType = ResourceType.Video
        };

        var result = await _cloudinary.DestroyAsync(
            deleteParams);

        if (result.Error is not null)
        {
            throw new InvalidOperationException(
                $"Cloudinary video deletion failed: " +
                $"{result.Error.Message}");
        }
    }
}