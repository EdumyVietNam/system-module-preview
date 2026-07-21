using System.ComponentModel.DataAnnotations.Schema;

namespace Presentation.Models
{
    /// <summary>
    /// Bảng trung gian giữa đề thi và câu hỏi (quan hệ N-N)
    /// <para>Cho phép ghi đè điểm số và sắp xếp thứ tự câu hỏi trong từng đề thi</para>
    /// ExamQuestions
    /// </summary>
    [Table("ExamQuestions")]
    public class ExamQuestion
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
        /// FK đến câu hỏi
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Câu hỏi
        /// </summary>
        [ForeignKey(nameof(QuestionId))]
        public virtual Question? Question { get; set; }

        /// <summary>
        /// Điểm số của câu hỏi trong đề thi này (ghi đè điểm mặc định của câu hỏi)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Point { get; set; }

        /// <summary>
        /// Thứ tự xuất hiện của câu hỏi trong đề thi
        /// </summary>
        public int SortOrder { get; set; } = 0;
    }
}
