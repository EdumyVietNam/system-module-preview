using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục hình thức khóa học
    /// ví dụ: trực tuyến, 1-1
    /// CAT_CourseTypes
    /// </summary>
    [Table("CAT_CourseTypes")]
    public class CAT_CourseType : BaseEntity
    {
        /// <summary>Danh sách khóa học thuộc hình thức này</summary>
        [InverseProperty(nameof(Course.CourseType))]
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
