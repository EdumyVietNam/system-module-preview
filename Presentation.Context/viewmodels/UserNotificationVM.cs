namespace Presentation.Context.ViewModels
{
    /// <summary>
    /// ViewModel đại diện cho thông báo được gán cho một người dùng cụ thể.
    /// </summary>
    public class UserNotificationVM
    {
        /// <summary>ID của thông báo.</summary>
        public int NotificationId { get; set; }

        /// <summary>ID của người dùng.</summary>
        public string UserId { get; set; } = string.Empty;

        /// <summary>Tiêu đề thông báo.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Nội dung thông báo.</summary>
        public string Content { get; set; } = string.Empty;

        /// <summary>Dữ liệu JSON cho nội dung đa ngôn ngữ.</summary>
        public string? TemplateData { get; set; }

        /// <summary>URL điều hướng khi click vào thông báo.</summary>
        public string? ActionUrl { get; set; }

        /// <summary>Tên loại entity liên quan.</summary>
        public string? EntityType { get; set; }

        /// <summary>ID của entity liên quan.</summary>
        public int? EntityId { get; set; }

        /// <summary>Code của loại thông báo.</summary>
        public string TypeCode { get; set; } = string.Empty;

        /// <summary>Tên hiển thị của loại thông báo.</summary>
        public string TypeName { get; set; } = string.Empty;

        /// <summary>Icon của loại thông báo.</summary>
        public string? Icon { get; set; }

        /// <summary>Màu chủ đạo của loại thông báo.</summary>
        public string? Color { get; set; }

        /// <summary>Trạng thái đã đọc.</summary>
        public bool IsRead { get; set; }

        /// <summary>Thờii điểm đọc thông báo.</summary>
        public DateTime? ReadAt { get; set; }

        /// <summary>Thờii điểm nhận thông báo.</summary>
        public DateTime CreatedAt { get; set; }
    }
}
