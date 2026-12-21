using System.Threading.Tasks;
using Abp.Application.Services;

namespace TOEIC.Toeic.Statistics;

public interface IStatisticsAppService : IApplicationService
{
    Task<AdminStatisticsDto> GetDashboardAsync(GetAdminStatisticsInput input);
}
