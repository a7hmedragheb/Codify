namespace Codify.Api.Contracts.Questions;

public record UpdateQuestionRequest(string Text, int Mark, int Order);
