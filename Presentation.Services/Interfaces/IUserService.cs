using Presentation.Models;

namespace Presentation.Services.Interfaces
{
    public interface IUserService : IEntityServices<ApplicationUser>
    {
        bool HandleReferences(string userId);
        bool RestoreReferences(string userId);
    }
}
