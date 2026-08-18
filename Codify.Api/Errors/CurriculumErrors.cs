namespace Codify.Api.Errors;

public record CurriculumErrors
{
	public static readonly Error CurriculumNotFound =
		new("Curriculum.NotFound", "Curriculum is not found", StatusCodes.Status404NotFound);

	public static readonly Error DuplicatedName =
		new("Curriculum.DuplicatedName", "Another curriculum with the same name already exists", StatusCodes.Status409Conflict);

	public static readonly Error HasUnits =
		new("Curriculum.HasUnits", "Cannot delete a curriculum that contains units", StatusCodes.Status400BadRequest);
}
