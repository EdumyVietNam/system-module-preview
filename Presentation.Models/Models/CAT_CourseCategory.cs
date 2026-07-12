using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại khóa học, cấu trúc cây và hỗ trợ mặc định
    /// Phân loại khóa hhọc theo chủ đề, lĩnh vực.
    /// ví dụ: Công nghệ thông tin -> Lập trình backend -> NetCore
    /// CAT_CourseCategories
    /// </summary>
    [Table("CAT_CourseCategories")]
    public class CAT_CourseCategory : BaseEntity
    {
        /// <summary>
        /// FK đến danh mục cha
        /// </summary>
        public int? ParentId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public virtual CAT_CourseCategory? Parent { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty(nameof(Parent))]
        public virtual ICollection<CAT_CourseCategory> Children { get; set; }
            = new List<CAT_CourseCategory>();
    }
}
