using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class VoucherGrantCampaignRepository : Repository<VoucherGrantCampaign>, IVoucherGrantCampaignRepository
{
    public VoucherGrantCampaignRepository(ApplicationDbContext context) : base(context)
    {
    }
}
