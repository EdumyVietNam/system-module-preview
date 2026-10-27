using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class VoucherUsageRepository : Repository<VoucherUsage>, IVoucherUsageRepository
{
    public VoucherUsageRepository(ApplicationDbContext context) : base(context)
    {
    }
}
