namespace Codify.Api.Contracts.AssessmentAttempts;

public record SubmitAttemptRequest(IReadOnlyList<SubmitAttemptAnswerRequest> Answers);
