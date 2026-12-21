using System.IO;
using System.Threading.Tasks;
using Abp.Application.Services;

namespace TOEIC.Toeic.Import;

public interface IExamImportAppService : IApplicationService
{
    Task<ParsedWordExamDto> PreviewWordAsync(Stream fileStream, string fileName);
    Task<ImportWordResultDto> ImportWordAsync(Stream fileStream, string fileName, string title, string description, int durationMinutes = 75);
}
