using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Bài học trong chương khóa học
    /// <para>Mỗi chương có thể có nhiều bài học</para>
    /// Lessons
    /// </summary>
    [Table("Lessons")]
    public class Lesson : BaseEntity
    {
        /// <summary>
        /// Tiêu đề bài học
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// FK đến chương chứa bài học
        /// </summary>
        public int SectionId { get; set; }

        /// <summary>
        /// Chương cha
        /// </summary>
        [ForeignKey(nameof(SectionId))]
        public virtual CourseSection? Section { get; set; }

        /// <summary>
        /// Thứ tự sắp xếp của bài học trong chương (tăng dần)
        /// </summary>
        public int Order { get; set; } = 0;

        /// <summary>
        /// Loại bài học
        /// </summary>
        public LessonType Type { get; set; } = LessonType.Video;

        /// <summary>
        /// Trạng thái xuất bản: Draft = nháp, Published = đã xuất bản, Archived = đã lưu trữ
        /// </summary>
        public BusinessStatus BusinessStatus { get; set; } = BusinessStatus.Draft;

        /// <summary>
        /// Thời gian dự kiến (phút)
        /// </summary>
        public int? Duration { get; set; }
    }
}
