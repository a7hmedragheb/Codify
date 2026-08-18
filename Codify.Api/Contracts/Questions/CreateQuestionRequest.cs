namespace Codify.Api.Contracts.Questions;

public record CreateQuestionRequest(string Text, int Mark, int Order);
