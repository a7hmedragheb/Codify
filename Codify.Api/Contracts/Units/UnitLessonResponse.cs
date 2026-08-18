namespace Codify.Api.Contracts.Units;

public record UnitLessonResponse(Guid Id, string Name, int Order, bool HasVideo, int MaterialsCount);
