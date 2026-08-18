namespace Codify.Api.Contracts.AssessmentAttempts;

public record SubmitAttemptAnswerRequest(Guid QuestionId, Guid? SelectedAnswerId);
