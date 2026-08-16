namespace Codify.Api.Contracts.Images;

public record UploadImageRequest(
	IFormFile Image
);