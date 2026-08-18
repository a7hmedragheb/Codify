namespace Codify.Api.Contracts.Lessons;

public record ReorderLessonsRequest(IReadOnlyList<Guid> OrderedLessonIds);
