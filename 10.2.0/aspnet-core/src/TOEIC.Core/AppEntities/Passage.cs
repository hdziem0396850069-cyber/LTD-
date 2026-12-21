using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;

namespace TOEIC.AppEntities;

[Table("AppPassages")]
public class Passage : FullAuditedEntity<int>
{
    public int ExamId { get; set; }

    [ForeignKey(nameof(ExamId))]
    public virtual Exam Exam { get; set; }

    public QuestionPart PartNumber { get; set; }

    [StringLength(256)]
    public string Title { get; set; }

    public string Content { get; set; }

    [StringLength(500)]
    public string AudioUrl { get; set; }

    [StringLength(500)]
    public string ImageUrl { get; set; }

    public string Transcript { get; set; }

    public int OrderIndex { get; set; }

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
}
