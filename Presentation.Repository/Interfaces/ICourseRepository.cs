using Presentation.Models;

namespace Presentation.Repository.Interfaces
{
    public interface ICourseRepository : IRepository<Course>
    {
        Task<List<Course>> GetProposedAsync(int subjectCategoryId, string userId, CancellationToken cancellationToken = default);

        Task<Course?> GetActiveWithCreatorAsync(int courseId, CancellationToken cancellationToken);
    }
}
