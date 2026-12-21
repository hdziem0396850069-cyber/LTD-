using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;

namespace TOEIC.AppEntities;

[Table("AppQuestions")]
public class Question : FullAuditedEntity<int>
{
    public int ExamId { get; set; }

    [ForeignKey(nameof(ExamId))]
    public virtual Exam Exam { get; set; }

    public int? PassageId { get; set; }

    [ForeignKey(nameof(PassageId))]
    public virtual Passage Passage { get; set; }

    public QuestionPart PartNumber { get; set; }

    public SkillType SkillType { get; set; }

    public int QuestionNumber { get; set; }

    [StringLength(2000)]
    public string Content { get; set; }

    [Required]
    [StringLength(500)]
    public string OptionA { get; set; }

    [Required]
    [StringLength(500)]
    public string OptionB { get; set; }

    [Required]
    [StringLength(500)]
    public string OptionC { get; set; }

    [StringLength(500)]
    public string OptionD { get; set; }

    [Required]
    [StringLength(10)]
    public string CorrectAnswer { get; set; }

    [StringLength(4000)]
    public string Explanation { get; set; }

    [StringLength(500)]
    public string AudioUrl { get; set; }

    [StringLength(500)]
    public string ImageUrl { get; set; }

    [StringLength(4000)]
    public string Transcript { get; set; }
}
