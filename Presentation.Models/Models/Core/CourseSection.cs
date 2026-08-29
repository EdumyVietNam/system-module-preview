using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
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
        /// Bắt buộc phải hoàn thành chương này để hoàn thành khóa học
        /// </summary>
        [Column(TypeName = "boolean")]
        public bool IsRequired { get; set; } = true;

        /// <summary>
        /// Tổng số bài học trong chương (được tự động cập nhật khi thêm/xóa bài học)
        /// </summary>
        public int TotalLessons { get; set; } = 0;

        /// <summary>
        /// Số bài học đã hoàn thành (được tự động cập nhật khi người dùng hoàn thành bài học)
        /// </summary>
        public int CompletedLessons { get; set; } = 0;

        /// <summary>
        /// Trạng thái xuất bản: Draft = nháp, Published = đã xuất bản, Archived = đã lưu trữ
        /// </summary>
        public BusinessStatus BusinessStatus { get; set; } = BusinessStatus.Draft;

        /// <summary>
        /// Danh sách bài học trong chương
        /// </summary>
        [InverseProperty(nameof(Lesson.Section))]
        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
