using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Presentation.Models
{
    /// <summary>
    /// Tin nhắn trong phòng chat Q&A
    /// <para>Không kế thừa BaseEntity để tối ưu dung lượng (bảng rất lớn)</para>
    /// ChatMessages
    /// </summary>
    [Table("ChatMessages")]
    public class ChatMessage
    {
        /// <summary>
        /// Khóa chính, tự động tăng (bigint)
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        /// <summary>
        /// Mã tin nhắn do client sinh, dùng để đảm bảo gửi tin nhắn idempotent
        /// </summary>
        public Guid ClientMessageId { get; set; }

        /// <summary>
        /// FK đến phòng chat
        /// </summary>
        public int ConversationId { get; set; }

        /// <summary>
        /// Phòng chat
        /// </summary>
        [ForeignKey(nameof(ConversationId))]
        public virtual Conversation? Conversation { get; set; }

        /// <summary>
        /// FK đến người gửi tin nhắn
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string SenderId { get; set; } = string.Empty;

        /// <summary>
        /// Người gửi
        /// </summary>
        [ForeignKey(nameof(SenderId))]
        public virtual ApplicationUser? Sender { get; set; }

        /// <summary>
        /// Nội dung tin nhắn
        /// </summary>
        [Column(TypeName = "text")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Đã đọc chưa
        /// </summary>
        [Column(TypeName = "boolean")]
        public bool IsRead { get; set; } = false;

        /// <summary>
        /// Thời điểm người nhận đánh dấu đã đọc
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? ReadAt { get; set; }

        /// <summary>
        /// Thời điểm gửi tin nhắn
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Thời điểm cập nhật tin nhắn (null nếu chưa sửa)
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? UpdatedAt { get; set; }
    }
}
