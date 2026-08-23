using Codify.Api.Contracts.Units;
using Codify.Api.Entities;
using Codify.Api.Errors;

namespace Codify.Api.Services;

public class UnitService : IUnitService
{
	private readonly ApplicationDbContext _context;

	public UnitService(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<Result<IEnumerable<UnitSummaryResponse>>> GetByCurriculumAsync(Guid curriculumId, CancellationToken cancellationToken = default)
	{
        var curriculumExists = await _context.Curriculums
    .AnyAsync(c => c.Id == curriculumId, cancellationToken);

        if (!curriculumExists)
            return Result.Failure<IEnumerable<UnitSummaryResponse>>(
                CurriculumErrors.CurriculumNotFound);

        var units = await _context.Units
            .Where(u => u.CurriculumId == curriculumId)
            .OrderBy(u => u.Order)
            .Select(u => new UnitSummaryResponse(
                u.Id,
                u.Name,
                u.Order,
                u.Price,
                u.CurriculumId,
                u.Lessons.Count))
            .ToListAsync(cancellationToken);

        if (units.Count == 0)
            return Result.Failure<IEnumerable<UnitSummaryResponse>>(
                UnitErrors.UnitNotFound);

        return Result.Success(units.AsEnumerable());
    }

	public async Task<Result<UnitResponse>> GetAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var unit = await _context.Units
			.Include(u => u.Lessons.OrderBy(l => l.Order))
			.ThenInclude(l => l.Materials)
			.SingleOrDefaultAsync(u => u.Id == id, cancellationToken);

		if (unit is null)
			return Result.Failure<UnitResponse>(UnitErrors.UnitNotFound);

		return Result.Success(unit.Adapt<UnitResponse>());
	}

	public async Task<Result<UnitResponse>> AddAsync(CreateUnitRequest request, CancellationToken cancellationToken = default)
	{
		var curriculumExists = await _context.Curriculums.AnyAsync(c => c.Id == request.CurriculumId, cancellationToken);

		if (!curriculumExists)
			return Result.Failure<UnitResponse>(UnitErrors.CurriculumNotFound);

		var name = request.Name.Trim();

		var nameExists = await _context.Units
			.AnyAsync(u => u.CurriculumId == request.CurriculumId && u.Name == name, cancellationToken);

		if (nameExists)
			return Result.Failure<UnitResponse>(UnitErrors.DuplicatedName);

		var unit = new Unit
		{
			CurriculumId = request.CurriculumId,
			Name = name,
			Order = request.Order,
			Price = request.Price
		};

		await _context.Units.AddAsync(unit, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success(new UnitResponse(unit.Id, unit.Name, unit.Order, unit.Price, unit.CurriculumId, []));
	}

	public async Task<Result> UpdateAsync(Guid id, UpdateUnitRequest request, CancellationToken cancellationToken = default)
	{
		if (await _context.Units.SingleOrDefaultAsync(u => u.Id == id, cancellationToken) is not { } unit)
			return Result.Failure(UnitErrors.UnitNotFound);

		var name = request.Name.Trim();

		var nameExists = await _context.Units
			.AnyAsync(u => u.CurriculumId == unit.CurriculumId && u.Name == name && u.Id != id, cancellationToken);

		if (nameExists)
			return Result.Failure(UnitErrors.DuplicatedName);

		unit.Name = name;
		unit.Order = request.Order;
		unit.Price = request.Price;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
	{
		if (await _context.Units
				.Include(u => u.Lessons)
				.SingleOrDefaultAsync(u => u.Id == id, cancellationToken) is not { } unit)
			return Result.Failure(UnitErrors.UnitNotFound);

		if (unit.Lessons.Count > 0)
			return Result.Failure(UnitErrors.HasLessons);

		// Same reasoning as LessonService.DeleteAsync: Assessment.UnitId and
		// AssessmentUnit.UnitId are both Restrict deletes, so check for them
		// explicitly rather than letting a raw FK-violation exception surface.
		var hasExam = await _context.Assessments.AnyAsync(a => a.UnitId == id, cancellationToken);

		if (hasExam)
			return Result.Failure(UnitErrors.HasExam);

		var usedInComprehensiveExam = await _context.AssessmentUnits.AnyAsync(au => au.UnitId == id, cancellationToken);

		if (usedInComprehensiveExam)
			return Result.Failure(UnitErrors.UsedInComprehensiveExam);

		// Access history (granted OR revoked rows) must never be silently
		// destroyed - StudentUnitAccess.UnitId is a Restrict delete anyway,
		// so this is the clean-error version of that same rule.
		var hasAccessHistory = await _context.StudentUnitAccesses.AnyAsync(a => a.UnitId == id, cancellationToken);

		if (hasAccessHistory)
			return Result.Failure(UnitErrors.HasAccessHistory);

		var curriculumId = unit.CurriculumId;

		_context.Units.Remove(unit);
		await _context.SaveChangesAsync(cancellationToken);

		await ResequenceAsync(curriculumId, cancellationToken);

		return Result.Success();
	}

	public async Task<Result> ReorderAsync(Guid curriculumId, ReorderUnitsRequest request, CancellationToken cancellationToken = default)
	{
		var units = await _context.Units
			.Where(u => u.CurriculumId == curriculumId)
			.ToListAsync(cancellationToken);

		if (units.Count != request.OrderedUnitIds.Count ||
			units.Select(u => u.Id).Except(request.OrderedUnitIds).Any())
			return Result.Failure(UnitErrors.UnitNotFound);

		for (var i = 0; i < request.OrderedUnitIds.Count; i++)
		{
			var unit = units.Single(u => u.Id == request.OrderedUnitIds[i]);
			unit.Order = i + 1;
		}

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	// Keeps Order contiguous (1..N) after a deletion so the display order
	// never ends up with gaps that would need manual admin cleanup.
	private async Task ResequenceAsync(Guid curriculumId, CancellationToken cancellationToken)
	{
		var units = await _context.Units
			.Where(u => u.CurriculumId == curriculumId)
			.OrderBy(u => u.Order)
			.ToListAsync(cancellationToken);

		for (var i = 0; i < units.Count; i++)
			units[i].Order = i + 1;

		if (units.Count > 0)
			await _context.SaveChangesAsync(cancellationToken);
	}
}
