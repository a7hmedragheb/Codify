namespace Codify.Api.Contracts.Answers;

public record CreateAnswerRequest(string Text, bool IsCorrect, int Order);
