using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;

namespace Presentation.Context.DTOs.Voucher;

/// <summary>
/// Bộ lọc phân trang kết quả cấp voucher trong một campaign.
/// </summary>
public sealed class VoucherGrantCampaignResultPagingRequest : PagingRequest
{
    /// <summary>
    /// Id campaign bắt buộc.
    /// </summary>
    public int CampaignId { get; set; }

    /// <summary>
    /// Lọc chính xác theo user.
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// Lọc theo trạng thái xử lý.
    /// </summary>
    public VoucherGrantCampaignResultStatus? Status { get; set; }
}
