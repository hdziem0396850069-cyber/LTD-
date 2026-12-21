using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Abp.UI;
using Microsoft.EntityFrameworkCore;
using TOEIC.AppEntities;
using TOEIC.Authorization;
using TOEIC.Toeic.Dto;

namespace TOEIC.Toeic.Exams;

[AbpAuthorize]
public class ExamAppService : TOEICAppServiceBase, IExamAppService
{
    private readonly IRepository<Exam, int> _examRepository;

    public ExamAppService(IRepository<Exam, int> examRepository)
    {
        _examRepository = examRepository;
    }

    public async Task<PagedResultDto<ExamDto>> GetAllAsync(GetExamsInput input)
    {
        var query = _examRepository.GetAll()
            .WhereIf(!string.IsNullOrWhiteSpace(input.Keyword),
                e => e.Title.Contains(input.Keyword) || e.Description.Contains(input.Keyword))
            .WhereIf(input.ExamType.HasValue, e => e.ExamType == input.ExamType.Value)
            .WhereIf(input.Status.HasValue, e => e.Status == input.Status.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(e => e.CreationTime)
            .PageBy(input)
            .Select(e => new ExamDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                ExamType = e.ExamType,
                DurationMinutes = e.DurationMinutes,
                TotalQuestions = e.TotalQuestions,
                Status = e.Status,
                AudioUrl = e.AudioUrl,
                ThumbnailUrl = e.ThumbnailUrl,
                CreationTime = e.CreationTime,
                QuestionCount = e.Questions.Count
            })
            .ToListAsync();

        return new PagedResultDto<ExamDto>(totalCount, items);
    }

    public async Task<ExamDetailDto> GetByIdAsync(int id)
    {
        var exam = await _examRepository.GetAll()
            .Include(e => e.Passages)
            .Include(e => e.Questions)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (exam == null)
        {
            throw new UserFriendlyException("Exam not found.");
        }

        return new ExamDetailDto
        {
            Id = exam.Id,
            Title = exam.Title,
            Description = exam.Description,
            ExamType = exam.ExamType,
            DurationMinutes = exam.DurationMinutes,
            TotalQuestions = exam.TotalQuestions,
            Status = exam.Status,
            AudioUrl = exam.AudioUrl,
            ThumbnailUrl = exam.ThumbnailUrl,
            CreationTime = exam.CreationTime,
            QuestionCount = exam.Questions.Count,
            Passages = exam.Passages
                .OrderBy(p => p.PartNumber)
                .ThenBy(p => p.OrderIndex)
                .Select(p => new PassageDto
                {
                    Id = p.Id,
                    ExamId = p.ExamId,
                    PartNumber = p.PartNumber,
                    Title = p.Title,
                    Content = p.Content,
                    AudioUrl = p.AudioUrl,
                    ImageUrl = p.ImageUrl,
                    Transcript = p.Transcript,
                    OrderIndex = p.OrderIndex
                }).ToList(),
            Questions = exam.Questions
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
                }).ToList()
        };
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task<ExamDto> CreateAsync(CreateExamDto input)
    {
        var exam = new Exam
        {
            Title = input.Title,
            Description = input.Description,
            ExamType = input.ExamType,
            DurationMinutes = input.DurationMinutes,
            TotalQuestions = input.TotalQuestions,
            AudioUrl = input.AudioUrl,
            ThumbnailUrl = input.ThumbnailUrl,
            Status = ExamStatus.Draft
        };

        await _examRepository.InsertAndGetIdAsync(exam);

        return MapToExamDto(exam, 0);
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task<ExamDto> UpdateAsync(UpdateExamDto input)
    {
        var exam = await _examRepository.FirstOrDefaultAsync(input.Id);
        if (exam == null)
        {
            throw new UserFriendlyException("Exam not found.");
        }

        exam.Title = input.Title;
        exam.Description = input.Description;
        exam.ExamType = input.ExamType;
        exam.DurationMinutes = input.DurationMinutes;
        exam.TotalQuestions = input.TotalQuestions;
        exam.AudioUrl = input.AudioUrl;
        exam.ThumbnailUrl = input.ThumbnailUrl;
        exam.Status = input.Status;

        await _examRepository.UpdateAsync(exam);

        var questionCount = await _examRepository.GetAll()
            .Where(e => e.Id == exam.Id)
            .Select(e => e.Questions.Count)
            .FirstOrDefaultAsync();

        return MapToExamDto(exam, questionCount);
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task PublishAsync(int id)
    {
        var exam = await _examRepository.GetAll()
            .Include(e => e.Questions)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (exam == null)
        {
            throw new UserFriendlyException("Exam not found.");
        }

        if (!exam.Questions.Any())
        {
            throw new UserFriendlyException("Cannot publish an exam without questions.");
        }

        exam.Status = ExamStatus.Published;
        exam.TotalQuestions = exam.Questions.Count;
        await _examRepository.UpdateAsync(exam);
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task UnpublishAsync(int id)
    {
        var exam = await _examRepository.FirstOrDefaultAsync(id);
        if (exam == null)
        {
            throw new UserFriendlyException("Exam not found.");
        }

        exam.Status = ExamStatus.Draft;
        await _examRepository.UpdateAsync(exam);
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task DeleteAsync(int id)
    {
        await _examRepository.DeleteAsync(id);
    }

    private static ExamDto MapToExamDto(Exam exam, int questionCount)
    {
        return new ExamDto
        {
            Id = exam.Id,
            Title = exam.Title,
            Description = exam.Description,
            ExamType = exam.ExamType,
            DurationMinutes = exam.DurationMinutes,
            TotalQuestions = exam.TotalQuestions,
            Status = exam.Status,
            AudioUrl = exam.AudioUrl,
            ThumbnailUrl = exam.ThumbnailUrl,
            CreationTime = exam.CreationTime,
            QuestionCount = questionCount
        };
    }
}
