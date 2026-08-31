using System.ComponentModel.DataAnnotations.Schema;

namespace Presentation.Models
{
    /// <summary>
    /// Bảng trung gian lưu trạng thái đọc thông báo của từng người dùng
    /// <para>Không kế thừa BaseEntity để tránh phình audit trail</para>
    /// UserNotifications
    /// </summary>
    [Table("UserNotifications")]
    public class UserNotification
    {
        /// <summary>
        /// FK đến thông báo
        /// </summary>
        public int NotificationId { get; set; }

        /// <summary>
        /// Thông báo
        /// </summary>
        [ForeignKey(nameof(NotificationId))]
        public virtual Notification? Notification { get; set; }

        /// <summary>
        /// FK đến người dùng
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng nhận thông báo
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// Đã đọc thông báo chưa
        /// </summary>
        [Column(TypeName = "boolean")]
        public bool IsRead { get; set; } = false;

        /// <summary>
        /// Thời điểm đọc thông báo (null nếu chưa đọc)
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? ReadAt { get; set; }

        /// <summary>
        /// Thời điểm nhận thông báo
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
