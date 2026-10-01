using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Presentation.Models;

/// <summary>Lưu yêu cầu gửi thông báo chưa hoàn tất để có thể gửi lại.</summary>
[Table("NotificationOutbox")]
public class NotificationOutbox
{
    /// <summary>Khóa tự tăng của hàng đợi.</summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }
    /// <summary>Khóa sự kiện dùng để chống tạo thông báo trùng.</summary>
    public string EventKey { get; set; } = string.Empty;
    /// <summary>Module sở hữu yêu cầu gửi.</summary>
    public string SourceModule { get; set; } = "system";
    /// <summary>Người nhận.</summary>
    public string RecipientUserId { get; set; } = string.Empty;
    /// <summary>Mã loại thông báo.</summary>
    public string TypeCode { get; set; } = string.Empty;
    /// <summary>Tiêu đề dự phòng.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Nội dung dự phòng.</summary>
    public string Content { get; set; } = string.Empty;
    /// <summary>Dữ liệu hiển thị đa ngôn ngữ ở dạng JSON.</summary>
    public string? TemplateData { get; set; }
    /// <summary>Đường dẫn nội bộ khi mở thông báo.</summary>
    public string? ActionUrl { get; set; }
    /// <summary>Loại thực thể liên quan.</summary>
    public string? EntityType { get; set; }
    /// <summary>ID thực thể liên quan.</summary>
    public int? EntityId { get; set; }
    /// <summary>ID thông báo đã được lưu.</summary>
    public int? NotificationId { get; set; }
    /// <summary>Số lần gửi thất bại.</summary>
    public int AttemptCount { get; set; }
    /// <summary>Thời gian tạo yêu cầu.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    /// <summary>Thời gian thử gửi tiếp theo.</summary>
    public DateTime NextAttemptAt { get; set; } = DateTime.UtcNow;
    /// <summary>Thời gian hết hạn quyền xử lý tạm thời.</summary>
    public DateTime? LeaseUntil { get; set; }
    /// <summary>Thời gian gửi thành công.</summary>
    public DateTime? DeliveredAt { get; set; }
    /// <summary>Lỗi gần nhất.</summary>
    public string? LastError { get; set; }
}
