using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class UserActionTokenRepository : Repository<UserActionToken>, IUserActionTokenRepository
    {
        public UserActionTokenRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
