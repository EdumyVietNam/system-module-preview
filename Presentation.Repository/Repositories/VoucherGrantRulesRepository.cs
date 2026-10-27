using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

/// <summary>
/// Repository mặc định của bộ điều kiện cấp voucher.
/// </summary>
public class VoucherGrantRulesRepository : Repository<VoucherGrantRules>, IVoucherGrantRulesRepository
{
    /// <summary>
    /// Khởi tạo repository với database context.
    /// </summary>
    /// <param name="context">Database context dùng để truy vấn.</param>
    public VoucherGrantRulesRepository(ApplicationDbContext context) : base(context)
    {
    }
}
