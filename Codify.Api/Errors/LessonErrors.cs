namespace Codify.Api.Errors;

public record LessonErrors
{
	public static readonly Error LessonNotFound =
		new("Lesson.NotFound", "Lesson is not found", StatusCodes.Status404NotFound);

	public static readonly Error UnitNotFound =
		new("Lesson.UnitNotFound", "The specified unit does not exist", StatusCodes.Status404NotFound);

	public static readonly Error DuplicatedName =
		new("Lesson.DuplicatedName", "Another lesson with the same name already exists in this unit", StatusCodes.Status409Conflict);

	public static readonly Error VideoNotFound =
		new("Lesson.VideoNotFound", "This lesson does not have a video", StatusCodes.Status404NotFound);

	public static readonly Error InvalidVideoFile =
		new("Lesson.InvalidVideoFile", "The uploaded file is not a valid video", StatusCodes.Status400BadRequest);

	public static readonly Error HasQuiz =
		new("Lesson.HasQuiz", "Cannot delete a lesson that has a quiz. Delete the quiz first", StatusCodes.Status409Conflict);
}
