using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Bảng tham chiếu đến câu hỏi thực tế trong bài thi của người dùng
    /// <para>Ghi lại thứ tự hiển thị thực tế của từng câu hỏi (sau khi random)</para>
    /// AttemptQuestions
    /// </summary>
    [Table("AttemptQuestions")]
    public class AttemptQuestion : BaseEntity
    {
        /// <summary>
        /// FK đến lịch sử làm bài thi
        /// </summary>
        public int AttemptId { get; set; }

        /// <summary>
        /// Lịch sử làm bài thi
        /// </summary>
        [ForeignKey(nameof(AttemptId))]
        public virtual ExamAttempt? Attempt { get; set; }

        /// <summary>
        /// FK đến câu hỏi trong ngân hàng đề
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Câu hỏi
        /// </summary>
        [ForeignKey(nameof(QuestionId))]
        public virtual Question? Question { get; set; }

        /// <summary>
        /// Thứ tự hiển thị thực tế của câu hỏi trong đề (sau khi đã random)
        /// </summary>
        public int Order { get; set; }
    }
}
