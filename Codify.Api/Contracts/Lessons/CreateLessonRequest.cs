namespace Codify.Api.Contracts.Lessons;

public record CreateLessonRequest(Guid UnitId, string Name, int Order);
