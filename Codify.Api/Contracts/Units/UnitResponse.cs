namespace Codify.Api.Contracts.Units;

public record UnitResponse(Guid Id, string Name, int Order, decimal Price, Guid CurriculumId, IEnumerable<UnitLessonResponse> Lessons);
