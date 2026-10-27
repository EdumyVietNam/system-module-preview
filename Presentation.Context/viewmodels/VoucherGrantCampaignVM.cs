using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels;

/// <summary>
/// Thông tin đầy đủ của campaign cấp voucher.
/// </summary>
public class VoucherGrantCampaignVM
{
    /// <summary>
    /// Id campaign.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Mã campaign.
    /// </summary>
    public string? Code { get; set; }
    /// <summary>
    /// Tên campaign.
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// Mô tả campaign.
    /// </summary>
    public string? Description { get; set; }
    /// <summary>
    /// Đánh dấu campaign mặc định.
    /// </summary>
    public bool? IsDefault { get; set; }
    /// <summary>
    /// Thứ tự hiển thị.
    /// </summary>
    public int? SortOrder { get; set; }
    /// <summary>
    /// Thời điểm tạo.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>
    /// Người tạo.
    /// </summary>
    public string? CreatedBy { get; set; }
    /// <summary>
    /// Thời điểm cập nhật.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    /// <summary>
    /// Trạng thái lưu trữ.
    /// </summary>
    public GeneralStatus Status { get; set; }
    /// <summary>
    /// Id voucher.
    /// </summary>
    public int VoucherId { get; set; }
    /// <summary>
    /// Voucher nullable nếu dữ liệu liên kết không còn.
    /// </summary>
    public VoucherVM? Voucher { get; set; }
    /// <summary>
    /// Trạng thái nghiệp vụ campaign.
    /// </summary>
    public BusinessStatus BusinessStatus { get; set; }
    /// <summary>
    /// Người cập nhật gần nhất.
    /// </summary>
    public string? UpdatedBy { get; set; }
    /// <summary>
    /// Rules nullable.
    /// </summary>
    public VoucherGrantRulesVM? Rules { get; set; }
    /// <summary>
    /// Summary kết quả campaign.
    /// </summary>
    public VoucherGrantCampaignResultSummaryVM Summary { get; set; } = new();
    /// <summary>
    /// Danh sách kết quả; null ở response pagination.
    /// </summary>
    public List<VoucherGrantCampaignResultVM>? Results { get; set; }
}

/// <summary>
/// Thống kê kết quả cấp voucher của campaign.
/// </summary>
public class VoucherGrantCampaignResultSummaryVM
{
    /// <summary>
    /// Tổng số kết quả.
    /// </summary>
    public int Total { get; set; }
    /// <summary>
    /// Số kết quả Pending.
    /// </summary>
    public int Pending { get; set; }
    /// <summary>
    /// Số kết quả Granted.
    /// </summary>
    public int Granted { get; set; }
    /// <summary>
    /// Số kết quả AlreadyGranted.
    /// </summary>
    public int AlreadyGranted { get; set; }
    /// <summary>
    /// Số kết quả Skipped.
    /// </summary>
    public int Skipped { get; set; }
    /// <summary>
    /// Số kết quả Failed.
    /// </summary>
    public int Failed { get; set; }
}

/// <summary>
/// Kết quả cấp voucher cho một user.
/// </summary>
public class VoucherGrantCampaignResultVM
{
    /// <summary>
    /// Id campaign.
    /// </summary>
    public int CampaignId { get; set; }
    /// <summary>
    /// Id user.
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// User nullable.
    /// </summary>
    public VoucherGrantUserVM? User { get; set; }
    /// <summary>
    /// Trạng thái kết quả.
    /// </summary>
    public VoucherGrantCampaignResultStatus Status { get; set; }
    /// <summary>
    /// Mã lý do.
    /// </summary>
    public string? ReasonCode { get; set; }
    /// <summary>
    /// Thời điểm xử lý.
    /// </summary>
    public DateTime? ProcessedAt { get; set; }
    /// <summary>
    /// Thời điểm cấp thành công.
    /// </summary>
    public DateTime? GrantedAt { get; set; }
    /// <summary>
    /// Quyền voucher nullable.
    /// </summary>
    public VoucherGrantUserVoucherVM? UserVoucher { get; set; }
}

/// <summary>
/// Thông tin user an toàn dùng trong kết quả campaign.
/// </summary>
public class VoucherGrantUserVM
{
    /// <summary>
    /// Id user.
    /// </summary>
    public string Id { get; set; } = string.Empty;
    /// <summary>
    /// Tên đăng nhập nullable.
    /// </summary>
    public string? UserName { get; set; }
    /// <summary>
    /// Email nullable.
    /// </summary>
    public string? Email { get; set; }
    /// <summary>
    /// Họ tên.
    /// </summary>
    public string? FullName { get; set; }
    /// <summary>
    /// Avatar nullable.
    /// </summary>
    public string? AvatarUrl { get; set; }
    /// <summary>
    /// Trạng thái user.
    /// </summary>
    public GeneralStatus Status { get; set; }
    /// <summary>
    /// Thời điểm tạo user.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>
    /// Thời điểm cập nhật.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    /// <summary>
    /// Lần đăng nhập cuối.
    /// </summary>
    public DateTime? LastLoginAt { get; set; }
}

/// <summary>
/// Thông tin quyền voucher được tạo cho user.
/// </summary>
public class VoucherGrantUserVoucherVM
{
    /// <summary>
    /// Id user.
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// Id voucher.
    /// </summary>
    public int VoucherId { get; set; }
    /// <summary>
    /// Id campaign nullable.
    /// </summary>
    public int? GrantCampaignId { get; set; }
    /// <summary>
    /// Thời điểm hết hạn riêng.
    /// </summary>
    public DateTime? ExpireAt { get; set; }
    /// <summary>
    /// Đã sử dụng hay chưa.
    /// </summary>
    public bool IsUsed { get; set; }
    /// <summary>
    /// Thời điểm sử dụng.
    /// </summary>
    public DateTime? UsedAt { get; set; }
    /// <summary>
    /// Id đơn thanh toán nullable.
    /// </summary>
    public int? PaymentOrderId { get; set; }
    /// <summary>
    /// Thời điểm tạo quyền.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>
    /// Người hoặc nguồn tạo.
    /// </summary>
    public string? GrantedBy { get; set; }
    /// <summary>
    /// Nguồn cấp quyền.
    /// </summary>
    public VoucherGrantSource GrantSource { get; set; }
    /// <summary>
    /// Thời điểm thu hồi.
    /// </summary>
    public DateTime? RevokedAt { get; set; }
    /// <summary>
    /// Người thu hồi.
    /// </summary>
    public string? RevokedBy { get; set; }
    /// <summary>
    /// Lý do thu hồi.
    /// </summary>
    public string? RevokeReason { get; set; }
}
