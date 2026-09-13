using Presentation.Models;

namespace Presentation.Repository.Interfaces;

public interface IEnrollmentRepository : IRepository<Enrollment>
{
    Task<bool> HasActiveAsync(string userId, int courseId, CancellationToken cancellationToken);
}
