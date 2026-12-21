using System.Collections.Generic;
using TOEIC.AppEntities;

namespace TOEIC.Toeic.Statistics;

public class GetAdminStatisticsInput
{
    public int? ExamId { get; set; }
    public int TopWrongCount { get; set; } = 10;
    public double PassThresholdPercent { get; set; } = 50.0;
}

public class TopWrongQuestionDto
{
    public int QuestionId { get; set; }
    public int ExamId { get; set; }
    public string ExamTitle { get; set; }
    public QuestionPart PartNumber { get; set; }
    public int QuestionNumber { get; set; }
    public string Content { get; set; }
    public int TotalAnswered { get; set; }
    public int WrongCount { get; set; }
    public double WrongRatePercent { get; set; }
}

public class AdminStatisticsDto
{
    public int TotalExams { get; set; }
    public int PublishedExams { get; set; }
    public int TotalAttempts { get; set; }
    public double AverageCorrectCount { get; set; }
    public double AverageScore { get; set; }
    public double PassRatePercent { get; set; }
    public List<TopWrongQuestionDto> TopWrongQuestions { get; set; } = new();
}
