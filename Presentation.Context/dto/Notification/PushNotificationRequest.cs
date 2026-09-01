namespace Presentation.Context.DTOs.Notification;

/// <summary>
/// DTO dau vao cho viec gui notification.
/// Duoc su dung boi InternalNotificationController va InternalNotificationClient.
/// </summary>
public class PushNotificationRequest
{
    /// <summary>ID nguoi dung nhan notification (UserId trong Identity).</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Code cua loai notification (truong Code trong CAT_NotificationTypes).</summary>
    public string NotificationTypeCode { get; set; } = string.Empty;

    /// <summary>Tieu de notification.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Noi dung chi tiet notification (ho tro HTML/Markdown).</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>URL dieu huong khi user click vao notification (null neu khong dieu huong).</summary>
    public string? ActionUrl { get; set; }

    /// <summary>ID cua entity lien quan (VD: CourseId, ExamId). Null neu khong lien ket entity cu the.</summary>
    public int? EntityId { get; set; }

    /// <summary>Ten entity lien quan (VD: "Course", "Exam", "Certificate"). Null neu khong lien ket entity cu the.</summary>
    public string? EntityType { get; set; }
}
