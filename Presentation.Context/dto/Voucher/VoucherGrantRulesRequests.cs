using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;
using Presentation.Models;

namespace Presentation.Context.DTOs.Voucher;

/// <summary>
/// Dữ liệu tạo mới bộ điều kiện cấp voucher.
/// </summary>
public class VoucherGrantRulesCreateRequest
{
    /// <summary>
    /// Id campaign sở hữu bộ điều kiện.
    /// </summary>
    public int CampaignId { get; set; }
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
    /// Thời điểm đăng ký tài khoản bắt đầu.
    /// </summary>
    public DateTime? RegisteredFromUtc { get; set; }
    /// <summary>
    /// Thời điểm đăng ký tài khoản kết thúc.
    /// </summary>
    public DateTime? RegisteredToUtc { get; set; }
    /// <summary>
    /// Số lượng khóa học đã ghi danh.
    /// </summary>
    public VoucherGrantRange? EnrolledCourses { get; set; }
    /// <summary>
    /// Số lượng đề thi đã ghi danh.
    /// </summary>
    public VoucherGrantRange? EnrolledExams { get; set; }
    /// <summary>
    /// Số lượng tổng sản phẩm đã ghi danh.
    /// </summary>
    public VoucherGrantRange? EnrolledProductsTotal { get; set; }
    /// <summary>
    /// Số lượng chứng chỉ đã phát hành.
    /// </summary>
    public VoucherGrantRange? CertificateCount { get; set; }
    /// <summary>
    /// Điều kiện tổng tiền đã thanh toán.
    /// </summary>
    public VoucherGrantPaidAmountRule? PaidAmount { get; set; }
    /// <summary>
    /// Số lượng khóa học đã Published.
    /// </summary>
    public VoucherGrantRange? PublishedCourses { get; set; }
    /// <summary>
    /// Số lượng đề thi đã Published.
    /// </summary>
    public VoucherGrantRange? PublishedExams { get; set; }
    /// <summary>
    /// Số lượng tổng sản phẩm đã Published.
    /// </summary>
    public VoucherGrantRange? PublishedProductsTotal { get; set; }
}

/// <summary>
/// Dữ liệu cập nhật bộ điều kiện cấp voucher.
/// </summary>
public class VoucherGrantRulesUpdateRequest : VoucherGrantRulesCreateRequest
{
}

/// <summary>
/// Bộ lọc phân trang bộ điều kiện cấp voucher.
/// </summary>
public class VoucherGrantRulesPagingRequest : PagingRequest
{
    /// <summary>
    /// Lọc theo campaign.
    /// </summary>
    public int? CampaignId { get; set; }
    /// <summary>
    /// Lọc theo trạng thái lưu trữ.
    /// </summary>
    public GeneralStatus? Status { get; set; }
}
