using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;

namespace TOEIC.AppEntities;

[Table("AppUserExamAttempts")]
public class UserExamAttempt : FullAuditedEntity<long>
{
    public long UserId { get; set; }

    public int ExamId { get; set; }

    [ForeignKey(nameof(ExamId))]
    public virtual Exam Exam { get; set; }

    public int? ExamSessionId { get; set; }

    [ForeignKey(nameof(ExamSessionId))]
    public virtual ExamSession ExamSession { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public int TimeSpentSeconds { get; set; }

    public AttemptStatus Status { get; set; } = AttemptStatus.InProgress;

    public int ListeningCorrectCount { get; set; }

    public int ReadingCorrectCount { get; set; }

    public int TotalCorrectCount { get; set; }

    public int TotalQuestions { get; set; }

    public int ListeningScore { get; set; }

    public int ReadingScore { get; set; }

    public int TotalScore { get; set; }

    public virtual ICollection<UserAnswer> Answers { get; set; } = new List<UserAnswer>();
}
