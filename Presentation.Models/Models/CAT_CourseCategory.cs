using System.ComponentModel.DataAnnotations;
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
        /// Tên danh mục khóa học
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả danh mục khóa học
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        /// <summary>
        /// Là danh mục mặc định
        /// </summary>
        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// FK đến danh mục cha
        /// </summary>
        public int? CAT_CourseCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey("CAT_CourseCategoryId")]
        public virtual CAT_CourseCategory? CAT_CourseCategor { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty("CAT_CourseCategor")]
        public virtual ICollection<CAT_CourseCategory> ListCAT_CourseCategory { get; set; }
            = new List<CAT_CourseCategory>();
    }
}
