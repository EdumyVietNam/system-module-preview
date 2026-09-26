using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Lịch sử làm bài thi của người dùng
    /// <para>Ghi lại thời gian bắt đầu, nộp bài, điểm số và kết quả</para>
    /// ExamAttempts
    /// </summary>
    [Table("ExamAttempts")]
    public class ExamAttempt : BaseEntity
    {
        /// <summary>
        /// FK đến đề thi
        /// </summary>
        public int ExamId { get; set; }

        /// <summary>
        /// Đề thi
        /// </summary>
        [ForeignKey(nameof(ExamId))]
        public virtual Exam? Exam { get; set; }

        /// <summary>
        /// FK đến người dùng làm bài
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng làm bài
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// Thời gian bắt đầu làm bài
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime StartAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Thời gian nộp bài (null nếu chưa nộp/chưa hoàn thành)
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? SubmitAt { get; set; }

        /// <summary>
        /// Điểm số đạt được (null nếu chưa chấm/chưa nộp)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Score { get; set; }

        /// <summary>
        /// Ngưỡng đạt được snapshot tại thời điểm bắt đầu lượt thi
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? PassingScoreSnapshot { get; set; }

        /// <summary>
        /// Số câu trả lời đúng (hỗ trợ hiển thị nhanh)
        /// </summary>
        public int? TotalCorrect { get; set; }

        /// <summary>
        /// Tổng số câu hỏi trong bài thi
        /// </summary>
        public int? TotalQuestions { get; set; }

        /// <summary>
        /// Danh sách câu hỏi thực tế trong bài thi (đã được random và sắp xếp)
        /// </summary>
        [InverseProperty(nameof(AttemptQuestion.Attempt))]
        public virtual ICollection<AttemptQuestion> AttemptQuestions { get; set; } = new List<AttemptQuestion>();

        /// <summary>
        /// Danh sách đáp án người dùng đã chọn
        /// </summary>
        [InverseProperty(nameof(AttemptAnswer.Attempt))]
        public virtual ICollection<AttemptAnswer> AttemptAnswers { get; set; } = new List<AttemptAnswer>();
    }
}
