using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class VoucherGrantCampaignResultService : EntityServices<VoucherGrantCampaignResult>, IVoucherGrantCampaignResultService
{
    public VoucherGrantCampaignResultService(IVoucherGrantCampaignResultRepository repository) : base(repository)
    {
    }
}
