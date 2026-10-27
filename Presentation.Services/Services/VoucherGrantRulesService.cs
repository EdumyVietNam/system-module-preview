using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

/// <summary>
/// Service mặc định của bộ điều kiện cấp voucher.
/// </summary>
public class VoucherGrantRulesService : EntityServices<VoucherGrantRules>, IVoucherGrantRulesService
{
    /// <summary>
    /// Khởi tạo service với repository tương ứng.
    /// </summary>
    /// <param name="repository">Repository bộ điều kiện.</param>
    public VoucherGrantRulesService(IVoucherGrantRulesRepository repository) : base(repository)
    {
    }
}
