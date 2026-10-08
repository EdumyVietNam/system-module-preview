using Presentation.Models;

namespace Presentation.Repository.Interfaces
{
    public interface ISubjectCategoryRepository : IRepository<CAT_SubjectCategory>
    {
        Task<bool> HasLiveReferencesAsync(int id);
    }
}