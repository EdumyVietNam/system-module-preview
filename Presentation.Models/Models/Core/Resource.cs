using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Tài nguyên tài liệu của bài học (quan hệ 1-1 với Lesson)
    /// <para>Có thể tải về, hỗ trợ các định dạng: pdf, word, excel</para>
    /// Resources
    /// </summary>
    [Table("Resources")]
    public class Resource : BaseEntity
    {
        /// <summary>
        /// FK đến bài học (quan hệ 1-1)
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Bài học chứa tài liệu này
        /// </summary>
        [ForeignKey(nameof(LessonId))]
        public virtual Lesson? Lesson { get; set; }

        /// <summary>
        /// URL tài liệu (storage)
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// Tiêu đề tài liệu
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// FK đến danh mục loại tài liệu (pdf, video, excel, word)
        /// </summary>
        public int? DocumentTypeId { get; set; }

        /// <summary>
        /// Loại tài liệu
        /// </summary>
        [ForeignKey(nameof(DocumentTypeId))]
        public virtual CAT_DocumentType? DocumentType { get; set; }
    }
}
