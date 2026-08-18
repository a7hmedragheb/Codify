namespace Codify.Api.Contracts.Assessments;

// Admin-facing - includes IsCorrect. Never reuse this for student endpoints.
public record AnswerResponse(Guid Id, string Text, bool IsCorrect, int Order);
