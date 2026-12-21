using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.Runtime.Session;
using Abp.Timing;
using Abp.UI;
using Microsoft.EntityFrameworkCore;
using TOEIC.AppEntities;
using TOEIC.Toeic.Dto;

namespace TOEIC.Toeic.Attempts;

[AbpAuthorize]
public class ExamAttemptAppService : TOEICAppServiceBase, IExamAttemptAppService
{
    private readonly IRepository<Exam, int> _examRepository;
    private readonly IRepository<UserExamAttempt, long> _attemptRepository;
    private readonly IRepository<UserAnswer, long> _userAnswerRepository;

    public ExamAttemptAppService(
        IRepository<Exam, int> examRepository,
        IRepository<UserExamAttempt, long> attemptRepository,
        IRepository<UserAnswer, long> userAnswerRepository)
    {
        _examRepository = examRepository;
        _attemptRepository = attemptRepository;
        _userAnswerRepository = userAnswerRepository;
    }

    public async Task<StartAttemptOutput> StartAttemptAsync(StartAttemptInput input)
    {
        var userId = AbpSession.GetUserId();

        var exam = await _examRepository.GetAll()
            .Include(e => e.Passages)
            .Include(e => e.Questions)
            .FirstOrDefaultAsync(e => e.Id == input.ExamId);

        if (exam == null)
        {
            throw new UserFriendlyException("Exam not found.");
        }

        if (exam.Status != ExamStatus.Published)
        {
            throw new UserFriendlyException("This exam is not published yet.");
        }

        var attempt = new UserExamAttempt
        {
            UserId = userId,
            ExamId = exam.Id,
            StartTime = Clock.Now,
            Status = AttemptStatus.InProgress,
            TotalQuestions = exam.Questions.Count
        };

        await _attemptRepository.InsertAndGetIdAsync(attempt);

        return new StartAttemptOutput
        {
            AttemptId = attempt.Id,
            ExamId = exam.Id,
            ExamTitle = exam.Title,
            DurationMinutes = exam.DurationMinutes,
            StartTime = attempt.StartTime,
            Passages = exam.Passages
                .OrderBy(p => p.PartNumber)
                .ThenBy(p => p.OrderIndex)
                .Select(p => new PassageDto
                {
                    Id = p.Id,
                    ExamId = p.ExamId,
                    PartNumber = p.PartNumber,
                    Title = p.Title,
                    Content = p.Content,
                    AudioUrl = p.AudioUrl,
                    ImageUrl = p.ImageUrl,
                    OrderIndex = p.OrderIndex
                }).ToList(),
            Questions = exam.Questions
                .OrderBy(q => q.QuestionNumber)
                .Select(q => new QuestionForTestDto
                {
                    Id = q.Id,
                    PassageId = q.PassageId,
                    PartNumber = q.PartNumber,
                    SkillType = q.SkillType,
                    QuestionNumber = q.QuestionNumber,
                    Content = q.Content,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    AudioUrl = q.AudioUrl,
                    ImageUrl = q.ImageUrl
                }).ToList()
        };
    }

    public async Task SaveAnswerAsync(SaveAnswerInput input)
    {
        var userId = AbpSession.GetUserId();
        var attempt = await _attemptRepository.FirstOrDefaultAsync(a => a.Id == input.AttemptId && a.UserId == userId);
        if (attempt == null)
        {
            throw new UserFriendlyException("Attempt not found.");
        }

        if (attempt.Status != AttemptStatus.InProgress)
        {
            throw new UserFriendlyException("This attempt has already been submitted.");
        }

        var existing = await _userAnswerRepository.FirstOrDefaultAsync(ua =>
            ua.AttemptId == input.AttemptId && ua.QuestionId == input.QuestionId);

        var normalized = string.IsNullOrWhiteSpace(input.SelectedAnswer)
            ? null
            : input.SelectedAnswer.Trim().ToUpperInvariant();

        if (normalized == null)
        {
            if (existing != null)
            {
                await _userAnswerRepository.DeleteAsync(existing);
            }
            return;
        }

        if (existing == null)
        {
            await _userAnswerRepository.InsertAsync(new UserAnswer
            {
                AttemptId = input.AttemptId,
                QuestionId = input.QuestionId,
                SelectedAnswer = normalized,
                IsCorrect = false
            });
        }
        else
        {
            existing.SelectedAnswer = normalized;
            await _userAnswerRepository.UpdateAsync(existing);
        }
    }

    public async Task<AttemptResultDto> SubmitAttemptAsync(SubmitAttemptInput input)
    {
        var userId = AbpSession.GetUserId();

        var attempt = await _attemptRepository.GetAll()
            .Include(a => a.Exam)
                .ThenInclude(e => e.Questions)
            .FirstOrDefaultAsync(a => a.Id == input.AttemptId && a.UserId == userId);

        if (attempt == null)
        {
            throw new UserFriendlyException("Attempt not found.");
        }

        if (attempt.Status == AttemptStatus.Completed)
        {
            throw new UserFriendlyException("This attempt has already been submitted.");
        }

        var answerMap = input.Answers
            .GroupBy(a => a.QuestionId)
            .ToDictionary(g => g.Key, g => g.Last().SelectedAnswer?.Trim().ToUpperInvariant());

        int listeningCorrect = 0;
        int readingCorrect = 0;
        int totalListening = 0;
        int totalReading = 0;

        foreach (var question in attempt.Exam.Questions)
        {
            if (question.SkillType == SkillType.Listening)
                totalListening++;
            else
                totalReading++;

            answerMap.TryGetValue(question.Id, out var selected);
            var isCorrect = !string.IsNullOrEmpty(selected) &&
                            string.Equals(selected, question.CorrectAnswer, StringComparison.OrdinalIgnoreCase);

            if (isCorrect)
            {
                if (question.SkillType == SkillType.Listening)
                    listeningCorrect++;
                else
                    readingCorrect++;
            }

            await _userAnswerRepository.InsertAsync(new UserAnswer
            {
                AttemptId = attempt.Id,
                QuestionId = question.Id,
                SelectedAnswer = selected,
                IsCorrect = isCorrect
            });
        }

        attempt.EndTime = Clock.Now;
        attempt.TimeSpentSeconds = input.TimeSpentSeconds > 0
            ? input.TimeSpentSeconds
            : (int)(attempt.EndTime.Value - attempt.StartTime).TotalSeconds;
        attempt.Status = AttemptStatus.Completed;
        attempt.ListeningCorrectCount = listeningCorrect;
        attempt.ReadingCorrectCount = readingCorrect;
        attempt.TotalCorrectCount = listeningCorrect + readingCorrect;
        attempt.TotalQuestions = attempt.Exam.Questions.Count;
        attempt.ListeningScore = ToeicScoreCalculator.CalculateSectionScore(listeningCorrect, totalListening, SkillType.Listening);
        attempt.ReadingScore = ToeicScoreCalculator.CalculateSectionScore(readingCorrect, totalReading, SkillType.Reading);
        attempt.TotalScore = attempt.ListeningScore + attempt.ReadingScore;

        await _attemptRepository.UpdateAsync(attempt);
        await CurrentUnitOfWork.SaveChangesAsync();

        return await GetAttemptResultAsync(attempt.Id);
    }

    public async Task<AttemptResultDto> GetAttemptResultAsync(long attemptId)
    {
        var userId = AbpSession.GetUserId();

        var attempt = await _attemptRepository.GetAll()
            .Include(a => a.Exam)
            .Include(a => a.Answers)
                .ThenInclude(ua => ua.Question)
            .FirstOrDefaultAsync(a => a.Id == attemptId && a.UserId == userId);

        if (attempt == null)
        {
            throw new UserFriendlyException("Attempt not found.");
        }

        var reviews = attempt.Answers
            .OrderBy(a => a.Question.QuestionNumber)
            .Select(a => new AnswerReviewDto
            {
                QuestionId = a.QuestionId,
                QuestionNumber = a.Question.QuestionNumber,
                PartNumber = a.Question.PartNumber,
                SkillType = a.Question.SkillType,
                Content = a.Question.Content,
                OptionA = a.Question.OptionA,
                OptionB = a.Question.OptionB,
                OptionC = a.Question.OptionC,
                OptionD = a.Question.OptionD,
                SelectedAnswer = a.SelectedAnswer,
                CorrectAnswer = a.Question.CorrectAnswer,
                IsCorrect = a.IsCorrect,
                Explanation = a.Question.Explanation,
                Transcript = a.Question.Transcript
            }).ToList();

        var partAccuracies = reviews
            .GroupBy(r => r.PartNumber)
            .OrderBy(g => g.Key)
            .Select(g => new PartAccuracyDto
            {
                PartNumber = g.Key,
                TotalQuestions = g.Count(),
                CorrectCount = g.Count(x => x.IsCorrect),
                AccuracyPercent = g.Any() ? Math.Round((double)g.Count(x => x.IsCorrect) / g.Count() * 100, 1) : 0
            }).ToList();

        return new AttemptResultDto
        {
            Id = attempt.Id,
            ExamId = attempt.ExamId,
            ExamTitle = attempt.Exam.Title,
            StartTime = attempt.StartTime,
            EndTime = attempt.EndTime,
            TimeSpentSeconds = attempt.TimeSpentSeconds,
            Status = attempt.Status,
            ListeningCorrectCount = attempt.ListeningCorrectCount,
            ReadingCorrectCount = attempt.ReadingCorrectCount,
            TotalCorrectCount = attempt.TotalCorrectCount,
            TotalQuestions = attempt.TotalQuestions,
            ListeningScore = attempt.ListeningScore,
            ReadingScore = attempt.ReadingScore,
            TotalScore = attempt.TotalScore,
            PartAccuracies = partAccuracies,
            AnswerReviews = reviews
        };
    }

    public async Task<PagedResultDto<AttemptSummaryDto>> GetMyHistoryAsync(PagedResultRequestDto input)
    {
        var userId = AbpSession.GetUserId();

        var query = _attemptRepository.GetAll()
            .Include(a => a.Exam)
            .Where(a => a.UserId == userId);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(a => a.StartTime)
            .PageBy(input)
            .Select(a => new AttemptSummaryDto
            {
                Id = a.Id,
                ExamId = a.ExamId,
                ExamTitle = a.Exam.Title,
                StartTime = a.StartTime,
                EndTime = a.EndTime,
                TimeSpentSeconds = a.TimeSpentSeconds,
                Status = a.Status,
                ListeningCorrectCount = a.ListeningCorrectCount,
                ReadingCorrectCount = a.ReadingCorrectCount,
                TotalCorrectCount = a.TotalCorrectCount,
                TotalQuestions = a.TotalQuestions,
                ListeningScore = a.ListeningScore,
                ReadingScore = a.ReadingScore,
                TotalScore = a.TotalScore
            })
            .ToListAsync();

        return new PagedResultDto<AttemptSummaryDto>(totalCount, items);
    }

    public async Task<UserStatisticsDto> GetMyStatisticsAsync()
    {
        var userId = AbpSession.GetUserId();

        var attempts = await _attemptRepository.GetAll()
            .Where(a => a.UserId == userId)
            .ToListAsync();

        var completed = attempts.Where(a => a.Status == AttemptStatus.Completed).ToList();

        var completedIds = completed.Select(a => a.Id).ToList();
        var userAnswers = await _userAnswerRepository.GetAll()
            .Include(ua => ua.Question)
            .Where(ua => completedIds.Contains(ua.AttemptId))
            .ToListAsync();

        var partAccuracies = userAnswers
            .GroupBy(ua => ua.Question.PartNumber)
            .OrderBy(g => g.Key)
            .Select(g => new PartAccuracyDto
            {
                PartNumber = g.Key,
                TotalQuestions = g.Count(),
                CorrectCount = g.Count(x => x.IsCorrect),
                AccuracyPercent = g.Any() ? Math.Round((double)g.Count(x => x.IsCorrect) / g.Count() * 100, 1) : 0
            }).ToList();

        return new UserStatisticsDto
        {
            TotalAttempts = attempts.Count,
            CompletedAttempts = completed.Count,
            AverageTotalScore = completed.Any() ? Math.Round(completed.Average(a => a.TotalScore), 1) : 0,
            BestTotalScore = completed.Any() ? completed.Max(a => a.TotalScore) : 0,
            AverageListeningScore = completed.Any() ? Math.Round(completed.Average(a => a.ListeningScore), 1) : 0,
            AverageReadingScore = completed.Any() ? Math.Round(completed.Average(a => a.ReadingScore), 1) : 0,
            PartAccuracies = partAccuracies
        };
    }
}
