using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class VoucherTypeRepository : Repository<CAT_VoucherType>, IVoucherTypeRepository
    {
        public VoucherTypeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}