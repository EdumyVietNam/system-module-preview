using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class VoucherUsageService : EntityServices<VoucherUsage>, IVoucherUsageService
{
    public VoucherUsageService(IVoucherUsageRepository repository) : base(repository)
    {
    }
}
