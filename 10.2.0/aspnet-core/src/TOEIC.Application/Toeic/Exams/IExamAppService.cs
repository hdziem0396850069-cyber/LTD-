using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using TOEIC.Toeic.Dto;

namespace TOEIC.Toeic.Exams;

public interface IExamAppService : IApplicationService
{
    Task<PagedResultDto<ExamDto>> GetAllAsync(GetExamsInput input);
    Task<ExamDetailDto> GetByIdAsync(int id);
    Task<ExamDto> CreateAsync(CreateExamDto input);
    Task<ExamDto> UpdateAsync(UpdateExamDto input);
    Task PublishAsync(int id);
    Task UnpublishAsync(int id);
    Task DeleteAsync(int id);
}
