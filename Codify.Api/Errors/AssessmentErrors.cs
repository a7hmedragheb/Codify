namespace Codify.Api.Errors;

public record AssessmentErrors
{
	public static readonly Error AssessmentNotFound =
		new("Assessment.NotFound", "Assessment is not found", StatusCodes.Status404NotFound);

	public static readonly Error LessonNotFound =
		new("Assessment.LessonNotFound", "The specified lesson does not exist", StatusCodes.Status404NotFound);

	public static readonly Error UnitNotFound =
		new("Assessment.UnitNotFound", "One or more of the specified units do not exist", StatusCodes.Status404NotFound);

	public static readonly Error LessonAlreadyHasQuiz =
		new("Assessment.LessonAlreadyHasQuiz", "This lesson already has a quiz", StatusCodes.Status409Conflict);

	public static readonly Error UnitAlreadyHasExam =
		new("Assessment.UnitAlreadyHasExam", "This unit already has an exam", StatusCodes.Status409Conflict);

	public static readonly Error DuplicateUnitIds =
		new("Assessment.DuplicateUnitIds", "A comprehensive exam cannot contain duplicate units", StatusCodes.Status400BadRequest);

	public static readonly Error AtLeastTwoUnitsRequired =
		new("Assessment.AtLeastTwoUnitsRequired", "A comprehensive exam must cover at least two units", StatusCodes.Status400BadRequest);

	public static readonly Error AlreadyPublished =
		new("Assessment.AlreadyPublished", "Assessment is already published", StatusCodes.Status409Conflict);

	public static readonly Error NotPublished =
		new("Assessment.NotPublished", "Assessment is not published", StatusCodes.Status409Conflict);

	public static readonly Error CannotModifyPublished =
		new("Assessment.CannotModifyPublished", "This assessment is published. Unpublish it before making structural changes", StatusCodes.Status409Conflict);

	public static readonly Error CannotDeleteWithAttempts =
		new("Assessment.CannotDeleteWithAttempts", "Cannot delete an assessment that already has student attempts. Unpublish it instead", StatusCodes.Status409Conflict);

	public static Error PublishValidationFailed(IEnumerable<string> reasons) =>
		new("Assessment.PublishValidationFailed", $"Assessment cannot be published: {string.Join(" ", reasons)}", StatusCodes.Status400BadRequest);
}
