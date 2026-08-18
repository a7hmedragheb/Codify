namespace Codify.Api.Contracts.AssessmentAttempts;

public record StudentQuestionResponse(Guid Id, string Text, int Mark, IEnumerable<StudentAnswerResponse> Answers);
