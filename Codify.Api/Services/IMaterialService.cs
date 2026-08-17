using Codify.Api.Contracts.Materials;

namespace Codify.Api.Services;

public interface IMaterialService
{
	Task<UploadMaterialResult> UploadAsync(IFormFile file, string folder, CancellationToken cancellationToken = default);
	Task DeleteAsync(string publicId);
}
