using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Ghi nhận một chương đã hoàn thành cho đúng học viên và khóa học đã ghi danh.
    /// </summary>
    [Table("EnrollmentSectionCompletions")]
    public class EnrollmentSectionCompletion : BaseEntity
    {
        /// <summary>ID học viên sở hữu ghi danh.</summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>ID khóa học của ghi danh.</summary>
        public int CourseId { get; set; }

        /// <summary>ID chương đã hoàn thành.</summary>
        public int SectionId { get; set; }

        /// <summary>Thời điểm học viên đánh dấu chương hoàn thành.</summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    }
}
