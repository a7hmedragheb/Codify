namespace Codify.Api.Contracts.Lessons;

public record LessonSummaryResponse(Guid Id, string Name, int Order, Guid UnitId, bool HasVideo, int MaterialsCount);
