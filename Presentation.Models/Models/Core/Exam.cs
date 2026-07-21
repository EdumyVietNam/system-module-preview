using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Đề thi trên hệ thống
    /// <para>Mỗi đề thi có thể thuộc về một khóa học hoặc không (đề thi độc lập)</para>
    /// Exams
    /// </summary>
    [Table("Exams")]
    public class Exam : BaseEntity
    {
        /// <summary>
        /// Tiêu đề đề thi
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// FK đến người dùng là tác giả đề thi
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string CreatorId { get; set; } = string.Empty;

        /// <summary>
        /// Tác giả đề thi
        /// </summary>
        [ForeignKey(nameof(CreatorId))]
        public virtual ApplicationUser? Creator { get; set; }

        /// <summary>
        /// FK đến khóa học (null nếu đề thi độc lập, không thuộc khóa học nào)
        /// </summary>
        public int? CourseId { get; set; }

        /// <summary>
        /// Khóa học chứa đề thi (nếu có)
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// Thời gian làm bài tối đa (phút)
        /// </summary>
        public int DurationMinutes { get; set; } = 0;

        /// <summary>
        /// Tổng điểm tối đa của đề thi
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPoints { get; set; } = 0;

        /// <summary>
        /// Điểm đạt yêu cầu (đậu)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? PassingScore { get; set; }

        /// <summary>
        /// Danh sách câu hỏi trong đề thi (qua bảng trung gian ExamQuestion)
        /// </summary>
        [InverseProperty(nameof(ExamQuestion.Exam))]
        public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();

        /// <summary>
        /// Danh sách lịch sử thi của người dùng cho đề thi này
        /// </summary>
        [InverseProperty(nameof(ExamAttempt.Exam))]
        public virtual ICollection<ExamAttempt> Attempts { get; set; } = new List<ExamAttempt>();
    }
}
