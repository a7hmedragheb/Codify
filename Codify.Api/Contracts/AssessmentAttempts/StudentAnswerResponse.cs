namespace Codify.Api.Contracts.AssessmentAttempts;

// Student-facing - deliberately has NO IsCorrect property. Never add one.
public record StudentAnswerResponse(Guid Id, string Text);
