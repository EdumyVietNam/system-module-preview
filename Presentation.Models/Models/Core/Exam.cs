using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Đề thi trên hệ thống
    /// <para>Đề thi có 2 loại: đi kèm khóa học (có CourseId hoặc LessonId) hoặc bán lẻ (không thuộc khóa học/lesson nào)</para>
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
        /// FK đến khóa học (null nếu đề thi bán lẻ, không thuộc khóa học nào)
        /// </summary>
        public int? CourseId { get; set; }

        /// <summary>
        /// Khóa học chứa đề thi (nếu có)
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// FK đến danh mục loại kỳ thi (có thể null)
        /// </summary>
        public int? ExamCategoryId { get; set; }

        /// <summary>
        /// Danh mục loại kỳ thi của đề thi
        /// </summary>
        [ForeignKey(nameof(ExamCategoryId))]
        public virtual CAT_ExamCategory? ExamCategory { get; set; }

        /// <summary>
        /// FK đến bài học (null nếu đề thi không gắn vào lesson)
        /// </summary>
        public int? LessonId { get; set; }

        /// <summary>
        /// Bài học chứa đề thi này (nếu đề thi được gắn vào lesson kiểu Bài kiểm tra)
        /// </summary>
        [ForeignKey(nameof(LessonId))]
        public virtual Lesson? Lesson { get; set; }

        /// <summary>
        /// Giá bán đề thi (chỉ dùng cho đề thi bán lẻ)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } = 0;

        /// <summary>
        /// Giá khuyến mãi (chỉ dùng cho đề thi bán lẻ)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? PromotionPrice { get; set; }

        /// <summary>
        /// URL ảnh thumbnail đại diện đề thi (phục vụ trang bán đề)
        /// </summary>
        [Column(TypeName = "varchar(500)")]
        public string? ThumbnailUrl { get; set; }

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
        /// Trạng thái xuất bản: Draft = nháp, Published = đã xuất bản, Archived = đã lưu trữ
        /// </summary>
        public BusinessStatus BusinessStatus { get; set; } = BusinessStatus.Draft;

        public DateTime? SubmittedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }

        [Column(TypeName = "varchar(36)")]
        public string? ReviewedBy { get; set; }

        [Column(TypeName = "text")]
        public string? ReviewNote { get; set; }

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

        /// <summary>
        /// Danh sách người dùng đã mua/ghi danh đề thi bán lẻ
        /// </summary>
        [InverseProperty(nameof(ExamEnrollment.Exam))]
        public virtual ICollection<ExamEnrollment> Enrollments { get; set; } = new List<ExamEnrollment>();

        /// <summary>
        /// Danh sách bình luận đánh giá đề thi
        /// </summary>
        [InverseProperty(nameof(ExamComment.Exam))]
        public virtual ICollection<ExamComment> Comments { get; set; } = new List<ExamComment>();

        /// <summary>
        /// Danh sách chứng chỉ cấp cho đề thi này
        /// </summary>
        [InverseProperty(nameof(Certificate.Exam))]
        public virtual ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();
    }
}
