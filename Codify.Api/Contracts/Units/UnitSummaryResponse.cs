namespace Codify.Api.Contracts.Units;

public record UnitSummaryResponse(Guid Id, string Name, int Order, Guid CurriculumId, int LessonsCount);
