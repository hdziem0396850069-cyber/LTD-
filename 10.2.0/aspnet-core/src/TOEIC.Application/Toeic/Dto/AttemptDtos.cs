using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using TOEIC.AppEntities;

namespace TOEIC.Toeic.Dto;

public class StartAttemptInput
{
    public int ExamId { get; set; }
}

public class StartAttemptOutput
{
    public long AttemptId { get; set; }
    public int ExamId { get; set; }
    public string ExamTitle { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime StartTime { get; set; }
    public List<PassageDto> Passages { get; set; } = new();
    public List<QuestionForTestDto> Questions { get; set; } = new();
}

public class SubmitAnswerItemDto
{
    public int QuestionId { get; set; }
    public string SelectedAnswer { get; set; }
}

public class SaveAnswerInput
{
    public long AttemptId { get; set; }
    public int QuestionId { get; set; }
    /// <summary>
    /// Selected option ("A", "B", "C", "D") or null/empty to clear answer ("Bỏ chọn đáp án").
    /// </summary>
    public string SelectedAnswer { get; set; }
}

public class SubmitAttemptInput
{
    public long AttemptId { get; set; }
    public int TimeSpentSeconds { get; set; }
    public List<SubmitAnswerItemDto> Answers { get; set; } = new();
}

public class AttemptSummaryDto : EntityDto<long>
{
    public int ExamId { get; set; }
    public string ExamTitle { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int TimeSpentSeconds { get; set; }
    public AttemptStatus Status { get; set; }
    public int ListeningCorrectCount { get; set; }
    public int ReadingCorrectCount { get; set; }
    public int TotalCorrectCount { get; set; }
    public int TotalQuestions { get; set; }
    public int ListeningScore { get; set; }
    public int ReadingScore { get; set; }
    public int TotalScore { get; set; }
}

public class AnswerReviewDto
{
    public int QuestionId { get; set; }
    public int QuestionNumber { get; set; }
    public QuestionPart PartNumber { get; set; }
    public SkillType SkillType { get; set; }
    public string Content { get; set; }
    public string OptionA { get; set; }
    public string OptionB { get; set; }
    public string OptionC { get; set; }
    public string OptionD { get; set; }
    public string SelectedAnswer { get; set; }
    public string CorrectAnswer { get; set; }
    public bool IsCorrect { get; set; }
    public string Explanation { get; set; }
    public string Transcript { get; set; }
}

public class AttemptResultDto : AttemptSummaryDto
{
    public List<PartAccuracyDto> PartAccuracies { get; set; } = new();
    public List<AnswerReviewDto> AnswerReviews { get; set; } = new();
}

public class PartAccuracyDto
{
    public QuestionPart PartNumber { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectCount { get; set; }
    public double AccuracyPercent { get; set; }
}

public class UserStatisticsDto
{
    public int TotalAttempts { get; set; }
    public int CompletedAttempts { get; set; }
    public double AverageTotalScore { get; set; }
    public int BestTotalScore { get; set; }
    public double AverageListeningScore { get; set; }
    public double AverageReadingScore { get; set; }
    public List<PartAccuracyDto> PartAccuracies { get; set; } = new();
}
