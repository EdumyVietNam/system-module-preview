using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class VoucherService : EntityServices<Voucher>, IVoucherService
    {
        public VoucherService(IVoucherRepository repository) : base(repository)
        {
        }
    }
}