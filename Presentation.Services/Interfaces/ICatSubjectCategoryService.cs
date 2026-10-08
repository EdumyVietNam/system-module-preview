using Presentation.Models;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.SubjectCategory;
using Presentation.Context.ViewModels;

namespace Presentation.Services.Interfaces
{
    public interface ICatSubjectCategoryService : IEntityServices<CAT_SubjectCategory>
    {
        List<CatSubjectCategoryVM> GetTree(bool activeOnly = false);
        List<CatSubjectCategoryVM> GetParents();
        List<CatSubjectCategoryVM> GetChildren(int parentId);
        CatSubjectCategoryVM GetDetail(int id);
        PagingResponse<CatSubjectCategoryVM> GetPage(PagingRequest request);
        Task<CatSubjectCategoryVM> CreateCategoryAsync(CatSubjectCategoryVM request);
        Task<CatSubjectCategoryVM> UpdateCategoryAsync(int id, SubjectCategoryCreate request);
        Task DeleteCategoryAsync(int id);
    }
}
