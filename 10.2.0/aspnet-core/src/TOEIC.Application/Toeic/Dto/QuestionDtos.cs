using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using TOEIC.AppEntities;

namespace TOEIC.Toeic.Dto;

public class PassageDto : EntityDto<int>
{
    public int ExamId { get; set; }
    public QuestionPart PartNumber { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public string AudioUrl { get; set; }
    public string ImageUrl { get; set; }
    public string Transcript { get; set; }
    public int OrderIndex { get; set; }
}

public class CreatePassageDto
{
    public int ExamId { get; set; }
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
}

public class QuestionDto : EntityDto<int>
{
    public int ExamId { get; set; }
    public int? PassageId { get; set; }
    public QuestionPart PartNumber { get; set; }
    public SkillType SkillType { get; set; }
    public int QuestionNumber { get; set; }
    public string Content { get; set; }
    public string OptionA { get; set; }
    public string OptionB { get; set; }
    public string OptionC { get; set; }
    public string OptionD { get; set; }
    public string CorrectAnswer { get; set; }
    public string Explanation { get; set; }
    public string AudioUrl { get; set; }
    public string ImageUrl { get; set; }
    public string Transcript { get; set; }
}

public class QuestionForTestDto : EntityDto<int>
{
    public int? PassageId { get; set; }
    public QuestionPart PartNumber { get; set; }
    public SkillType SkillType { get; set; }
    public int QuestionNumber { get; set; }
    public string Content { get; set; }
    public string OptionA { get; set; }
    public string OptionB { get; set; }
    public string OptionC { get; set; }
    public string OptionD { get; set; }
    public string AudioUrl { get; set; }
    public string ImageUrl { get; set; }
}

public class GetQuestionsByExamInput
{
    public int ExamId { get; set; }
    public QuestionPart? PartNumber { get; set; }
}

public class CreateQuestionDto
{
    public int ExamId { get; set; }
    public int? PassageId { get; set; }
    public QuestionPart PartNumber { get; set; }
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

public class UpdateQuestionDto : CreateQuestionDto
{
    public int Id { get; set; }
}

public class BulkCreateQuestionsDto
{
    public int ExamId { get; set; }
    public List<CreateQuestionDto> Questions { get; set; } = new();
}

public class UpdatePassageDto : CreatePassageDto
{
    public int Id { get; set; }
}
