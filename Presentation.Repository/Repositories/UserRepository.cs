using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interface;

namespace Presentation.Repository.Repositories
{
    public class UserRepository : Repository<ApplicationUser>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}