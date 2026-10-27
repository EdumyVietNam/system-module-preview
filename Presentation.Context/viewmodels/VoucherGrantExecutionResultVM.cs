namespace Presentation.Context.ViewModels;

/// <summary>
/// Thống kê kết quả thực thi một campaign cấp voucher trong một phiên.
/// </summary>
public class VoucherGrantExecutionResultVM
{
    /// <summary>Id campaign đã xử lý.</summary>
    public int CampaignId { get; set; }

    /// <summary>Tổng số user được đánh giá.</summary>
    public int TotalUsers { get; set; }

    /// <summary>Số user được tạo quyền voucher mới.</summary>
    public int GrantedCount { get; set; }

    /// <summary>Số user đã có quyền voucher từ trước.</summary>
    public int AlreadyGrantedCount { get; set; }

    /// <summary>Số user bị bỏ qua vì không đạt điều kiện.</summary>
    public int SkippedCount { get; set; }

    /// <summary>Số user không xử lý thành công sau toàn bộ lượt retry.</summary>
    public int FailedCount { get; set; }

    /// <summary>Số user đã được đưa vào ít nhất một lượt retry.</summary>
    public int RetriedUserCount { get; set; }

    /// <summary>Danh sách user còn lỗi sau lượt retry cuối.</summary>
    public List<string> FailedUserIds { get; set; } = new();
}
