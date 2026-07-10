using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại kỳ thi, cấu trúc cây và hỗ trợ mặc định
    /// CAT_ExamCategories
    /// </summary>
    [Table("CAT_ExamCategories")]
    public class CatalogExamCategory : BaseEntity
    {
        /// <summary>
        /// Tên danh mục kỳ thi
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả danh mục kỳ thi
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
        public int? CatalogExamCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey("CatalogExamCategoryId")]
        public virtual CatalogExamCategory? CatalogExamCategor { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty("CatalogExamCategor")]
        public virtual ICollection<CatalogExamCategory> ListCatalogExamCategory { get; set; }
            = new List<CatalogExamCategory>();
    }
}
