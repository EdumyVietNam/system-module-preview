using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Bằng cấp/chứng chỉ của người dùng
    /// <para>Mỗi người dùng có thể có nhiều chứng chỉ, mỗi chứng chỉ gắn với khóa học hoặc đề thi</para>
    /// Certificates
    /// </summary>
    [Table("Certificates")]
    public class Certificate : BaseEntity
    {
        /// <summary>
        /// FK đến người dùng sở hữu chứng chỉ
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng sở hữu chứng chỉ
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// FK đến khóa học (null nếu chứng chỉ không gắn khóa học)
        /// </summary>
        public int? CourseId { get; set; }

        /// <summary>
        /// Khóa học liên quan đến chứng chỉ
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// FK đến đề thi (null nếu chứng chỉ không gắn đề thi)
        /// </summary>
        public int? ExamId { get; set; }

        /// <summary>
        /// Đề thi liên quan đến chứng chỉ
        /// </summary>
        [ForeignKey(nameof(ExamId))]
        public virtual Exam? Exam { get; set; }

        /// <summary>
        /// Số chứng chỉ duy nhất
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? CertificateNumber { get; set; }

        /// <summary>
        /// URL file chứng chỉ (PDF/Hình ảnh)
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string? CertificateUrl { get; set; }

        /// <summary>
        /// Thời gian cấp chứng chỉ
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    }
}
