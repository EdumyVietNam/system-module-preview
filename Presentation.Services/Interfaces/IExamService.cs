using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;

namespace Presentation.Services.Interfaces
{
    public interface IExamService : IEntityServices<Exam>
    {
        PagingResponse<ExamVM> GetPaginationCustom(PagingRequest request);
        ExamVM GetByIdCustom(int id);
    }
}