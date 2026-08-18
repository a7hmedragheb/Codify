namespace Codify.Api.Contracts.Questions;

public record ReorderQuestionsRequest(IReadOnlyList<Guid> OrderedQuestionIds);
