namespace Codify.Api.Contracts.Units;

public record UnitSummaryResponse(Guid Id, string Name, int Order, decimal Price, Guid CurriculumId, int LessonsCount);
