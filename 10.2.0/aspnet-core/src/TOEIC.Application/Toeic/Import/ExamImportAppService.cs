using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using TOEIC.AppEntities;
using TOEIC.Authorization;

namespace TOEIC.Toeic.Import;

[AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
public class ExamImportAppService : TOEICAppServiceBase, IExamImportAppService
{
    private readonly IRepository<Exam, int> _examRepository;
    private readonly IRepository<Passage, int> _passageRepository;
    private readonly IRepository<Question, int> _questionRepository;

    public ExamImportAppService(
        IRepository<Exam, int> examRepository,
        IRepository<Passage, int> passageRepository,
        IRepository<Question, int> questionRepository)
    {
        _examRepository = examRepository;
        _passageRepository = passageRepository;
        _questionRepository = questionRepository;
    }

    public Task<ParsedWordExamDto> PreviewWordAsync(Stream fileStream, string fileName)
    {
        var parsed = WordExamParser.Parse(fileStream, fileName);
        return Task.FromResult(parsed);
    }

    public async Task<ImportWordResultDto> ImportWordAsync(
        Stream fileStream,
        string fileName,
        string title,
        string description,
        int durationMinutes = 75)
    {
        var parsed = WordExamParser.Parse(fileStream, fileName);
        if (parsed.Questions.Count == 0)
        {
            throw new UserFriendlyException("Không tìm thấy câu hỏi hợp lệ trong file Word.");
        }

        var examTitle = string.IsNullOrWhiteSpace(title)
            ? Path.GetFileNameWithoutExtension(fileName)
            : title.Trim();

        var exam = new Exam
        {
            Title = examTitle,
            Description = description?.Trim(),
            ExamType = ExamType.PartPractice,
            DurationMinutes = durationMinutes > 0 ? durationMinutes : 75,
            TotalQuestions = parsed.TotalQuestions,
            Status = ExamStatus.Draft
        };

        var examId = await _examRepository.InsertAndGetIdAsync(exam);

        var passageIdMap = new Dictionary<int, int>();
        foreach (var p in parsed.Passages)
        {
            var passage = new Passage
            {
                ExamId = examId,
                PartNumber = p.PartNumber,
                Title = p.Title,
                Content = p.Content,
                OrderIndex = p.OrderIndex
            };

            var passageId = await _passageRepository.InsertAndGetIdAsync(passage);
            passageIdMap[p.TempKey] = passageId;
        }

        foreach (var q in parsed.Questions)
        {
            int? passageId = null;
            if (q.PassageTempKey.HasValue && passageIdMap.TryGetValue(q.PassageTempKey.Value, out var mappedId))
            {
                passageId = mappedId;
            }

            var question = new Question
            {
                ExamId = examId,
                PassageId = passageId,
                PartNumber = q.PartNumber,
                SkillType = ToeicScoreCalculator.GetSkillType(q.PartNumber),
                QuestionNumber = q.QuestionNumber,
                Content = q.Content,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                CorrectAnswer = q.CorrectAnswer,
                Explanation = q.Explanation
            };

            await _questionRepository.InsertAsync(question);
        }

        return new ImportWordResultDto
        {
            ExamId = examId,
            Title = examTitle,
            TotalQuestions = parsed.TotalQuestions,
            PassageCount = parsed.Passages.Count,
            Part5Count = parsed.Part5Count,
            Part6Count = parsed.Part6Count,
            Part7Count = parsed.Part7Count,
            Warnings = parsed.Warnings
        };
    }
}
