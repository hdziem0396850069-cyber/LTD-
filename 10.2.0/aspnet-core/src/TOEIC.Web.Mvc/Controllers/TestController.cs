using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Authorization;
using Microsoft.AspNetCore.Mvc;
using TOEIC.AppEntities;
using TOEIC.Authorization;
using TOEIC.Controllers;
using TOEIC.Toeic.Attempts;
using TOEIC.Toeic.Dto;
using TOEIC.Toeic.Exams;

namespace TOEIC.Web.Controllers;

[AbpMvcAuthorize]
public class TestController : TOEICControllerBase
{
    private readonly IExamAppService _examAppService;
    private readonly IExamAttemptAppService _attemptAppService;

    public TestController(
        IExamAppService examAppService,
        IExamAttemptAppService attemptAppService)
    {
        _examAppService = examAppService;
        _attemptAppService = attemptAppService;
    }

    private Task<bool> IsLecturerAsync()
    {
        return PermissionChecker.IsGrantedAsync(PermissionNames.Pages_Exams_Manage);
    }

    public async Task<IActionResult> Index(string keyword = null)
    {
        if (await IsLecturerAsync())
        {
            return RedirectToAction("Index", "Exams");
        }

        var exams = await _examAppService.GetAllAsync(new GetExamsInput
        {
            Keyword = keyword,
            Status = ExamStatus.Published,
            MaxResultCount = 100
        });
        var history = await _attemptAppService.GetMyHistoryAsync(new PagedResultRequestDto { MaxResultCount = 10 });
        ViewBag.Keyword = keyword;
        ViewBag.History = history.Items;
        return View(exams.Items);
    }

    public async Task<IActionResult> Take(int examId)
    {
        if (await IsLecturerAsync())
        {
            return RedirectToAction("Index", "Exams");
        }

        var attempt = await _attemptAppService.StartAttemptAsync(new StartAttemptInput { ExamId = examId });
        return View(attempt);
    }

    [HttpPost]
    public async Task<IActionResult> SaveAnswer([FromBody] SaveAnswerInput input)
    {
        if (await IsLecturerAsync())
        {
            return Forbid();
        }

        await _attemptAppService.SaveAnswerAsync(input);
        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> Submit([FromBody] SubmitAttemptInput input)
    {
        if (await IsLecturerAsync())
        {
            return Forbid();
        }

        var result = await _attemptAppService.SubmitAttemptAsync(input);
        return Json(result);
    }

    public async Task<IActionResult> Result(long attemptId)
    {
        if (await IsLecturerAsync())
        {
            return RedirectToAction("Index", "Exams");
        }

        var result = await _attemptAppService.GetAttemptResultAsync(attemptId);
        return View(result);
    }
}
