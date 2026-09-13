using Presentation.Models;

namespace Presentation.Repository.Interfaces
{
    public interface ICourseRepository : IRepository<Course>
    {
        Task<Course?> GetActiveWithCreatorAsync(int courseId, CancellationToken cancellationToken);
    }
}
