using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Codify.Api.Contracts.Materials;

namespace Codify.Api.Services;

public class MaterialService(IOptions<CloudinarySettings> cloudinarySettings) : IMaterialService
{
    private readonly Cloudinary _cloudinary = new(new Account(
        cloudinarySettings.Value.CloudName,
        cloudinarySettings.Value.ApiKey,
        cloudinarySettings.Value.ApiSecret
    ));

    public async Task<UploadMaterialResult> UploadAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default)
    {
        await using var stream = file.OpenReadStream();

        var publicId = CloudinaryPublicIdGenerator.Generate(file.FileName);

        var uploadParams = new RawUploadParams
        {
            File = new FileDescription(file.FileName, stream),
            Folder = folder,
            PublicId = publicId,
            UseFilename = false,
            UniqueFilename = false,
            Overwrite = false
        };

        var uploadResult = await _cloudinary.UploadAsync(
            uploadParams,
            "raw",
            cancellationToken
        );

        if (uploadResult.Error is not null)
            throw new InvalidOperationException(
                $"Cloudinary file upload failed: {uploadResult.Error.Message}"
            );

        return new UploadMaterialResult(
            uploadResult.SecureUrl.ToString(),
            uploadResult.PublicId
        );
    }

    public async Task DeleteAsync(string publicId)
    {
        var deleteParams = new DeletionParams(publicId)
        {
            ResourceType = ResourceType.Raw
        };

        await _cloudinary.DestroyAsync(deleteParams);
    }
}