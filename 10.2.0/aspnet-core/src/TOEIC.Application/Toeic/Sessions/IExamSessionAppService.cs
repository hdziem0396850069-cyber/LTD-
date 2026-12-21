using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;

namespace TOEIC.Toeic.Sessions;

public interface IExamSessionAppService : IApplicationService
{
    Task<List<ExamSessionDto>> GetAllAsync();
    Task<List<ExamSessionDto>> GetActiveSessionsAsync();
    Task<ExamSessionDto> CreateAsync(CreateExamSessionDto input);
    Task<ExamSessionDto> UpdateAsync(UpdateExamSessionDto input);
    Task ActivateAsync(int id);
    Task DeactivateAsync(int id);
    Task DeleteAsync(int id);
}
