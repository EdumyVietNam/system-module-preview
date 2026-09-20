using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class UserActionTokenService : EntityServices<UserActionToken>, IUserActionTokenService
    {
        public UserActionTokenService(IUserActionTokenRepository repository) : base(repository)
        {
        }
    }
}
