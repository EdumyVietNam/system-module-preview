using Presentation.Models;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.ExamCategory;
using Presentation.Context.ViewModels;

namespace Presentation.Services.Interfaces
{
    public interface ICatExamCategoryService : IEntityServices<CAT_ExamCategory>
    {
        List<CatExamCategoryVM> GetTree(bool activeOnly = false);
        List<CatExamCategoryVM> GetParents();
        List<CatExamCategoryVM> GetChildren(int parentId);
        CatExamCategoryVM GetDetail(int id);
        PagingResponse<CatExamCategoryVM> GetPage(PagingRequest request);
        Task<CatExamCategoryVM> CreateCategoryAsync(CatExamCategoryVM request);
        Task<CatExamCategoryVM> UpdateCategoryAsync(int id, ExamCategoryCreate request);
        Task DeleteCategoryAsync(int id);
    }
}
