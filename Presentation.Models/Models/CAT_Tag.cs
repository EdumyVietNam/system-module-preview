using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục thẻ tag, danh sách phẳng, không có cấu trúc cây và không hỗ trợ mặc định
    /// CAT_Tags
    /// </summary>
    [Table("CAT_Tags")]
    public class CAT_Tag : BaseEntity
    {
        /// <summary>Danh sách khóa học được gắn thẻ tag này</summary>
        [InverseProperty(nameof(Course.Tag))]
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
