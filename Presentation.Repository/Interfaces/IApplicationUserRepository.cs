using Presentation.Models;

namespace Presentation.Repository.Interfaces;

public interface IApplicationUserRepository : IRepository<ApplicationUser>
{
    Task<ApplicationUser?> GetActiveAsync(string userId, CancellationToken cancellationToken);
}
