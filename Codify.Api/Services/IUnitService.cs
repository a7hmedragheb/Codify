using Codify.Api.Contracts.Units;

namespace Codify.Api.Services;

public interface IUnitService
{
	Task<Result<IEnumerable<UnitSummaryResponse>>> GetByCurriculumAsync(Guid curriculumId, CancellationToken cancellationToken = default);
    Task<Result<UnitResponse>> GetAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Result<UnitResponse>> AddAsync(CreateUnitRequest request, CancellationToken cancellationToken = default);
	Task<Result> UpdateAsync(Guid id, UpdateUnitRequest request, CancellationToken cancellationToken = default);
	Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Result> ReorderAsync(Guid curriculumId, ReorderUnitsRequest request, CancellationToken cancellationToken = default);
}
