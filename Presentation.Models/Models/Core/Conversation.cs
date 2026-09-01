using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Phòng chat Q&A giữa học viên và giảng viên trong 1 khóa học
    /// <para>Mỗi cặp (Student, Instructor, Course) chỉ có 1 phòng chat duy nhất</para>
    /// Conversations
    /// </summary>
    [Table("Conversations")]
    public class Conversation : BaseEntity
    {
        /// <summary>
        /// FK đến học viên (người đặt câu hỏi)
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string StudentId { get; set; } = string.Empty;

        /// <summary>
        /// Học viên
        /// </summary>
        [ForeignKey(nameof(StudentId))]
        public virtual ApplicationUser? Student { get; set; }

        /// <summary>
        /// FK đến giảng viên (tác giả khóa học)
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string InstructorId { get; set; } = string.Empty;

        /// <summary>
        /// Giảng viên
        /// </summary>
        [ForeignKey(nameof(InstructorId))]
        public virtual ApplicationUser? Instructor { get; set; }

        /// <summary>
        /// FK đến khóa học liên quan
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Khóa học liên quan
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// Thời điểm tin nhắn cuối cùng (dùng để sort danh sách chat nhanh)
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? LastMessageAt { get; set; }

        /// <summary>
        /// Nội dung ngắn của tin nhắn cuối (hiển thị preview trong danh sách)
        /// </summary>
        [Column(TypeName = "varchar(500)")]
        public string? LastMessageSnippet { get; set; }

        /// <summary>
        /// Danh sách tin nhắn trong phòng chat
        /// </summary>
        [InverseProperty(nameof(ChatMessage.Conversation))]
        public virtual ICollection<ChatMessage> Messages { get; set; }
            = new List<ChatMessage>();
    }
}
