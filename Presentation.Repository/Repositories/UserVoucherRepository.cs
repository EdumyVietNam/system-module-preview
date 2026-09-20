using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class UserVoucherRepository : Repository<UserVoucher>, IUserVoucherRepository
    {
        public UserVoucherRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
