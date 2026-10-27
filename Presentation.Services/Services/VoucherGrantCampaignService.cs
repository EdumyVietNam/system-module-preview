using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class VoucherGrantCampaignService : EntityServices<VoucherGrantCampaign>, IVoucherGrantCampaignService
{
    public VoucherGrantCampaignService(IVoucherGrantCampaignRepository repository) : base(repository)
    {
    }
}
