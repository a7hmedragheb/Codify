using Codify.Api.Contracts.Videos;

namespace Codify.Api.Services;

public interface IVideoService
{
    Task<UploadVideoResult> UploadAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(string publicId);
}