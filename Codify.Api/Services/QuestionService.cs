using Codify.Api.Contracts.Answers;
using Codify.Api.Contracts.Assessments;
using Codify.Api.Contracts.Questions;
using Codify.Api.Entities;
using Codify.Api.Errors;

namespace Codify.Api.Services;

public class QuestionService : IQuestionService
{
    private readonly ApplicationDbContext _context;

    public QuestionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<QuestionResponse>> AddQuestionAsync(
        Guid assessmentId,
        CreateQuestionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (await _context.Assessments
                .SingleOrDefaultAsync(a => a.Id == assessmentId, cancellationToken)
            is not { } assessment)
        {
            return Result.Failure<QuestionResponse>(
                AssessmentErrors.AssessmentNotFound);
        }

        if (assessment.IsPublished)
            return Result.Failure<QuestionResponse>(
                AssessmentErrors.CannotModifyPublished);

        var question = new Question
        {
            AssessmentId = assessmentId,
            Text = request.Text.Trim(),
            Mark = request.Mark,
            Order = request.Order
        };

        await _context.Questions.AddAsync(question, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(
            new QuestionResponse(
                question.Id,
                question.Text,
                question.Mark,
                question.Order,
                []));
    }

    public async Task<Result> UpdateQuestionAsync(
        Guid questionId,
        UpdateQuestionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (await _context.Questions
                .Include(q => q.Assessment)
                .SingleOrDefaultAsync(q => q.Id == questionId, cancellationToken)
            is not { } question)
        {
            return Result.Failure(QuestionErrors.QuestionNotFound);
        }

        if (question.Assessment.IsPublished)
            return Result.Failure(AssessmentErrors.CannotModifyPublished);

        question.Text = request.Text.Trim();
        question.Mark = request.Mark;
        question.Order = request.Order;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteQuestionAsync(
        Guid questionId,
        CancellationToken cancellationToken = default)
    {
        var question = await _context.Questions
            .Include(q => q.Assessment)
            .Include(q => q.Answers)
            .SingleOrDefaultAsync(
                q => q.Id == questionId,
                cancellationToken);

        if (question is null)
            return Result.Failure(QuestionErrors.QuestionNotFound);

        if (question.Assessment.IsPublished)
            return Result.Failure(AssessmentErrors.CannotModifyPublished);

        var assessmentId = question.AssessmentId;

        // Delete answers first because QuestionAnswers.QuestionId
        // has a foreign key reference to Questions.Id.
        _context.QuestionAnswers.RemoveRange(question.Answers);

        // Delete the question after its answers are marked for deletion.
        _context.Questions.Remove(question);

        await _context.SaveChangesAsync(cancellationToken);

        // Keep question ordering consistent after deletion.
        await ResequenceQuestionsAsync(
            assessmentId,
            cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ReorderQuestionsAsync(
        Guid assessmentId,
        ReorderQuestionsRequest request,
        CancellationToken cancellationToken = default)
    {
        if (await _context.Assessments
                .SingleOrDefaultAsync(a => a.Id == assessmentId, cancellationToken)
            is not { } assessment)
        {
            return Result.Failure(AssessmentErrors.AssessmentNotFound);
        }

        if (assessment.IsPublished)
            return Result.Failure(AssessmentErrors.CannotModifyPublished);

        var questions = await _context.Questions
            .Where(q => q.AssessmentId == assessmentId)
            .ToListAsync(cancellationToken);

        if (questions.Count != request.OrderedQuestionIds.Count ||
            questions.Select(q => q.Id)
                .Except(request.OrderedQuestionIds)
                .Any())
        {
            return Result.Failure(QuestionErrors.QuestionNotFound);
        }

        for (var i = 0; i < request.OrderedQuestionIds.Count; i++)
        {
            questions
                .Single(q => q.Id == request.OrderedQuestionIds[i])
                .Order = i + 1;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<AnswerResponse>> AddAnswerAsync(
        Guid questionId,
        CreateAnswerRequest request,
        CancellationToken cancellationToken = default)
    {
        if (await _context.Questions
                .Include(q => q.Assessment)
                .Include(q => q.Answers)
                .SingleOrDefaultAsync(q => q.Id == questionId, cancellationToken)
            is not { } question)
        {
            return Result.Failure<AnswerResponse>(
                QuestionErrors.QuestionNotFound);
        }

        if (question.Assessment.IsPublished)
            return Result.Failure<AnswerResponse>(
                AssessmentErrors.CannotModifyPublished);

        if (request.IsCorrect)
        {
            foreach (var sibling in question.Answers)
                sibling.IsCorrect = false;
        }

        var answer = new QuestionAnswer
        {
            QuestionId = questionId,
            Text = request.Text.Trim(),
            IsCorrect = request.IsCorrect,
            Order = request.Order
        };

        await _context.QuestionAnswers.AddAsync(
            answer,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(
            answer.Adapt<AnswerResponse>());
    }

    public async Task<Result> UpdateAnswerAsync(
        Guid answerId,
        UpdateAnswerRequest request,
        CancellationToken cancellationToken = default)
    {
        if (await _context.QuestionAnswers
                .Include(a => a.Question)
                    .ThenInclude(q => q.Assessment)
                .Include(a => a.Question)
                    .ThenInclude(q => q.Answers)
                .SingleOrDefaultAsync(
                    a => a.Id == answerId,
                    cancellationToken)
            is not { } answer)
        {
            return Result.Failure(AnswerErrors.AnswerNotFound);
        }

        if (answer.Question.Assessment.IsPublished)
            return Result.Failure(AssessmentErrors.CannotModifyPublished);

        if (request.IsCorrect)
        {
            foreach (var sibling in answer.Question.Answers
                         .Where(a => a.Id != answerId))
            {
                sibling.IsCorrect = false;
            }
        }

        answer.Text = request.Text.Trim();
        answer.IsCorrect = request.IsCorrect;
        answer.Order = request.Order;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAnswerAsync(
        Guid answerId,
        CancellationToken cancellationToken = default)
    {
        if (await _context.QuestionAnswers
                .Include(a => a.Question)
                    .ThenInclude(q => q.Assessment)
                .SingleOrDefaultAsync(
                    a => a.Id == answerId,
                    cancellationToken)
            is not { } answer)
        {
            return Result.Failure(AnswerErrors.AnswerNotFound);
        }

        if (answer.Question.Assessment.IsPublished)
            return Result.Failure(AssessmentErrors.CannotModifyPublished);

        var questionId = answer.QuestionId;

        _context.QuestionAnswers.Remove(answer);

        await _context.SaveChangesAsync(cancellationToken);

        await ResequenceAnswersAsync(
            questionId,
            cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ReorderAnswersAsync(
        Guid questionId,
        ReorderAnswersRequest request,
        CancellationToken cancellationToken = default)
    {
        if (await _context.Questions
                .Include(q => q.Assessment)
                .SingleOrDefaultAsync(q => q.Id == questionId, cancellationToken)
            is not { } question)
        {
            return Result.Failure(QuestionErrors.QuestionNotFound);
        }

        if (question.Assessment.IsPublished)
            return Result.Failure(AssessmentErrors.CannotModifyPublished);

        var answers = await _context.QuestionAnswers
            .Where(a => a.QuestionId == questionId)
            .ToListAsync(cancellationToken);

        if (answers.Count != request.OrderedAnswerIds.Count ||
            answers.Select(a => a.Id)
                .Except(request.OrderedAnswerIds)
                .Any())
        {
            return Result.Failure(AnswerErrors.AnswerNotFound);
        }

        for (var i = 0; i < request.OrderedAnswerIds.Count; i++)
        {
            answers
                .Single(a => a.Id == request.OrderedAnswerIds[i])
                .Order = i + 1;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private async Task ResequenceQuestionsAsync(
        Guid assessmentId,
        CancellationToken cancellationToken)
    {
        var questions = await _context.Questions
            .Where(q => q.AssessmentId == assessmentId)
            .OrderBy(q => q.Order)
            .ToListAsync(cancellationToken);

        for (var i = 0; i < questions.Count; i++)
            questions[i].Order = i + 1;

        if (questions.Count > 0)
            await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task ResequenceAnswersAsync(
        Guid questionId,
        CancellationToken cancellationToken)
    {
        var answers = await _context.QuestionAnswers
            .Where(a => a.QuestionId == questionId)
            .OrderBy(a => a.Order)
            .ToListAsync(cancellationToken);

        for (var i = 0; i < answers.Count; i++)
            answers[i].Order = i + 1;

        if (answers.Count > 0)
            await _context.SaveChangesAsync(cancellationToken);
    }
}