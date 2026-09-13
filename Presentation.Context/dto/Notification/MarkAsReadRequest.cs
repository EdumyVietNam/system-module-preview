namespace Presentation.Context.DTOs.Notification
{
    /// <summary>
    /// DTO đầu vào để đánh dấu nhiều thông báo là đã đọc.
    /// </summary>
    public class MarkAsReadRequest
    {
        /// <summary>
        /// Danh sách ID thông báo cần đánh dấu đã đọc.
        /// </summary>
        public List<int> NotificationIds { get; set; } = new List<int>();
    }
}
