using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Câu hỏi trong ngân hàng đề
    /// <para>Mỗi câu hỏi có thể thuộc nhiều đề thi thông qua bảng ExamQuestion</para>
    /// Questions
    /// </summary>
    [Table("Questions")]
    public class Question : BaseEntity
    {
        /// <summary>
        /// Nội dung câu hỏi (có thể chứa mã Markdown)
        /// </summary>
        [Column(TypeName = "longtext")]
        public string Content { get; set; } = string.Empty;

        /// <summary>
        /// FK đến người dùng là tác giả câu hỏi
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string CreatorId { get; set; } = string.Empty;

        /// <summary>
        /// Tác giả câu hỏi
        /// </summary>
        [ForeignKey(nameof(CreatorId))]
        public virtual ApplicationUser? Creator { get; set; }

        /// <summary>
        /// Điểm số mặc định của câu hỏi (có thể ghi đè trong từng đề thi)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Point { get; set; } = 1;

        /// <summary>
        /// Loại câu hỏi: 0 = Trắc nghiệm, 1 = Tự luận
        /// </summary>
        public int QuestionType { get; set; } = 0;

        /// <summary>
        /// Danh sách lựa chọn trả lời (dành cho câu hỏi trắc nghiệm)
        /// </summary>
        [InverseProperty(nameof(QuestionOption.Question))]
        public virtual ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();

        /// <summary>
        /// Danh sách đề thi chứa câu hỏi này (qua bảng ExamQuestion)
        /// </summary>
        [InverseProperty(nameof(ExamQuestion.Question))]
        public virtual ICollection<ExamQuestion> ExamQuestions { get; set; } = new List<ExamQuestion>();
    }
}
