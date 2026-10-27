using Presentation.Common.Constants;
using Presentation.Models;

namespace Presentation.Context.ViewModels;

/// <summary>
/// Thông tin đầy đủ của bộ điều kiện cấp voucher.
/// </summary>
public class VoucherGrantRulesVM
{
    /// <summary>
    /// Id bộ điều kiện.
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// Mã bộ điều kiện.
    /// </summary>
    public string? Code { get; set; }
    /// <summary>
    /// Tên bộ điều kiện.
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// Mô tả bộ điều kiện.
    /// </summary>
    public string? Description { get; set; }
    /// <summary>
    /// Đánh dấu bản ghi mặc định.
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
    /// Id campaign.
    /// </summary>
    public int CampaignId { get; set; }
    /// <summary>
    /// Phiên bản cấu trúc điều kiện.
    /// </summary>
    public int RulesVersion { get; set; }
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
