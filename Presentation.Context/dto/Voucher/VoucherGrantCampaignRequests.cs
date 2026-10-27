using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;
using Presentation.Models;

namespace Presentation.Context.DTOs.Voucher;

/// <summary>
/// Payload bộ điều kiện lồng trong campaign.
/// </summary>
public class VoucherGrantCampaignRulesRequest
{
    /// <summary>
    /// Mã nội bộ của bộ điều kiện.
    /// </summary>
    public string? Code { get; set; }
    /// <summary>
    /// Tên hiển thị của bộ điều kiện.
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// Mô tả nghiệp vụ của bộ điều kiện.
    /// </summary>
    public string? Description { get; set; }
    /// <summary>
    /// Cận dưới thời điểm đăng ký.
    /// </summary>
    public DateTime? RegisteredFromUtc { get; set; }
    /// <summary>
    /// Cận trên thời điểm đăng ký.
    /// </summary>
    public DateTime? RegisteredToUtc { get; set; }
    /// <summary>
    /// Khoảng số khóa học đã ghi danh.
    /// </summary>
    public VoucherGrantRange? EnrolledCourses { get; set; }
    /// <summary>
    /// Khoảng số đề thi đã ghi danh.
    /// </summary>
    public VoucherGrantRange? EnrolledExams { get; set; }
    /// <summary>
    /// Khoảng tổng sản phẩm đã ghi danh.
    /// </summary>
    public VoucherGrantRange? EnrolledProductsTotal { get; set; }
    /// <summary>
    /// Khoảng số chứng chỉ.
    /// </summary>
    public VoucherGrantRange? CertificateCount { get; set; }
    /// <summary>
    /// Điều kiện tổng tiền đã thanh toán.
    /// </summary>
    public VoucherGrantPaidAmountRule? PaidAmount { get; set; }
    /// <summary>
    /// Khoảng số khóa học Published.
    /// </summary>
    public VoucherGrantRange? PublishedCourses { get; set; }
    /// <summary>
    /// Khoảng số đề thi Published.
    /// </summary>
    public VoucherGrantRange? PublishedExams { get; set; }
    /// <summary>
    /// Khoảng tổng sản phẩm Published.
    /// </summary>
    public VoucherGrantRange? PublishedProductsTotal { get; set; }
}

/// <summary>
/// Request tạo campaign cấp voucher.
/// </summary>
public class VoucherGrantCampaignCreateRequest
{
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
    /// Voucher campaign sẽ cấp.
    /// </summary>
    public int VoucherId { get; set; }
    /// <summary>
    /// Trạng thái nghiệp vụ, mặc định Draft.
    /// </summary>
    public BusinessStatus BusinessStatus { get; set; } = BusinessStatus.Draft;
    /// <summary>
    /// Rules nullable; Draft có thể chưa khai báo rules.
    /// </summary>
    public VoucherGrantCampaignRulesRequest? Rules { get; set; }
}

/// <summary>
/// Request cập nhật campaign cấp voucher.
/// </summary>
public class VoucherGrantCampaignUpdateRequest : VoucherGrantCampaignCreateRequest
{
}

/// <summary>
/// Bộ lọc phân trang campaign cấp voucher.
/// </summary>
public class VoucherGrantCampaignPagingRequest : PagingRequest
{
    /// <summary>
    /// Lọc theo voucher.
    /// </summary>
    public int? VoucherId { get; set; }
    /// <summary>
    /// Lọc theo trạng thái nghiệp vụ.
    /// </summary>
    public BusinessStatus? BusinessStatus { get; set; }
    /// <summary>
    /// Lọc theo trạng thái lưu trữ.
    /// </summary>
    public GeneralStatus? Status { get; set; }
}
