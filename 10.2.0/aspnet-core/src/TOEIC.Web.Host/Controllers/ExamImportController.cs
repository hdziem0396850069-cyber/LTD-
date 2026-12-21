using System;
using System.IO;
using System.Threading.Tasks;
using Abp.Authorization;
using Abp.UI;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TOEIC.Authorization;
using TOEIC.Controllers;
using TOEIC.Toeic.Import;

namespace TOEIC.Web.Host.Controllers
{
    [Route("api/[controller]/[action]")]
    [AbpAuthorize(PermissionNames.Pages_Exams_Manage)]
    public class ExamImportController : TOEICControllerBase
    {
        private readonly IExamImportAppService _examImportAppService;

        public ExamImportController(IExamImportAppService examImportAppService)
        {
            _examImportAppService = examImportAppService;
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ParsedWordExamDto> PreviewWord(IFormFile file)
        {
            ValidateWordFile(file);
            using (var stream = file.OpenReadStream())
            {
                return await _examImportAppService.PreviewWordAsync(stream, file.FileName);
            }
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ImportWordResultDto> ImportWord(
            IFormFile file,
            [FromForm] string title = null,
            [FromForm] string description = null,
            [FromForm] int durationMinutes = 75)
        {
            ValidateWordFile(file);
            using (var stream = file.OpenReadStream())
            {
                return await _examImportAppService.ImportWordAsync(stream, file.FileName, title, description, durationMinutes);
            }
        }

        private static void ValidateWordFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new UserFriendlyException("Vui lòng chọn file Word (.docx).");
            }

            var ext = Path.GetExtension(file.FileName);
            if (!string.Equals(ext, ".docx", StringComparison.OrdinalIgnoreCase))
            {
                throw new UserFriendlyException("Chỉ hỗ trợ file Word định dạng .docx.");
            }
        }
    }
}
