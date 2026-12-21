using System;
using System.Linq;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using TOEIC.AppEntities;
using TOEIC.Authorization;

namespace TOEIC.Toeic.Statistics;

[AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
public class StatisticsAppService : TOEICAppServiceBase, IStatisticsAppService
{
    private readonly IRepository<Exam, int> _examRepository;
    private readonly IRepository<UserExamAttempt, long> _attemptRepository;
    private readonly IRepository<UserAnswer, long> _userAnswerRepository;

    public StatisticsAppService(
        IRepository<Exam, int> examRepository,
        IRepository<UserExamAttempt, long> attemptRepository,
        IRepository<UserAnswer, long> userAnswerRepository)
    {
        _examRepository = examRepository;
        _attemptRepository = attemptRepository;
        _userAnswerRepository = userAnswerRepository;
    }

    public async Task<AdminStatisticsDto> GetDashboardAsync(GetAdminStatisticsInput input)
    {
        input ??= new GetAdminStatisticsInput();
        var topN = input.TopWrongCount > 0 ? input.TopWrongCount : 10;
        var passThreshold = input.PassThresholdPercent > 0 ? input.PassThresholdPercent : 50.0;

        var totalExams = await _examRepository.CountAsync();
        var publishedExams = await _examRepository.CountAsync(e => e.Status == ExamStatus.Published);

        var completedAttempts = await _attemptRepository.GetAll()
            .Where(a => a.Status == AttemptStatus.Completed)
            .WhereIf(input.ExamId.HasValue, a => a.ExamId == input.ExamId.Value)
            .Select(a => new
            {
                a.TotalCorrectCount,
                a.TotalQuestions,
                a.TotalScore
            })
            .ToListAsync();

        var totalAttempts = completedAttempts.Count;
        var avgCorrect = totalAttempts > 0
            ? Math.Round(completedAttempts.Average(a => a.TotalCorrectCount), 1)
            : 0;
        var avgScore = totalAttempts > 0
            ? Math.Round(completedAttempts.Average(a => a.TotalScore), 1)
            : 0;

        var passedCount = completedAttempts.Count(a =>
            a.TotalQuestions > 0 && ((double)a.TotalCorrectCount / a.TotalQuestions * 100.0) >= passThreshold);
        var passRate = totalAttempts > 0
            ? Math.Round((double)passedCount / totalAttempts * 100.0, 1)
            : 0;

        var topWrongRaw = await _userAnswerRepository.GetAll()
            .Include(ua => ua.Attempt)
            .Include(ua => ua.Question)
                .ThenInclude(q => q.Exam)
            .Where(ua => ua.Attempt.Status == AttemptStatus.Completed)
            .WhereIf(input.ExamId.HasValue, ua => ua.Attempt.ExamId == input.ExamId.Value)
            .GroupBy(ua => new
            {
                ua.QuestionId,
                ua.Question.ExamId,
                ExamTitle = ua.Question.Exam.Title,
                ua.Question.PartNumber,
                ua.Question.QuestionNumber,
                ua.Question.Content
            })
            .Select(g => new
            {
                g.Key.QuestionId,
                g.Key.ExamId,
                g.Key.ExamTitle,
                g.Key.PartNumber,
                g.Key.QuestionNumber,
                g.Key.Content,
                TotalAnswered = g.Count(),
                WrongCount = g.Count(x => !x.IsCorrect)
            })
            .Where(x => x.WrongCount > 0)
            .OrderByDescending(x => (double)x.WrongCount / x.TotalAnswered)
            .ThenByDescending(x => x.WrongCount)
            .Take(topN)
            .ToListAsync();

        var topWrong = topWrongRaw.Select(x => new TopWrongQuestionDto
        {
            QuestionId = x.QuestionId,
            ExamId = x.ExamId,
            ExamTitle = x.ExamTitle,
            PartNumber = x.PartNumber,
            QuestionNumber = x.QuestionNumber,
            Content = x.Content,
            TotalAnswered = x.TotalAnswered,
            WrongCount = x.WrongCount,
            WrongRatePercent = x.TotalAnswered > 0
                ? Math.Round((double)x.WrongCount / x.TotalAnswered * 100.0, 1)
                : 0
        }).ToList();

        return new AdminStatisticsDto
        {
            TotalExams = totalExams,
            PublishedExams = publishedExams,
            TotalAttempts = totalAttempts,
            AverageCorrectCount = avgCorrect,
            AverageScore = avgScore,
            PassRatePercent = passRate,
            TopWrongQuestions = topWrong
        };
    }
}
