using System.Collections.Generic;
using TOEIC.AppEntities;

namespace TOEIC.Toeic.Import;

public class ParsedPassageDto
{
    public int TempKey { get; set; }
    public QuestionPart PartNumber { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public int OrderIndex { get; set; }
}

public class ParsedQuestionDto
{
    public int? PassageTempKey { get; set; }
    public QuestionPart PartNumber { get; set; }
    public int QuestionNumber { get; set; }
    public string Content { get; set; }
    public string OptionA { get; set; }
    public string OptionB { get; set; }
    public string OptionC { get; set; }
    public string OptionD { get; set; }
    public string CorrectAnswer { get; set; }
    public string Explanation { get; set; }
}

public class ParsedWordExamDto
{
    public string FileName { get; set; }
    public int TotalQuestions { get; set; }
    public int Part5Count { get; set; }
    public int Part6Count { get; set; }
    public int Part7Count { get; set; }
    public List<ParsedPassageDto> Passages { get; set; } = new();
    public List<ParsedQuestionDto> Questions { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
}

public class ImportWordResultDto
{
    public int ExamId { get; set; }
    public string Title { get; set; }
    public int TotalQuestions { get; set; }
    public int PassageCount { get; set; }
    public int Part5Count { get; set; }
    public int Part6Count { get; set; }
    public int Part7Count { get; set; }
    public List<string> Warnings { get; set; } = new();
}
