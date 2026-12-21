using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.UI;
using Microsoft.EntityFrameworkCore;
using TOEIC.AppEntities;
using TOEIC.Authorization;
using TOEIC.Toeic.Dto;

namespace TOEIC.Toeic.Questions;

[AbpAuthorize]
public class QuestionAppService : TOEICAppServiceBase, IQuestionAppService
{
    private readonly IRepository<Question, int> _questionRepository;
    private readonly IRepository<Passage, int> _passageRepository;
    private readonly IRepository<Exam, int> _examRepository;

    public QuestionAppService(
        IRepository<Question, int> questionRepository,
        IRepository<Passage, int> passageRepository,
        IRepository<Exam, int> examRepository)
    {
        _questionRepository = questionRepository;
        _passageRepository = passageRepository;
        _examRepository = examRepository;
    }

    public async Task<List<QuestionDto>> GetByExamAsync(GetQuestionsByExamInput input)
    {
        return await _questionRepository.GetAll()
            .Where(q => q.ExamId == input.ExamId)
            .WhereIf(input.PartNumber.HasValue, q => q.PartNumber == input.PartNumber.Value)
            .OrderBy(q => q.QuestionNumber)
            .Select(q => new QuestionDto
            {
                Id = q.Id,
                ExamId = q.ExamId,
                PassageId = q.PassageId,
                PartNumber = q.PartNumber,
                SkillType = q.SkillType,
                QuestionNumber = q.QuestionNumber,
                Content = q.Content,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                CorrectAnswer = q.CorrectAnswer,
                Explanation = q.Explanation,
                AudioUrl = q.AudioUrl,
                ImageUrl = q.ImageUrl,
                Transcript = q.Transcript
            })
            .ToListAsync();
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task<QuestionDto> CreateAsync(CreateQuestionDto input)
    {
        var examExists = await _examRepository.GetAll().AnyAsync(e => e.Id == input.ExamId);
        if (!examExists)
        {
            throw new UserFriendlyException("Exam not found.");
        }

        var question = new Question
        {
            ExamId = input.ExamId,
            PassageId = input.PassageId,
            PartNumber = input.PartNumber,
            SkillType = ToeicScoreCalculator.GetSkillType(input.PartNumber),
            QuestionNumber = input.QuestionNumber,
            Content = input.Content,
            OptionA = input.OptionA,
            OptionB = input.OptionB,
            OptionC = input.OptionC,
            OptionD = input.OptionD,
            CorrectAnswer = input.CorrectAnswer.Trim().ToUpperInvariant(),
            Explanation = input.Explanation,
            AudioUrl = input.AudioUrl,
            ImageUrl = input.ImageUrl,
            Transcript = input.Transcript
        };

        await _questionRepository.InsertAndGetIdAsync(question);

        return MapToQuestionDto(question);
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task<int> BulkCreateAsync(BulkCreateQuestionsDto input)
    {
        var examExists = await _examRepository.GetAll().AnyAsync(e => e.Id == input.ExamId);
        if (!examExists)
        {
            throw new UserFriendlyException("Exam not found.");
        }

        var count = 0;
        foreach (var item in input.Questions)
        {
            var question = new Question
            {
                ExamId = input.ExamId,
                PassageId = item.PassageId,
                PartNumber = item.PartNumber,
                SkillType = ToeicScoreCalculator.GetSkillType(item.PartNumber),
                QuestionNumber = item.QuestionNumber,
                Content = item.Content,
                OptionA = item.OptionA,
                OptionB = item.OptionB,
                OptionC = item.OptionC,
                OptionD = item.OptionD,
                CorrectAnswer = item.CorrectAnswer.Trim().ToUpperInvariant(),
                Explanation = item.Explanation,
                AudioUrl = item.AudioUrl,
                ImageUrl = item.ImageUrl,
                Transcript = item.Transcript
            };

            await _questionRepository.InsertAsync(question);
            count++;
        }

        return count;
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task<QuestionDto> UpdateAsync(UpdateQuestionDto input)
    {
        var question = await _questionRepository.FirstOrDefaultAsync(input.Id);
        if (question == null)
        {
            throw new UserFriendlyException("Question not found.");
        }

        question.PassageId = input.PassageId;
        question.PartNumber = input.PartNumber;
        question.SkillType = ToeicScoreCalculator.GetSkillType(input.PartNumber);
        question.QuestionNumber = input.QuestionNumber;
        question.Content = input.Content;
        question.OptionA = input.OptionA;
        question.OptionB = input.OptionB;
        question.OptionC = input.OptionC;
        question.OptionD = input.OptionD;
        question.CorrectAnswer = input.CorrectAnswer.Trim().ToUpperInvariant();
        question.Explanation = input.Explanation;
        question.AudioUrl = input.AudioUrl;
        question.ImageUrl = input.ImageUrl;
        question.Transcript = input.Transcript;

        await _questionRepository.UpdateAsync(question);

        return MapToQuestionDto(question);
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task DeleteAsync(int id)
    {
        await _questionRepository.DeleteAsync(id);
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task<PassageDto> CreatePassageAsync(CreatePassageDto input)
    {
        var examExists = await _examRepository.GetAll().AnyAsync(e => e.Id == input.ExamId);
        if (!examExists)
        {
            throw new UserFriendlyException("Exam not found.");
        }

        var passage = new Passage
        {
            ExamId = input.ExamId,
            PartNumber = input.PartNumber,
            Title = input.Title,
            Content = input.Content,
            AudioUrl = input.AudioUrl,
            ImageUrl = input.ImageUrl,
            Transcript = input.Transcript,
            OrderIndex = input.OrderIndex
        };

        await _passageRepository.InsertAndGetIdAsync(passage);

        return new PassageDto
        {
            Id = passage.Id,
            ExamId = passage.ExamId,
            PartNumber = passage.PartNumber,
            Title = passage.Title,
            Content = passage.Content,
            AudioUrl = passage.AudioUrl,
            ImageUrl = passage.ImageUrl,
            Transcript = passage.Transcript,
            OrderIndex = passage.OrderIndex
        };
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task<PassageDto> UpdatePassageAsync(UpdatePassageDto input)
    {
        var passage = await _passageRepository.FirstOrDefaultAsync(input.Id);
        if (passage == null)
        {
            throw new UserFriendlyException("Passage not found.");
        }

        passage.PartNumber = input.PartNumber;
        passage.Title = input.Title;
        passage.Content = input.Content;
        passage.AudioUrl = input.AudioUrl;
        passage.ImageUrl = input.ImageUrl;
        passage.Transcript = input.Transcript;
        passage.OrderIndex = input.OrderIndex;

        await _passageRepository.UpdateAsync(passage);

        return new PassageDto
        {
            Id = passage.Id,
            ExamId = passage.ExamId,
            PartNumber = passage.PartNumber,
            Title = passage.Title,
            Content = passage.Content,
            AudioUrl = passage.AudioUrl,
            ImageUrl = passage.ImageUrl,
            Transcript = passage.Transcript,
            OrderIndex = passage.OrderIndex
        };
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task DeletePassageAsync(int id)
    {
        var linkedQuestions = await _questionRepository.GetAll()
            .Where(q => q.PassageId == id)
            .ToListAsync();

        foreach (var q in linkedQuestions)
        {
            q.PassageId = null;
            await _questionRepository.UpdateAsync(q);
        }

        await _passageRepository.DeleteAsync(id);
    }

    private static QuestionDto MapToQuestionDto(Question q)
    {
        return new QuestionDto
        {
            Id = q.Id,
            ExamId = q.ExamId,
            PassageId = q.PassageId,
            PartNumber = q.PartNumber,
            SkillType = q.SkillType,
            QuestionNumber = q.QuestionNumber,
            Content = q.Content,
            OptionA = q.OptionA,
            OptionB = q.OptionB,
            OptionC = q.OptionC,
            OptionD = q.OptionD,
            CorrectAnswer = q.CorrectAnswer,
            Explanation = q.Explanation,
            AudioUrl = q.AudioUrl,
            ImageUrl = q.ImageUrl,
            Transcript = q.Transcript
        };
    }
}
