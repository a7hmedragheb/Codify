using Codify.Api.Contracts.AssessmentAttempts;
using Codify.Api.Contracts.Assessments;
using Codify.Api.Entities;
using Codify.Api.Errors;

namespace Codify.Api.Services;

public class AssessmentAttemptService : IAssessmentAttemptService
{
	private readonly ApplicationDbContext _context;

	public AssessmentAttemptService(ApplicationDbContext context)
	{
		_context = context;
	}

	public async Task<Result<StudentAssessmentResponse>> GetForStudentAsync(Guid assessmentId, CancellationToken cancellationToken = default)
	{
		var assessment = await _context.Assessments
			.Include(a => a.Questions.OrderBy(q => q.Order))
				.ThenInclude(q => q.Answers.OrderBy(ans => ans.Order))
			.SingleOrDefaultAsync(a => a.Id == assessmentId && a.IsPublished, cancellationToken);

		// Deliberately the same NotFound error whether the assessment
		// doesn't exist or simply isn't published yet - students should
		// never be able to tell the difference between the two.
		if (assessment is null)
			return Result.Failure<StudentAssessmentResponse>(AssessmentErrors.AssessmentNotFound);

		return Result.Success(assessment.Adapt<StudentAssessmentResponse>());
	}

	public async Task<Result<StudentAssessmentResponse>> GetForStudentByLessonAsync(Guid lessonId, CancellationToken cancellationToken = default)
	{
		var assessment = await _context.Assessments
			.Include(a => a.Questions.OrderBy(q => q.Order))
				.ThenInclude(q => q.Answers.OrderBy(ans => ans.Order))
			.SingleOrDefaultAsync(a => a.LessonId == lessonId && a.IsPublished, cancellationToken);

		if (assessment is null)
			return Result.Failure<StudentAssessmentResponse>(AssessmentErrors.AssessmentNotFound);

		return Result.Success(assessment.Adapt<StudentAssessmentResponse>());
	}

	public async Task<Result<StudentAssessmentResponse>> GetForStudentByUnitAsync(Guid unitId, CancellationToken cancellationToken = default)
	{
		var assessment = await _context.Assessments
			.Include(a => a.Questions.OrderBy(q => q.Order))
				.ThenInclude(q => q.Answers.OrderBy(ans => ans.Order))
			.SingleOrDefaultAsync(a => a.UnitId == unitId && a.IsPublished, cancellationToken);

		if (assessment is null)
			return Result.Failure<StudentAssessmentResponse>(AssessmentErrors.AssessmentNotFound);

		return Result.Success(assessment.Adapt<StudentAssessmentResponse>());
	}

	public async Task<IEnumerable<AssessmentSummaryResponse>> GetPublishedComprehensiveExamsAsync(CancellationToken cancellationToken = default) =>
		await _context.Assessments
			.Where(a => a.Type == AssessmentType.ComprehensiveExam && a.IsPublished)
			.ProjectToType<AssessmentSummaryResponse>()
			.ToListAsync(cancellationToken);

	public async Task<Result<StartAttemptResponse>> StartAttemptAsync(Guid assessmentId, string userId, CancellationToken cancellationToken = default)
	{
		var assessment = await _context.Assessments
			.SingleOrDefaultAsync(a => a.Id == assessmentId && a.IsPublished, cancellationToken);

		if (assessment is null)
			return Result.Failure<StartAttemptResponse>(AssessmentErrors.AssessmentNotFound);

		var attempts = await _context.AssessmentAttempts
			.Where(a => a.AssessmentId == assessmentId && a.UserId == userId)
			.ToListAsync(cancellationToken);

		var activeAttempt = attempts.SingleOrDefault(a => a.Status == AttemptStatus.InProgress);

		if (activeAttempt is not null)
		{
			var deadline = activeAttempt.StartedAt.AddMinutes(assessment.TimeLimitMinutes);

			if (DateTime.UtcNow <= deadline)
			{
				// Reuse the still-valid in-progress attempt instead of
				// letting the student rack up extra attempts by re-hitting
				// "start".
				return Result.Success(new StartAttemptResponse(
					activeAttempt.Id,
					assessment.Id,
					activeAttempt.AttemptNumber,
					activeAttempt.StartedAt,
					deadline,
					assessment.TimeLimitMinutes
				));
			}

			// The previous in-progress attempt ran out the clock without
			// being submitted - close it out as Expired so it counts
			// towards MaxAttempts, then fall through to start a new one.
			activeAttempt.Status = AttemptStatus.Expired;
		}

		// `activeAttempt` (if any) is the same tracked instance that lives
		// inside `attempts`, so flipping it to Expired above is already
		// reflected in this count - do not add it again here.
		var consumedAttempts = attempts.Count(a => a.Status != AttemptStatus.InProgress);

		if (consumedAttempts >= assessment.MaxAttempts)
			return Result.Failure<StartAttemptResponse>(AssessmentAttemptErrors.MaxAttemptsReached);

		var attempt = new AssessmentAttempt
		{
			AssessmentId = assessmentId,
			UserId = userId,
			AttemptNumber = consumedAttempts + 1,
			Status = AttemptStatus.InProgress,
			StartedAt = DateTime.UtcNow
		};

		await _context.AssessmentAttempts.AddAsync(attempt, cancellationToken);
		await _context.SaveChangesAsync(cancellationToken);

		return Result.Success(new StartAttemptResponse(
			attempt.Id,
			assessment.Id,
			attempt.AttemptNumber,
			attempt.StartedAt,
			attempt.StartedAt.AddMinutes(assessment.TimeLimitMinutes),
			assessment.TimeLimitMinutes
		));
	}

	public async Task<Result<AttemptResultResponse>> SubmitAttemptAsync(Guid attemptId, string userId, SubmitAttemptRequest request, CancellationToken cancellationToken = default)
	{
		var attempt = await _context.AssessmentAttempts
			.Include(a => a.Assessment)
				.ThenInclude(a => a.Questions)
					.ThenInclude(q => q.Answers)
			.SingleOrDefaultAsync(a => a.Id == attemptId, cancellationToken);

		if (attempt is null)
			return Result.Failure<AttemptResultResponse>(AssessmentAttemptErrors.AttemptNotFound);

		if (attempt.UserId != userId)
			return Result.Failure<AttemptResultResponse>(AssessmentAttemptErrors.NotOwner);

		if (attempt.Status == AttemptStatus.Submitted)
			return Result.Failure<AttemptResultResponse>(AssessmentAttemptErrors.AlreadySubmitted);

		// Server-side clock is authoritative - never trust a frontend timer.
		var deadline = attempt.StartedAt.AddMinutes(attempt.Assessment.TimeLimitMinutes);

		if (attempt.Status == AttemptStatus.Expired || DateTime.UtcNow > deadline)
		{
			if (attempt.Status != AttemptStatus.Expired)
			{
				attempt.Status = AttemptStatus.Expired;
				await _context.SaveChangesAsync(cancellationToken);
			}

			return Result.Failure<AttemptResultResponse>(AssessmentAttemptErrors.Expired);
		}

		var questions = attempt.Assessment.Questions;
		var validQuestionIds = questions.Select(q => q.Id).ToHashSet();

		var hasInvalidReference = request.Answers.Any(a =>
			!validQuestionIds.Contains(a.QuestionId) ||
			(a.SelectedAnswerId.HasValue &&
			 questions.Single(q => q.Id == a.QuestionId).Answers.All(ans => ans.Id != a.SelectedAnswerId)));

		if (hasInvalidReference)
			return Result.Failure<AttemptResultResponse>(AssessmentAttemptErrors.InvalidAnswerSubmission);

		var score = 0;
		var totalMarks = 0;
		var attemptAnswers = new List<AssessmentAttemptAnswer>();

		foreach (var question in questions)
		{
			var submitted = request.Answers.FirstOrDefault(a => a.QuestionId == question.Id);
			var selectedAnswer = submitted?.SelectedAnswerId is { } selectedId
				? question.Answers.SingleOrDefault(a => a.Id == selectedId)
				: null;

			var isCorrect = selectedAnswer?.IsCorrect ?? false;
			var awardedMark = isCorrect ? question.Mark : 0;

			attemptAnswers.Add(new AssessmentAttemptAnswer
			{
				AttemptId = attempt.Id,
				QuestionId = question.Id,
				SelectedAnswerId = selectedAnswer?.Id,
				IsCorrect = isCorrect,
				AwardedMark = awardedMark
			});

			totalMarks += question.Mark;
			score += awardedMark;
		}

		var percentage = totalMarks > 0 ? Math.Round(score / (double)totalMarks * 100, 2) : 0;
		var isPassed = percentage >= attempt.Assessment.PassingScore;
		var submittedAt = DateTime.UtcNow;

		attempt.Score = score;
		attempt.TotalMarks = totalMarks;
		attempt.Percentage = percentage;
		attempt.IsPassed = isPassed;
		attempt.SubmittedAt = submittedAt;
		attempt.Status = AttemptStatus.Submitted;

		// Grading writes the attempt + every attempt-answer row together -
		// wrapped so a failure partway through never leaves an attempt
		// marked Submitted without its graded answers (or vice versa).
		var strategy = _context.Database.CreateExecutionStrategy();

		await strategy.ExecuteAsync(async () =>
		{
			await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

			await _context.AssessmentAttemptAnswers.AddRangeAsync(attemptAnswers, cancellationToken);
			await _context.SaveChangesAsync(cancellationToken);

			await transaction.CommitAsync(cancellationToken);
		});

		return Result.Success(new AttemptResultResponse(
			attempt.Id,
			attempt.AssessmentId,
			score,
			totalMarks,
			percentage,
			attempt.Assessment.PassingScore,
			isPassed,
			submittedAt
		));
	}

	public async Task<IEnumerable<AttemptHistoryResponse>> GetAttemptHistoryAsync(Guid assessmentId, string userId, CancellationToken cancellationToken = default) =>
		await _context.AssessmentAttempts
			.Where(a => a.AssessmentId == assessmentId && a.UserId == userId)
			.OrderByDescending(a => a.StartedAt)
			.ProjectToType<AttemptHistoryResponse>()
			.ToListAsync(cancellationToken);

	public async Task<Result<IEnumerable<AdminAttemptResponse>>> GetAdminAttemptsAsync(Guid assessmentId, CancellationToken cancellationToken = default)
	{
		var assessmentExists = await _context.Assessments.AnyAsync(a => a.Id == assessmentId, cancellationToken);

		if (!assessmentExists)
			return Result.Failure<IEnumerable<AdminAttemptResponse>>(AssessmentErrors.AssessmentNotFound);

		var attempts = await (
			from attempt in _context.AssessmentAttempts
			join user in _context.Users on attempt.UserId equals user.Id
			where attempt.AssessmentId == assessmentId
			orderby attempt.StartedAt descending
			select new AdminAttemptResponse(
				attempt.Id,
				attempt.UserId,
				user.FirstName + " " + user.LastName,
				user.Email!,
				attempt.AttemptNumber,
				attempt.Status,
				attempt.Score,
				attempt.TotalMarks,
				attempt.Percentage,
				attempt.IsPassed,
				attempt.StartedAt,
				attempt.SubmittedAt
			)
		).ToListAsync(cancellationToken);

		return Result.Success<IEnumerable<AdminAttemptResponse>>(attempts);
	}

	// NEW: answers Backend Requirements item #4 - "provide a real source for
	// Student Progress, or confirm Quiz Attempts is the source of truth".
	// This is that confirmation: progress is computed live from
	// AssessmentAttempt rows, nothing is separately tracked.
	public async Task<Result<StudentProgressResponse>> GetStudentProgressAsync(int studentCode, CancellationToken cancellationToken = default)
	{
		var student = await _context.Users.SingleOrDefaultAsync(u => u.Code == studentCode, cancellationToken);

		if (student is null)
			return Result.Failure<StudentProgressResponse>(StudentUnitAccessErrors.StudentNotFound);

		var attempts = await _context.AssessmentAttempts
			.Include(a => a.Assessment)
			.Where(a => a.UserId == student.Id && a.Status != AttemptStatus.InProgress)
			.ToListAsync(cancellationToken);

		var totalAttempts = attempts.Count;
		var passedAttempts = attempts.Count(a => a.IsPassed);
		var averagePercentage = totalAttempts > 0 ? Math.Round(attempts.Average(a => a.Percentage), 2) : 0;

		var perAssessment = attempts
			.GroupBy(a => a.Assessment)
			.Select(g => new StudentProgressAssessmentResponse(
				g.Key.Id,
				g.Key.Title,
				g.Key.Type,
				g.Count(),
				g.Max(a => (double?)a.Percentage),
				g.Any(a => a.IsPassed)
			))
			.OrderBy(x => x.AssessmentTitle)
			.ToList();

		return Result.Success(new StudentProgressResponse(studentCode, totalAttempts, passedAttempts, averagePercentage, perAssessment));
	}
}
