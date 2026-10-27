using Presentation.Context.ViewModels;

namespace Presentation.Services.Interfaces;

/// <summary>
/// Service điều phối việc cấp voucher hàng loạt theo campaign.
/// </summary>
public interface IVoucherGrantEngineService
{
    /// <summary>
    /// Đánh giá user và cấp voucher trong một phiên đồng bộ.
    /// </summary>
    /// <param name="campaignId">Id campaign cần thực thi.</param>
    /// <param name="actorUserId">Id admin thực hiện.</param>
    /// <param name="cancellationToken">Token hủy request.</param>
    /// <returns>Thống kê kết quả thực thi.</returns>
    Task<VoucherGrantExecutionResultVM> ExecuteAsync(
        int campaignId,
        string actorUserId,
        CancellationToken cancellationToken = default);
}
