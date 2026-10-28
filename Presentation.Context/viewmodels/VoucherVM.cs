using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels;

/// <summary>
/// Thông tin đầy đủ của voucher được trả về qua API quản trị.
/// </summary>
public class VoucherVM
{
    /// <summary>
    /// Id tự tăng của voucher.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Mã voucher.
    /// </summary>
    public string? Code { get; set; }
    /// <summary>
    /// Tên hiển thị của voucher.
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// Mô tả voucher.
    /// </summary>
    public string? Description { get; set; }
    /// <summary>
    /// Cho biết voucher có phải bản ghi mặc định hay không.
    /// </summary>
    public bool? IsDefault { get; set; }
    /// <summary>
    /// Thứ tự hiển thị.
    /// </summary>
    public int? SortOrder { get; set; }
    /// <summary>
    /// Thời điểm tạo voucher.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>
    /// Người tạo voucher.
    /// </summary>
    public string? CreatedBy { get; set; }
    /// <summary>
    /// Thời điểm cập nhật gần nhất.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
    /// <summary>
    /// Trạng thái lưu trữ của voucher.
    /// </summary>
    public GeneralStatus Status { get; set; }
    /// <summary>
    /// Id loại voucher.
    /// </summary>
    public int VoucherTypeId { get; set; }
    /// <summary>
    /// Loại giảm giá: 0 là phần trăm, 1 là số tiền cố định.
    /// </summary>
    public int DiscountType { get; set; }
    /// <summary>
    /// Giá trị giảm giá.
    /// </summary>
    public decimal DiscountValue { get; set; }
    /// <summary>
    /// Điều kiện legacy của voucher.
    /// </summary>
    public string? Condition { get; set; }
    /// <summary>
    /// Số lượt sử dụng thành công tối đa.
    /// </summary>
    public int MaxUsage { get; set; }
    /// <summary>
    /// Số lượt đã chuyển sang trạng thái Consumed.
    /// </summary>
    public int CurrentUsage { get; set; }
    /// <summary>
    /// Thời điểm bắt đầu áp dụng.
    /// </summary>
    public DateTime? StartDate { get; set; }
    /// <summary>
    /// Thời điểm kết thúc áp dụng.
    /// </summary>
    public DateTime? EndDate { get; set; }
    /// <summary>
    /// Giá trị đơn hàng tối thiểu.
    /// </summary>
    public decimal MinOrderAmount { get; set; }
    /// <summary>
    /// Mức giảm tối đa đối với voucher phần trăm.
    /// </summary>
    public decimal? MaxDiscountAmount { get; set; }
    /// <summary>
    /// Số lượt đang được giữ bởi các đơn chưa thanh toán.
    /// </summary>
    public int ReservedUsage { get; set; }
}

/// <summary>
/// Voucher cùng thông tin quyền sử dụng của user hiện tại.
/// </summary>
public class VoucherAvailableVM
{
    /// <summary>
    /// Thông tin đầy đủ của voucher.
    /// </summary>
    public VoucherVM Voucher { get; set; } = new();
    /// <summary>
    /// Id user đang sở hữu quyền voucher.
    /// </summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>
    /// Id voucher được cấp.
    /// </summary>
    public int VoucherId { get; set; }
    /// <summary>
    /// Thời điểm hết hạn riêng của quyền voucher.
    /// </summary>
    public DateTime? ExpireAt { get; set; }
    /// <summary>
    /// Cho biết quyền đã được sử dụng hay chưa.
    /// </summary>
    public bool IsUsed { get; set; }
    /// <summary>
    /// Thời điểm quyền được sử dụng.
    /// </summary>
    public DateTime? UsedAt { get; set; }
    /// <summary>
    /// Id đơn thanh toán đã sử dụng quyền, nếu có.
    /// </summary>
    public int? PaymentOrderId { get; set; }
    /// <summary>
    /// Thời điểm quyền voucher được tạo.
    /// </summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>
    /// Người hoặc nguồn trực tiếp tạo quyền voucher.
    /// </summary>
    public string? GrantedBy { get; set; }
    /// <summary>
    /// Nguồn phát sinh quyền voucher.
    /// </summary>
    public VoucherGrantSource GrantSource { get; set; }
    /// <summary>
    /// Id campaign đã tạo quyền voucher, nếu có.
    /// </summary>
    public int? GrantCampaignId { get; set; }
    /// <summary>
    /// Thời điểm quyền bị thu hồi.
    /// </summary>
    public DateTime? RevokedAt { get; set; }
    /// <summary>
    /// Người thực hiện thu hồi.
    /// </summary>
    public string? RevokedBy { get; set; }
    /// <summary>
    /// Lý do thu hồi.
    /// </summary>
    public string? RevokeReason { get; set; }
}

/// <summary>
/// Kết quả thống kê của thao tác thu hồi hàng loạt quyền voucher.
/// </summary>
public class VoucherRevokeResultVM
{
    /// <summary>
    /// Tổng số quyền được kiểm tra.
    /// </summary>
    public int Total { get; set; }
    /// <summary>
    /// Số quyền đã được thu hồi.
    /// </summary>
    public int Revoked { get; set; }
    /// <summary>
    /// Giữ lại để tương thích response cũ; quyền đã dùng hiện vẫn được thu hồi.
    /// </summary>
    public int SkippedUsed { get; set; }
    /// <summary>
    /// Số quyền đang được reservation nên được giữ nguyên.
    /// </summary>
    public int SkippedReserved { get; set; }
    /// <summary>
    /// Số quyền đã bị thu hồi từ trước.
    /// </summary>
    public int AlreadyRevoked { get; set; }
}
