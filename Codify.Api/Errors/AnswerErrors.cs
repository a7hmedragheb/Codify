namespace Codify.Api.Errors;

public record AnswerErrors
{
	public static readonly Error AnswerNotFound =
		new("Answer.NotFound", "Answer is not found", StatusCodes.Status404NotFound);
}
