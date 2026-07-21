using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Nội dung bài viết của bài học (quan hệ 1-1 với Lesson)
    /// <para>Người dùng nhập nội dung bằng Markdown và render ra HTML để xem trên web</para>
    /// Articles
    /// </summary>
    [Table("Articles")]
    public class Article : BaseEntity
    {
        /// <summary>
        /// FK đến bài học (quan hệ 1-1)
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Bài học chứa bài viết này
        /// </summary>
        [ForeignKey(nameof(LessonId))]
        public virtual Lesson? Lesson { get; set; }

        /// <summary>
        /// Nội dung bài viết (định dạng Markdown, sẽ render ra HTML khi hiển thị)
        /// </summary>
        [Column(TypeName = "longtext")]
        public string Content { get; set; } = string.Empty;
    }
}
