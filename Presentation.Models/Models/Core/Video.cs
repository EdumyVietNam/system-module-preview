using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Tài nguyên video của bài học (quan hệ 1-1 với Lesson)
    /// <para>Xem trực tiếp trên YouTube hoặc tải media lên storage</para>
    /// Videos
    /// Nếu nó là storage, ưu tiên storage
    /// Nếu là video nhúng youtub thì cờ phải được bật
    /// </summary>
    [Table("Videos")]
    public class Video : BaseEntity
    {
        /// <summary>
        /// Có storage hay không
        /// </summary>
        public bool? HasStorage { get; set; } = false;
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
        /// URL video (storage)
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string? Url { get; set; } = string.Empty;

        /// <summary>
        /// Thẻ nhứng html của youtube
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string? YoutubeEmbed { get; set; } = string.Empty;

        /// <summary>
        /// Tiêu đề video
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string Title { get; set; } = string.Empty;
    }
}
