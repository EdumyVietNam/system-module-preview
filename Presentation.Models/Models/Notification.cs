using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Nội dung gốc của thông báo
    /// <para>Có thể là thông báo cá nhân (IsGlobal = false) hoặc thông báo toàn hệ thống (IsGlobal = true)</para>
    /// Notifications
    /// </summary>
    [Table("Notifications")]
    public class Notification : BaseEntity
    {
        /// <summary>
        /// FK đến danh mục loại thông báo
        /// </summary>
        public int NotificationTypeId { get; set; }

        /// <summary>
        /// Loại thông báo
        /// </summary>
        [ForeignKey(nameof(NotificationTypeId))]
        public virtual CAT_NotificationType? NotificationType { get; set; }

        /// <summary>
        /// Tiêu đề thông báo
        /// </summary>
        [Column(TypeName = "varchar(500)")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Nội dung chi tiết thông báo (hỗ trợ HTML/Markdown)
        /// </summary>
        [Column(TypeName = "text")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// URL điều hướng khi click vào thông báo (null nếu không điều hướng)
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string? ActionUrl { get; set; }

        /// <summary>
        /// Tên entity liên quan (VD: "Course", "Exam", "Certificate")
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? EntityType { get; set; }

        /// <summary>
        /// ID của entity liên quan (null nếu không liên kết entity cụ thể)
        /// </summary>
        public int? EntityId { get; set; }

        /// <summary>Khóa sự kiện chống tạo thông báo trùng khi gửi lại.</summary>
        [Column(TypeName = "varchar(200)")]
        public string? EventKey { get; set; }

        /// <summary>Dữ liệu JSON để hiển thị nội dung theo ngôn ngữ.</summary>
        [Column(TypeName = "jsonb")]
        public string? TemplateData { get; set; }

        /// <summary>
        /// true = thông báo gửi cho toàn hệ thống, false = thông báo cá nhân
        /// </summary>
        [Column(TypeName = "boolean")]
        public bool IsGlobal { get; set; } = false;

        /// <summary>
        /// Danh sách trạng thái đọc của từng user
        /// </summary>
        [InverseProperty(nameof(UserNotification.Notification))]
        public virtual ICollection<UserNotification> UserNotifications { get; set; }
            = new List<UserNotification>();
    }
}
