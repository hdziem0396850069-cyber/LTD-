using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TOEIC.Authorization;
using TOEIC.Controllers;
using TOEIC.Toeic.Dto;
using TOEIC.Toeic.Exams;
using TOEIC.Toeic.Import;
using TOEIC.Toeic.Questions;

namespace TOEIC.Web.Controllers;

[AbpMvcAuthorize(PermissionNames.Pages_Exams_Manage)]
public class ExamsController : TOEICControllerBase
{
    private readonly IExamAppService _examAppService;
    private readonly IExamImportAppService _examImportAppService;
    private readonly IQuestionAppService _questionAppService;

    public ExamsController(
        IExamAppService examAppService,
        IExamImportAppService examImportAppService,
        IQuestionAppService questionAppService)
    {
        _examAppService = examAppService;
        _examImportAppService = examImportAppService;
        _questionAppService = questionAppService;
    }

    public async Task<IActionResult> Index(string keyword = null)
    {
        var result = await _examAppService.GetAllAsync(new GetExamsInput
        {
            Keyword = keyword,
            MaxResultCount = 100
        });
        ViewBag.Keyword = keyword;
        return View(result.Items);
    }

    public IActionResult Import()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> PreviewWord(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "Vui lòng chọn file Word (.docx)." });
        }

        using var stream = file.OpenReadStream();
        var preview = await _examImportAppService.PreviewWordAsync(stream, file.FileName);
        return Json(preview);
    }

    [HttpPost]
    public async Task<IActionResult> ImportWord(IFormFile file, string title, string description, int durationMinutes = 75)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "Vui lòng chọn file Word (.docx)." });
        }

        using var stream = file.OpenReadStream();
        var result = await _examImportAppService.ImportWordAsync(stream, file.FileName, title, description, durationMinutes);
        return Json(result);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var exam = await _examAppService.GetByIdAsync(id);
        return View(exam);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateExam([FromBody] UpdateExamDto input)
    {
        var updated = await _examAppService.UpdateAsync(input);
        return Json(updated);
    }

    [HttpPost]
    public async Task<IActionResult> Publish(int id)
    {
        await _examAppService.PublishAsync(id);
        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> Unpublish(int id)
    {
        await _examAppService.UnpublishAsync(id);
        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _examAppService.DeleteAsync(id);
        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> SaveQuestion([FromBody] UpdateQuestionDto input)
    {
        if (input.Id > 0)
        {
            var updated = await _questionAppService.UpdateAsync(input);
            return Json(updated);
        }
        else
        {
            var created = await _questionAppService.CreateAsync(input);
            return Json(created);
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteQuestion(int id)
    {
        await _questionAppService.DeleteAsync(id);
        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> SavePassage([FromBody] UpdatePassageDto input)
    {
        if (input.Id > 0)
        {
            var updated = await _questionAppService.UpdatePassageAsync(input);
            return Json(updated);
        }
        else
        {
            var created = await _questionAppService.CreatePassageAsync(input);
            return Json(created);
        }
    }
}
