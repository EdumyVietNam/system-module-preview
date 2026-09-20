using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class UserVoucherService : EntityServices<UserVoucher>, IUserVoucherService
    {
        public UserVoucherService(IUserVoucherRepository repository) : base(repository)
        {
        }
    }
}
