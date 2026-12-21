using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Timing;
using Abp.UI;
using Microsoft.EntityFrameworkCore;
using TOEIC.AppEntities;
using TOEIC.Authorization;

namespace TOEIC.Toeic.Sessions;

[AbpAuthorize]
public class ExamSessionAppService : TOEICAppServiceBase, IExamSessionAppService
{
    private readonly IRepository<ExamSession, int> _sessionRepository;
    private readonly IRepository<Exam, int> _examRepository;

    public ExamSessionAppService(
        IRepository<ExamSession, int> sessionRepository,
        IRepository<Exam, int> examRepository)
    {
        _sessionRepository = sessionRepository;
        _examRepository = examRepository;
    }

    public async Task<List<ExamSessionDto>> GetAllAsync()
    {
        return await _sessionRepository.GetAll()
            .Include(s => s.Exam)
            .OrderByDescending(s => s.CreationTime)
            .Select(s => new ExamSessionDto
            {
                Id = s.Id,
                ExamId = s.ExamId,
                ExamTitle = s.Exam.Title,
                ExamDurationMinutes = s.Exam.DurationMinutes,
                ExamTotalQuestions = s.Exam.TotalQuestions,
                SessionName = s.SessionName,
                SessionCode = s.SessionCode,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                IsActive = s.IsActive
            })
            .ToListAsync();
    }

    public async Task<List<ExamSessionDto>> GetActiveSessionsAsync()
    {
        var now = Clock.Now;
        return await _sessionRepository.GetAll()
            .Include(s => s.Exam)
            .Where(s => s.IsActive && s.Exam.Status == ExamStatus.Published && s.EndTime >= now)
            .OrderBy(s => s.StartTime)
            .Select(s => new ExamSessionDto
            {
                Id = s.Id,
                ExamId = s.ExamId,
                ExamTitle = s.Exam.Title,
                ExamDurationMinutes = s.Exam.DurationMinutes,
                ExamTotalQuestions = s.Exam.TotalQuestions,
                SessionName = s.SessionName,
                SessionCode = s.SessionCode,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                IsActive = s.IsActive
            })
            .ToListAsync();
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task<ExamSessionDto> CreateAsync(CreateExamSessionDto input)
    {
        var exam = await _examRepository.FirstOrDefaultAsync(input.ExamId);
        if (exam == null)
        {
            throw new UserFriendlyException("Không tìm thấy đề thi.");
        }

        if (input.EndTime <= input.StartTime)
        {
            throw new UserFriendlyException("Thời gian kết thúc phải lớn hơn thời gian bắt đầu.");
        }

        var session = new ExamSession
        {
            ExamId = input.ExamId,
            SessionName = input.SessionName.Trim(),
            SessionCode = string.IsNullOrWhiteSpace(input.SessionCode)
                ? $"CA-{DateTime.Now:yyyyMMddHHmm}"
                : input.SessionCode.Trim().ToUpperInvariant(),
            StartTime = input.StartTime,
            EndTime = input.EndTime,
            IsActive = input.IsActive
        };

        await _sessionRepository.InsertAndGetIdAsync(session);

        if (input.IsActive && exam.Status != ExamStatus.Published)
        {
            exam.Status = ExamStatus.Published;
            await _examRepository.UpdateAsync(exam);
        }

        return new ExamSessionDto
        {
            Id = session.Id,
            ExamId = session.ExamId,
            ExamTitle = exam.Title,
            ExamDurationMinutes = exam.DurationMinutes,
            ExamTotalQuestions = exam.TotalQuestions,
            SessionName = session.SessionName,
            SessionCode = session.SessionCode,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            IsActive = session.IsActive
        };
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task<ExamSessionDto> UpdateAsync(UpdateExamSessionDto input)
    {
        var session = await _sessionRepository.GetAll()
            .Include(s => s.Exam)
            .FirstOrDefaultAsync(s => s.Id == input.Id);

        if (session == null)
        {
            throw new UserFriendlyException("Không tìm thấy ca thi.");
        }

        if (input.EndTime <= input.StartTime)
        {
            throw new UserFriendlyException("Thời gian kết thúc phải lớn hơn thời gian bắt đầu.");
        }

        session.ExamId = input.ExamId;
        session.SessionName = input.SessionName.Trim();
        session.SessionCode = input.SessionCode?.Trim().ToUpperInvariant();
        session.StartTime = input.StartTime;
        session.EndTime = input.EndTime;
        session.IsActive = input.IsActive;

        await _sessionRepository.UpdateAsync(session);

        var exam = await _examRepository.FirstOrDefaultAsync(input.ExamId);
        return new ExamSessionDto
        {
            Id = session.Id,
            ExamId = session.ExamId,
            ExamTitle = exam?.Title,
            ExamDurationMinutes = exam?.DurationMinutes ?? 75,
            ExamTotalQuestions = exam?.TotalQuestions ?? 0,
            SessionName = session.SessionName,
            SessionCode = session.SessionCode,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            IsActive = session.IsActive
        };
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task ActivateAsync(int id)
    {
        var session = await _sessionRepository.GetAll()
            .Include(s => s.Exam)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (session == null)
        {
            throw new UserFriendlyException("Không tìm thấy ca thi.");
        }

        session.IsActive = true;
        if (session.Exam != null && session.Exam.Status != ExamStatus.Published)
        {
            session.Exam.Status = ExamStatus.Published;
            await _examRepository.UpdateAsync(session.Exam);
        }

        await _sessionRepository.UpdateAsync(session);
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task DeactivateAsync(int id)
    {
        var session = await _sessionRepository.FirstOrDefaultAsync(id);
        if (session == null)
        {
            throw new UserFriendlyException("Không tìm thấy ca thi.");
        }

        session.IsActive = false;
        await _sessionRepository.UpdateAsync(session);
    }

    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public async Task DeleteAsync(int id)
    {
        await _sessionRepository.DeleteAsync(id);
    }
}
