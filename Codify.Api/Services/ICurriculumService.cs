using Codify.Api.Contracts.Curriculums;

namespace Codify.Api.Services;

public interface ICurriculumService
{
	Task<IEnumerable<CurriculumSummaryResponse>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<Result<CurriculumResponse>> GetAsync(Guid id, CancellationToken cancellationToken = default);
	Task<Result<CurriculumResponse>> AddAsync(CreateCurriculumRequest request, CancellationToken cancellationToken = default);
	Task<Result> UpdateAsync(Guid id, UpdateCurriculumRequest request, CancellationToken cancellationToken = default);
	Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
