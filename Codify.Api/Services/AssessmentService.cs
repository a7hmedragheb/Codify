using Codify.Api.Contracts.Assessments;
using Codify.Api.Entities;
using Codify.Api.Errors;

namespace Codify.Api.Services;

public class AssessmentService : IAssessmentService
{
	private readonly ApplicationDbContext _context;

	public AssessmentService(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<Result<AssessmentResponse>> GetAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var assessment = await _context.Assessments
			.Include(a => a.Questions.OrderBy(q => q.Order))
				.ThenInclude(q => q.Answers.OrderBy(ans => ans.Order))
			.Include(a => a.AssessmentUnits)
			.SingleOrDefaultAsync(a => a.Id == id, cancellationToken);

		if (assessment is null)
			return Result.Failure<AssessmentResponse>(AssessmentErrors.AssessmentNotFound);

		return Result.Success(assessment.Adapt<AssessmentResponse>());
	}

	public async Task<Result<AssessmentResponse>> GetByLessonAsync(Guid lessonId, CancellationToken cancellationToken = default)
	{
		var assessment = await _context.Assessments
			.Include(a => a.Questions.OrderBy(q => q.Order))
				.ThenInclude(q => q.Answers.OrderBy(ans => ans.Order))
			.SingleOrDefaultAsync(a => a.LessonId == lessonId, cancellationToken);

		if (assessment is null)
			return Result.Failure<AssessmentResponse>(AssessmentErrors.AssessmentNotFound);

		return Result.Success(assessment.Adapt<AssessmentResponse>());
	}

	public async Task<Result<AssessmentResponse>> GetByUnitAsync(Guid unitId, CancellationToken cancellationToken = default)
	{
		var assessment = await _context.Assessments
			.Include(a => a.Questions.OrderBy(q => q.Order))
				.ThenInclude(q => q.Answers.OrderBy(ans => ans.Order))
			.SingleOrDefaultAsync(a => a.UnitId == unitId, cancellationToken);

		if (assessment is null)
			return Result.Failure<AssessmentResponse>(AssessmentErrors.AssessmentNotFound);

		return Result.Success(assessment.Adapt<AssessmentResponse>());
	}

	public async Task<IEnumerable<AssessmentSummaryResponse>> GetComprehensiveExamsAsync(CancellationToken cancellationToken = default) =>
		await _context.Assessments
			.Where(a => a.Type == AssessmentType.ComprehensiveExam)
			.ProjectToType<AssessmentSummaryResponse>()
			.ToListAsync(cancellationToken);

	public async Task<Result<AssessmentResponse>> CreateLessonQuizAsync(Guid lessonId, CreateLessonQuizRequest request, CancellationToken cancellationToken = default)
	{
		var lessonExists = await _context.Lessons.AnyAsync(l => l.Id == lessonId, cancellationToken);

		if (!lessonExists)
			return Result.Failure<AssessmentResponse>(AssessmentErrors.LessonNotFound);

		var alreadyHasQuiz = await _context.Assessments.AnyAsync(a => a.LessonId == lessonId, cancellationToken);

		if (alreadyHasQuiz)
			return Result.Failure<AssessmentResponse>(AssessmentErrors.LessonAlreadyHasQuiz);

		var assessment = new Assessment
		{
			Title = request.Title.Trim(),
			Description = request.Description?.Trim(),
			Type = AssessmentType.LessonQuiz,
			LessonId = lessonId,
			TimeLimitMinutes = request.TimeLimitMinutes,
			PassingScore = request.PassingScore,
			MaxAttempts = request.MaxAttempts,
			IsPublished = false
		};

		await _context.Assessments.AddAsync(assessment, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success(ToEmptyResponse(assessment));
	}

	public async Task<Result<AssessmentResponse>> CreateUnitExamAsync(Guid unitId, CreateUnitExamRequest request, CancellationToken cancellationToken = default)
	{
		var unitExists = await _context.Units.AnyAsync(u => u.Id == unitId, cancellationToken);

		if (!unitExists)
			return Result.Failure<AssessmentResponse>(AssessmentErrors.UnitNotFound);

		var alreadyHasExam = await _context.Assessments.AnyAsync(a => a.UnitId == unitId, cancellationToken);

		if (alreadyHasExam)
			return Result.Failure<AssessmentResponse>(AssessmentErrors.UnitAlreadyHasExam);

		var assessment = new Assessment
		{
			Title = request.Title.Trim(),
			Description = request.Description?.Trim(),
			Type = AssessmentType.UnitExam,
			UnitId = unitId,
			TimeLimitMinutes = request.TimeLimitMinutes,
			PassingScore = request.PassingScore,
			MaxAttempts = request.MaxAttempts,
			IsPublished = false
		};

		await _context.Assessments.AddAsync(assessment, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success(ToEmptyResponse(assessment));
	}

	public async Task<Result<AssessmentResponse>> CreateComprehensiveExamAsync(CreateComprehensiveExamRequest request, CancellationToken cancellationToken = default)
	{
		var distinctUnitIds = request.UnitIds.Distinct().ToList();

		if (distinctUnitIds.Count != request.UnitIds.Count)
			return Result.Failure<AssessmentResponse>(AssessmentErrors.DuplicateUnitIds);

		if (distinctUnitIds.Count < 2)
			return Result.Failure<AssessmentResponse>(AssessmentErrors.AtLeastTwoUnitsRequired);

		var existingUnitsCount = await _context.Units.CountAsync(u => distinctUnitIds.Contains(u.Id), cancellationToken);

		if (existingUnitsCount != distinctUnitIds.Count)
			return Result.Failure<AssessmentResponse>(AssessmentErrors.UnitNotFound);

		var assessment = new Assessment
		{
			Title = request.Title.Trim(),
			Description = request.Description?.Trim(),
			Type = AssessmentType.ComprehensiveExam,
			TimeLimitMinutes = request.TimeLimitMinutes,
			PassingScore = request.PassingScore,
			MaxAttempts = request.MaxAttempts,
			IsPublished = false,
			AssessmentUnits = distinctUnitIds.Select(unitId => new AssessmentUnit { UnitId = unitId }).ToList()
		};

		await _context.Assessments.AddAsync(assessment, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		var response = ToEmptyResponse(assessment) with { UnitIds = distinctUnitIds };

		return Result.Success(response);
	}

	public async Task<Result> UpdateAsync(Guid id, UpdateAssessmentRequest request, CancellationToken cancellationToken = default)
	{
		if (await _context.Assessments.SingleOrDefaultAsync(a => a.Id == id, cancellationToken) is not { } assessment)
			return Result.Failure(AssessmentErrors.AssessmentNotFound);

		if (assessment.IsPublished)
			return Result.Failure(AssessmentErrors.CannotModifyPublished);

		assessment.Title = request.Title.Trim();
		assessment.Description = request.Description?.Trim();
		assessment.TimeLimitMinutes = request.TimeLimitMinutes;
		assessment.PassingScore = request.PassingScore;
		assessment.MaxAttempts = request.MaxAttempts;
		assessment.UpdatedAt = DateTime.UtcNow;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> UpdateComprehensiveExamUnitsAsync(Guid id, UpdateComprehensiveExamUnitsRequest request, CancellationToken cancellationToken = default)
	{
		if (await _context.Assessments
				.Include(a => a.AssessmentUnits)
				.SingleOrDefaultAsync(a => a.Id == id, cancellationToken) is not { } assessment)
			return Result.Failure(AssessmentErrors.AssessmentNotFound);

		if (assessment.Type != AssessmentType.ComprehensiveExam)
			return Result.Failure(AssessmentErrors.AssessmentNotFound);

		if (assessment.IsPublished)
			return Result.Failure(AssessmentErrors.CannotModifyPublished);

		var distinctUnitIds = request.UnitIds.Distinct().ToList();

		if (distinctUnitIds.Count != request.UnitIds.Count)
			return Result.Failure(AssessmentErrors.DuplicateUnitIds);

		if (distinctUnitIds.Count < 2)
			return Result.Failure(AssessmentErrors.AtLeastTwoUnitsRequired);

		var existingUnitsCount = await _context.Units.CountAsync(u => distinctUnitIds.Contains(u.Id), cancellationToken);

		if (existingUnitsCount != distinctUnitIds.Count)
			return Result.Failure(AssessmentErrors.UnitNotFound);

		_context.AssessmentUnits.RemoveRange(assessment.AssessmentUnits);
		assessment.AssessmentUnits = distinctUnitIds.Select(unitId => new AssessmentUnit { AssessmentId = id, UnitId = unitId }).ToList();
		assessment.UpdatedAt = DateTime.UtcNow;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var assessment = await _context.Assessments
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (assessment is null)
            return Result.Failure(AssessmentErrors.AssessmentNotFound);

        var attempts = await _context.AssessmentAttempts
            .Where(a => a.AssessmentId == id)
            .ToListAsync(cancellationToken);

        var attemptIds = attempts
            .Select(a => a.Id)
            .ToList();

        if (attemptIds.Count > 0)
        {
            var attemptAnswers = await _context.AssessmentAttemptAnswers
                .Where(a => attemptIds.Contains(a.AttemptId))
                .ToListAsync(cancellationToken);

            _context.AssessmentAttemptAnswers.RemoveRange(attemptAnswers);

            _context.AssessmentAttempts.RemoveRange(attempts);
        }

        var questions = await _context.Questions
            .Where(q => q.AssessmentId == id)
            .ToListAsync(cancellationToken);

        var questionIds = questions
            .Select(q => q.Id)
            .ToList();

        if (questionIds.Count > 0)
        {
            var questionAnswers = await _context.QuestionAnswers
                .Where(a => questionIds.Contains(a.QuestionId))
                .ToListAsync(cancellationToken);

            _context.QuestionAnswers.RemoveRange(questionAnswers);

            _context.Questions.RemoveRange(questions);
        }

        _context.Assessments.Remove(assessment);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> PublishAsync(Guid id, CancellationToken cancellationToken = default)
	{
		var assessment = await _context.Assessments
			.Include(a => a.Questions)
				.ThenInclude(q => q.Answers)
			.Include(a => a.AssessmentUnits)
			.SingleOrDefaultAsync(a => a.Id == id, cancellationToken);

		if (assessment is null)
			return Result.Failure(AssessmentErrors.AssessmentNotFound);

		if (assessment.IsPublished)
			return Result.Failure(AssessmentErrors.AlreadyPublished);

		var reasons = Validate(assessment);

		if (reasons.Count > 0)
			return Result.Failure(AssessmentErrors.PublishValidationFailed(reasons));

		assessment.IsPublished = true;
		assessment.UpdatedAt = DateTime.UtcNow;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> UnpublishAsync(Guid id, CancellationToken cancellationToken = default)
	{
		if (await _context.Assessments.SingleOrDefaultAsync(a => a.Id == id, cancellationToken) is not { } assessment)
			return Result.Failure(AssessmentErrors.AssessmentNotFound);

		if (!assessment.IsPublished)
			return Result.Failure(AssessmentErrors.NotPublished);

		assessment.IsPublished = false;
		assessment.UpdatedAt = DateTime.UtcNow;

		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success();
	}

	// Full pre-publish validation per the spec: scope, questions, answers,
	// ordering and the assessment-level numeric settings all have to be
	// sound before a student can ever see this assessment.
	private static List<string> Validate(Assessment assessment)
	{
		var reasons = new List<string>();

		if (string.IsNullOrWhiteSpace(assessment.Title))
			reasons.Add("Title is required.");

		if (assessment.TimeLimitMinutes <= 0)
			reasons.Add("Time limit must be greater than zero.");

		if (assessment.PassingScore is <= 0 or > 100)
			reasons.Add("Passing score must be between 1 and 100.");

		if (assessment.MaxAttempts <= 0)
			reasons.Add("Max attempts must be greater than zero.");

		switch (assessment.Type)
		{
			case AssessmentType.LessonQuiz when assessment.LessonId is null:
				reasons.Add("A lesson quiz must be linked to a lesson.");
				break;
			case AssessmentType.UnitExam when assessment.UnitId is null:
				reasons.Add("A unit exam must be linked to a unit.");
				break;
			case AssessmentType.ComprehensiveExam when assessment.AssessmentUnits.Count < 2:
				reasons.Add("A comprehensive exam must cover at least two units.");
				break;
		}

		if (assessment.Questions.Count == 0)
		{
			reasons.Add("Assessment must have at least one question.");
			return reasons;
		}

		var questionOrders = assessment.Questions.Select(q => q.Order).ToList();

		if (questionOrders.Distinct().Count() != questionOrders.Count)
			reasons.Add("Questions have duplicate order values.");

		foreach (var question in assessment.Questions)
		{
			if (question.Answers.Count < 2)
				reasons.Add($"Question \"{question.Text}\" must have at least 2 answers.");

			if (question.Answers.Count(a => a.IsCorrect) != 1)
				reasons.Add($"Question \"{question.Text}\" must have exactly 1 correct answer.");

			var answerOrders = question.Answers.Select(a => a.Order).ToList();

			if (answerOrders.Distinct().Count() != answerOrders.Count)
				reasons.Add($"Question \"{question.Text}\" has duplicate answer order values.");
		}

		return reasons;
	}

	private static AssessmentResponse ToEmptyResponse(Assessment assessment) =>
		new(
			assessment.Id,
			assessment.Title,
			assessment.Description,
			assessment.Type,
			assessment.TimeLimitMinutes,
			assessment.PassingScore,
			assessment.MaxAttempts,
			assessment.IsPublished,
			assessment.LessonId,
			assessment.UnitId,
			[],
			[]
		);
}
