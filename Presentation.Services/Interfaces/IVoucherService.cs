using Presentation.Models;
using Presentation.Context.ViewModels;

namespace Presentation.Services.Interfaces
{
    /// <summary>
    /// Service quản lý voucher và quyền sử dụng voucher.
    /// </summary>
    public interface IVoucherService : IEntityServices<Voucher>
    {
        /// <summary>
        /// Thu hồi hàng loạt các quyền chưa dùng của một voucher.
        /// Quyền đã dùng, đã thu hồi hoặc đang được reservation sẽ được giữ nguyên.
        /// </summary>
        /// <param name="voucherId">Id voucher cần thu hồi quyền.</param>
        /// <param name="actorUserId">Id người quản trị thực hiện thao tác.</param>
        /// <param name="reason">Lý do thu hồi, nếu có.</param>
        /// <returns>Thống kê kết quả thu hồi theo từng trạng thái.</returns>
        VoucherRevokeResultVM RevokeAllUserVouchers(int voucherId, string actorUserId, string? reason);
    }
}
