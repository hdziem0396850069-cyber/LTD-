using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;

namespace TOEIC.AppEntities;

[Table("AppExams")]
public class Exam : FullAuditedEntity<int>
{
    [Required]
    [StringLength(256)]
    public string Title { get; set; }

    [StringLength(2000)]
    public string Description { get; set; }

    public ExamType ExamType { get; set; } = ExamType.FullTest;

    public int DurationMinutes { get; set; } = 120;

    public int TotalQuestions { get; set; } = 200;

    public ExamStatus Status { get; set; } = ExamStatus.Draft;

    [StringLength(500)]
    public string AudioUrl { get; set; }

    [StringLength(500)]
    public string ThumbnailUrl { get; set; }

    public virtual ICollection<Passage> Passages { get; set; } = new List<Passage>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<UserExamAttempt> Attempts { get; set; } = new List<UserExamAttempt>();
}
