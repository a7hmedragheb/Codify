using Codify.Api.Contracts.Images;

namespace Codify.Api.Services;

public interface IImageService
{
	// Cloudinary Storage 
	Task<UploadImageResult> UploadAsync(IFormFile file, string folder, bool hasThumbnail = false, CancellationToken cancellationToken = default);
	Task DeleteAsync(string publicId);

	// Local Storage
	//Task<string> UploadAsync(IFormFile file, string folder, bool hasThumbnail = false, CancellationToken cancellationToken = default);
	// Task DeleteAsync(string imagePath, string imageThumbnailPath, CancellationToken cancellationToken = default);
}
