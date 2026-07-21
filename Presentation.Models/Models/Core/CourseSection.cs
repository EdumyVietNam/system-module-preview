using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Chương của khóa học
    /// <para>Mỗi khóa học có thể có nhiều chương, mỗi chương có thể chứa nhiều bài học</para>
    /// CourseSections
    /// </summary>
    [Table("CourseSections")]
    public class CourseSection : BaseEntity
    {
        /// <summary>
        /// FK đến khóa học chứa chương này
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Khóa học cha
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// Tiêu đề của chương
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Thứ tự sắp xếp của chương trong khóa học (tăng dần)
        /// </summary>
        public int Order { get; set; } = 0;

        /// <summary>
        /// Danh sách bài học trong chương
        /// </summary>
        [InverseProperty(nameof(Lesson.Section))]
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
