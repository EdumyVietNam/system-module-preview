using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại tài liệu, cấu trúc cây và hỗ trợ mặc định
    /// CAT_DocumentCategories
    /// </summary>
    [Table("CAT_DocumentCategories")]
    public class CatalogDocumentCategory : BaseEntity
    {
        /// <summary>
        /// Tên danh mục tài liệu
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả danh mục tài liệu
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
        public int? CatalogDocumentCategoryId { get; set; }

        /// <summary>
        /// Danh mục cha
        /// </summary>
        [ForeignKey("CatalogDocumentCategoryId")]
        public virtual CatalogDocumentCategory? CatalogDocumentCategor { get; set; }

        /// <summary>
        /// Danh sách danh mục con
        /// </summary>
        [InverseProperty("CatalogDocumentCategor")]
        public virtual ICollection<CatalogDocumentCategory> ListCatalogDocumentCategory { get; set; }
            = new List<CatalogDocumentCategory>();
    }
}
