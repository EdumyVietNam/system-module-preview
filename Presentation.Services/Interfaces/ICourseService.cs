using Presentation.Models;

namespace Presentation.Services.Interfaces
{
    public interface ICourseService : IEntityServices<Course>
    {
        Task<List<Course>> GetProposedAsync(int subjectCategoryId, string userId, CancellationToken cancellationToken = default);
    }
}