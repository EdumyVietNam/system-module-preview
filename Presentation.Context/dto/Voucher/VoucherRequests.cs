using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;

namespace Presentation.Context.DTOs.Voucher;

/// <summary>
/// Dữ liệu cấu hình dùng để tạo một voucher.
/// </summary>
public class VoucherCreateRequest
{
    /// <summary>
    /// Mã voucher được chuẩn hóa thành chữ in hoa trước khi lưu.
    /// </summary>
    public string? Code { get; set; }
    /// <summary>
    /// Tên hiển thị của voucher.
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// Mô tả hoặc ghi chú nghiệp vụ của voucher.
    /// </summary>
    public string? Description { get; set; }
    /// <summary>
    /// Cho biết voucher có phải bản ghi mặc định hay không.
    /// </summary>
    public bool? IsDefault { get; set; }
    /// <summary>
    /// Thứ tự hiển thị của voucher.
    /// </summary>
    public int? SortOrder { get; set; }
    /// <summary>
    /// Id loại voucher.
    /// </summary>
    public int VoucherTypeId { get; set; }
    /// <summary>
    /// Loại giảm giá: 0 là phần trăm, 1 là số tiền cố định.
    /// </summary>
    public int DiscountType { get; set; }
    /// <summary>
    /// Giá trị giảm giá theo DiscountType.
    /// </summary>
    public decimal DiscountValue { get; set; }
    /// <summary>
    /// Điều kiện legacy dùng để hiển thị hoặc đối soát.
    /// </summary>
    public string? Condition { get; set; }
    /// <summary>
    /// Số lượt thanh toán thành công tối đa; 0 là không giới hạn.
    /// </summary>
    public int MaxUsage { get; set; }
    /// <summary>
    /// Thời điểm bắt đầu áp dụng voucher theo UTC.
    /// </summary>
    public DateTime? StartDate { get; set; }
    /// <summary>
    /// Thời điểm kết thúc áp dụng voucher theo UTC.
    /// </summary>
    public DateTime? EndDate { get; set; }
    /// <summary>
    /// Giá trị đơn hàng tối thiểu trước khi giảm.
    /// </summary>
    public decimal MinOrderAmount { get; set; }
    /// <summary>
    /// Mức giảm tối đa đối với voucher phần trăm.
    /// </summary>
    public decimal? MaxDiscountAmount { get; set; }
}

/// <summary>
/// Dữ liệu cấu hình dùng để cập nhật một voucher.
/// </summary>
public class VoucherUpdateRequest : VoucherCreateRequest
{
}

/// <summary>
/// Bộ lọc và thông tin phân trang danh sách voucher.
/// </summary>
public class VoucherPagingRequest : PagingRequest
{
    /// <summary>
    /// Lọc theo trạng thái voucher, bỏ qua khi không truyền.
    /// </summary>
    public GeneralStatus? Status { get; set; }
    /// <summary>
    /// Lọc theo loại voucher, bỏ qua khi không truyền.
    /// </summary>
    public int? VoucherTypeId { get; set; }
}

/// <summary>
/// Dữ liệu lý do thu hồi quyền voucher.
/// </summary>
public class VoucherRevokeRequest
{
    /// <summary>
    /// Lý do admin hoặc maintainer thực hiện thu hồi.
    /// </summary>
    public string? Reason { get; set; }
}
