using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;
using TOEIC.AppEntities;

namespace TOEIC.Toeic.Dto;

public class ExamDto : EntityDto<int>
{
    public string Title { get; set; }
    public string Description { get; set; }
    public ExamType ExamType { get; set; }
    public int DurationMinutes { get; set; }
    public int TotalQuestions { get; set; }
    public ExamStatus Status { get; set; }
    public string AudioUrl { get; set; }
    public string ThumbnailUrl { get; set; }
    public DateTime CreationTime { get; set; }
    public int QuestionCount { get; set; }
}

public class ExamDetailDto : ExamDto
{
    public List<PassageDto> Passages { get; set; } = new();
    public List<QuestionDto> Questions { get; set; } = new();
}

public class GetExamsInput : PagedResultRequestDto
{
    public string Keyword { get; set; }
    public ExamType? ExamType { get; set; }
    public ExamStatus? Status { get; set; }
}

public class CreateExamDto
{
    [Required]
    [StringLength(256)]
    public string Title { get; set; }

    [StringLength(2000)]
    public string Description { get; set; }

    public ExamType ExamType { get; set; } = ExamType.FullTest;

    [Range(1, 300)]
    public int DurationMinutes { get; set; } = 120;

    [Range(1, 500)]
    public int TotalQuestions { get; set; } = 200;

    [StringLength(500)]
    public string AudioUrl { get; set; }

    [StringLength(500)]
    public string ThumbnailUrl { get; set; }
}

public class UpdateExamDto : CreateExamDto
{
    public int Id { get; set; }
    public ExamStatus Status { get; set; }
}
