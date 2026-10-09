using Presentation.Models;

namespace Presentation.Repository.Interfaces
{
    public interface IExamCategoryRepository : IRepository<CAT_ExamCategory>
    {
        Task<bool> HasLiveReferencesAsync(int id);
    }
}