namespace Codify.Api.Contracts.Units;

public record CreateUnitRequest(Guid CurriculumId, string Name, int Order, decimal Price);
