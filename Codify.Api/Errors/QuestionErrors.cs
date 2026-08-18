namespace Codify.Api.Errors;

public record QuestionErrors
{
	public static readonly Error QuestionNotFound =
		new("Question.NotFound", "Question is not found", StatusCodes.Status404NotFound);
}
