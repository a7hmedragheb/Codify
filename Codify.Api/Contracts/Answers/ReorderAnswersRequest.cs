namespace Codify.Api.Contracts.Answers;

public record ReorderAnswersRequest(IReadOnlyList<Guid> OrderedAnswerIds);
