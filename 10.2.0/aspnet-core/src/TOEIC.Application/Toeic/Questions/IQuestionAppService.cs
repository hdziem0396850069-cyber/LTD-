using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using TOEIC.Toeic.Dto;

namespace TOEIC.Toeic.Questions;

public interface IQuestionAppService : IApplicationService
{
    Task<List<QuestionDto>> GetByExamAsync(GetQuestionsByExamInput input);
    Task<QuestionDto> CreateAsync(CreateQuestionDto input);
    Task<int> BulkCreateAsync(BulkCreateQuestionsDto input);
    Task<QuestionDto> UpdateAsync(UpdateQuestionDto input);
    Task DeleteAsync(int id);
    Task<PassageDto> CreatePassageAsync(CreatePassageDto input);
    Task<PassageDto> UpdatePassageAsync(UpdatePassageDto input);
    Task DeletePassageAsync(int id);
}
