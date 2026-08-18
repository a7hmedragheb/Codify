namespace Codify.Api.Contracts.Units;

public record ReorderUnitsRequest(IReadOnlyList<Guid> OrderedUnitIds);
