using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using TOEIC.Toeic.Dto;

namespace TOEIC.Toeic.Attempts;

public interface IExamAttemptAppService : IApplicationService
{
    Task<StartAttemptOutput> StartAttemptAsync(StartAttemptInput input);
    Task SaveAnswerAsync(SaveAnswerInput input);
    Task<AttemptResultDto> SubmitAttemptAsync(SubmitAttemptInput input);
    Task<AttemptResultDto> GetAttemptResultAsync(long attemptId);
    Task<PagedResultDto<AttemptSummaryDto>> GetMyHistoryAsync(PagedResultRequestDto input);
    Task<UserStatisticsDto> GetMyStatisticsAsync();
}
