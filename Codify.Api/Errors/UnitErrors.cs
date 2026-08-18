namespace Codify.Api.Errors;

public record UnitErrors
{
	public static readonly Error UnitNotFound =
		new("Unit.NotFound", "Unit is not found", StatusCodes.Status404NotFound);

	public static readonly Error CurriculumNotFound =
		new("Unit.CurriculumNotFound", "The specified curriculum does not exist", StatusCodes.Status404NotFound);

	public static readonly Error DuplicatedName =
		new("Unit.DuplicatedName", "Another unit with the same name already exists in this curriculum", StatusCodes.Status409Conflict);

	public static readonly Error HasLessons =
		new("Unit.HasLessons", "Cannot delete a unit that contains lessons", StatusCodes.Status400BadRequest);
}
