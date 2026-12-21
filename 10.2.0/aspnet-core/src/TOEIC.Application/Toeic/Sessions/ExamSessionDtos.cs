using System;
using System.ComponentModel.DataAnnotations;
using Abp.Application.Services.Dto;

namespace TOEIC.Toeic.Sessions;

public class ExamSessionDto : EntityDto<int>
{
    public int ExamId { get; set; }
    public string ExamTitle { get; set; }
    public int ExamDurationMinutes { get; set; }
    public int ExamTotalQuestions { get; set; }
    public string SessionName { get; set; }
    public string SessionCode { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsActive { get; set; }
}

public class CreateExamSessionDto
{
    public int ExamId { get; set; }

    [Required]
    [StringLength(256)]
    public string SessionName { get; set; }

    [StringLength(50)]
    public string SessionCode { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateExamSessionDto : CreateExamSessionDto
{
    public int Id { get; set; }
}
