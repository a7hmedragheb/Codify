namespace Codify.Api.Contracts.Assessments;

// Admin-facing - answers include IsCorrect. Never reuse this for student endpoints.
public record QuestionResponse(Guid Id, string Text, int Mark, int Order, IEnumerable<AnswerResponse> Answers);
