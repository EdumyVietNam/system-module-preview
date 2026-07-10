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
    public class CatalogCourseCategory : BaseEntity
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
        public int? CatalogCourseCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey("CatalogCourseCategoryId")]
        public virtual CatalogCourseCategory? CatalogCourseCategor { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty("CatalogCourseCategor")]
        public virtual ICollection<CatalogCourseCategory> ListCatalogCourseCategory { get; set; }
            = new List<CatalogCourseCategory>();
    }
}
