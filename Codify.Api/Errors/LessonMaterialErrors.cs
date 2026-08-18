namespace Codify.Api.Errors;

public record LessonMaterialErrors
{
	public static readonly Error MaterialNotFound =
		new("LessonMaterial.NotFound", "Material is not found", StatusCodes.Status404NotFound);

	public static readonly Error InvalidFile =
		new("LessonMaterial.InvalidFile", "The uploaded file is not a valid PDF", StatusCodes.Status400BadRequest);

	public static readonly Error DeleteFailed =
		new("LessonMaterial.DeleteFailed", "Failed to delete the file from storage", StatusCodes.Status500InternalServerError);
}
