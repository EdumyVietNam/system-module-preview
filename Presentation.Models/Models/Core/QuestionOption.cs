using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Lựa chọn trả lời cho câu hỏi trắc nghiệm
    /// <para>Mỗi câu hỏi có thể có nhiều lựa chọn, trong đó có 1 hoặc nhiều đáp án đúng</para>
    /// QuestionOptions
    /// </summary>
    [Table("QuestionOptions")]
    public class QuestionOption : BaseEntity
    {
        /// <summary>
        /// FK đến câu hỏi chứa lựa chọn này
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Câu hỏi cha
        /// </summary>
        [ForeignKey(nameof(QuestionId))]
        public virtual Question? Question { get; set; }

        /// <summary>
        /// Nội dung của lựa chọn
        /// </summary>
        [Column(TypeName = "longtext")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// Là đáp án đúng (true/false), có thể có nhiều đáp án đúng
        /// </summary>
        [Column(TypeName = "tinyint(1)")]
        public bool IsCorrect { get; set; } = false;
    }
}
