using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class VoucherGrantCampaignResultRepository : Repository<VoucherGrantCampaignResult>, IVoucherGrantCampaignResultRepository
{
    public VoucherGrantCampaignResultRepository(ApplicationDbContext context) : base(context)
    {
    }
}
