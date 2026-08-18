namespace Codify.Api.Contracts.Answers;

public record UpdateAnswerRequest(string Text, bool IsCorrect, int Order);
