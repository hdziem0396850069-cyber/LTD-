using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using TOEIC.Authorization;
using TOEIC.Controllers;
using TOEIC.Toeic.Dto;
using TOEIC.Toeic.Exams;
using TOEIC.Toeic.Statistics;

namespace TOEIC.Web.Controllers;

[AbpMvcAuthorize(PermissionNames.Pages_Exams_Manage)]
public class StatisticsController : TOEICControllerBase
{
    private readonly IStatisticsAppService _statisticsAppService;
    private readonly IExamAppService _examAppService;

    public StatisticsController(
        IStatisticsAppService statisticsAppService,
        IExamAppService examAppService)
    {
        _statisticsAppService = statisticsAppService;
        _examAppService = examAppService;
    }

    public async Task<IActionResult> Index(int? examId = null)
    {
        var stats = await _statisticsAppService.GetDashboardAsync(new GetAdminStatisticsInput
        {
            ExamId = examId,
            TopWrongCount = 15,
            PassThresholdPercent = 50.0
        });

        var exams = await _examAppService.GetAllAsync(new GetExamsInput { MaxResultCount = 100 });
        ViewBag.Exams = exams.Items;
        ViewBag.SelectedExamId = examId;
        return View(stats);
    }
}
