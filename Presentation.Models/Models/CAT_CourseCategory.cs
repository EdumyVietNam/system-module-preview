using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại khóa học, cấu trúc cây và hỗ trợ mặc định
    /// CAT_CourseCategories
    /// </summary>
    [Table("CAT_CourseCategories")]
    public class CAT_CourseCategory : BaseEntity
    {
        /// <summary>
        /// FK đến danh mục cha
        /// </summary>
        public int? CAT_CourseCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey(nameof(CAT_CourseCategoryId))]
        public virtual CAT_CourseCategory? CourseCategory { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty(nameof(CourseCategory))]
        public virtual ICollection<CAT_CourseCategory> ListCourseCategory { get; set; }
            = new List<CAT_CourseCategory>();
    }
}
