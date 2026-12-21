using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities;

namespace TOEIC.AppEntities;

[Table("AppUserAnswers")]
public class UserAnswer : Entity<long>
{
    public long AttemptId { get; set; }

    [ForeignKey(nameof(AttemptId))]
    public virtual UserExamAttempt Attempt { get; set; }

    public int QuestionId { get; set; }

    [ForeignKey(nameof(QuestionId))]
    public virtual Question Question { get; set; }

    [StringLength(10)]
    public string SelectedAnswer { get; set; }

    public bool IsCorrect { get; set; }
}
