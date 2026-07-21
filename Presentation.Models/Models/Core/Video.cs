using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Tài nguyên video của bài học (quan hệ 1-1 với Lesson)
    /// <para>Xem trực tiếp trên YouTube hoặc tải media lên storage</para>
    /// Videos
    /// </summary>
    [Table("Videos")]
    public class Video : BaseEntity
    {
        /// <summary>
        /// FK đến bài học (quan hệ 1-1)
        /// </summary>
        public int LessonId { get; set; }

        /// <summary>
        /// Bài học chứa video này
        /// </summary>
        [ForeignKey(nameof(LessonId))]
        public virtual Lesson? Lesson { get; set; }

        /// <summary>
        /// URL video (YouTube hoặc storage)
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string Url { get; set; } = string.Empty;

        /// <summary>
        /// Tiêu đề video
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string Title { get; set; } = string.Empty;
    }
}
