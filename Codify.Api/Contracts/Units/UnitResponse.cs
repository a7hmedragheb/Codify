namespace Codify.Api.Contracts.Units;

public record UnitResponse(Guid Id, string Name, int Order, Guid CurriculumId, IEnumerable<UnitLessonResponse> Lessons);
