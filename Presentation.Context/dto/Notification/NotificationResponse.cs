namespace Presentation.Context.DTOs.Notification;

/// <summary>
/// DTO dau ra dai dien cho notification duoc gui toi client qua SignalR.
/// Chua du thong tin de client hien thi notification day du.
/// </summary>
public class NotificationResponse
{
    /// <summary>ID cua notification.</summary>
    public int Id { get; set; }

    /// <summary>ID thống nhất với UserNotification API.</summary>
    public int NotificationId { get; set; }

    /// <summary>Tieu de notification.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Noi dung chi tiet notification.</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>Dữ liệu JSON cho nội dung đa ngôn ngữ.</summary>
    public string? TemplateData { get; set; }

    /// <summary>URL dieu huong khi click vao notification.</summary>
    public string? ActionUrl { get; set; }

    /// <summary>ID cua entity lien quan.</summary>
    public int? EntityId { get; set; }

    /// <summary>Ten entity lien quan (VD: "Course", "Exam").</summary>
    public string? EntityType { get; set; }

    /// <summary>Code cua loai notification (VD: "COURSE_ENROLLED").</summary>
    public string TypeCode { get; set; } = string.Empty;

    /// <summary>Ten hien thi cua loai notification.</summary>
    public string TypeName { get; set; } = string.Empty;

    /// <summary>Icon cua loai notification (Material Icon name hoac CSS class).</summary>
    public string? Icon { get; set; }

    /// <summary>Mau chu dao cua loai notification (hex hoac color name).</summary>
    public string? Color { get; set; }

    /// <summary>Trang thai doc cua nguoi dung (true = da doc, false = chua doc).</summary>
    public bool IsRead { get; set; }

    /// <summary>Thoi diem nhan notification.</summary>
    public DateTime CreatedAt { get; set; }
}
