using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Đáp án mà người dùng đã chọn/nhập trong bài thi
    /// <para>Mỗi bản ghi tương ứng với câu trả lời của một câu hỏi trong một lần thi</para>
    /// AttemptAnswers
    /// </summary>
    [Table("AttemptAnswers")]
    public class AttemptAnswer : BaseEntity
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
        /// FK đến câu hỏi
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Câu hỏi
        /// </summary>
        [ForeignKey(nameof(QuestionId))]
        public virtual Question? Question { get; set; }

        /// <summary>
        /// FK đến lựa chọn người dùng đã chọn (null nếu câu hỏi tự luận hoặc bỏ qua)
        /// </summary>
        public int? SelectedOptionId { get; set; }

        /// <summary>
        /// Lựa chọn người dùng đã chọn
        /// </summary>
        [ForeignKey(nameof(SelectedOptionId))]
        public virtual QuestionOption? SelectedOption { get; set; }
    }
}
