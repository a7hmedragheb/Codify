namespace Codify.Api.Errors;

public record AssessmentAttemptErrors
{
	public static readonly Error AttemptNotFound =
		new("AssessmentAttempt.NotFound", "Attempt is not found", StatusCodes.Status404NotFound);

	public static readonly Error NotOwner =
		new("AssessmentAttempt.NotOwner", "You do not have access to this attempt", StatusCodes.Status403Forbidden);

	public static readonly Error MaxAttemptsReached =
		new("AssessmentAttempt.MaxAttemptsReached", "You have reached the maximum number of attempts for this assessment", StatusCodes.Status409Conflict);

	public static readonly Error AlreadySubmitted =
		new("AssessmentAttempt.AlreadySubmitted", "This attempt has already been submitted", StatusCodes.Status409Conflict);

	public static readonly Error Expired =
		new("AssessmentAttempt.Expired", "The time limit for this attempt has expired", StatusCodes.Status409Conflict);

	public static readonly Error InvalidAnswerSubmission =
		new("AssessmentAttempt.InvalidAnswerSubmission", "One or more submitted answers reference a question or answer that does not belong to this assessment", StatusCodes.Status400BadRequest);
}
