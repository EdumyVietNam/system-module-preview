using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại tài liệu, danh sách phẳng, hỗ trợ mặc định
    /// CAT_DocumentTypes
    /// </summary>
    [Table("CAT_DocumentTypes")]
    public class CatalogDocumentType : BaseEntity
    {
        /// <summary>
        /// Tên loại tài liệu
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả loại tài liệu
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        /// <summary>
        /// Là loại tài liệu mặc định
        /// </summary>
        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; } = 0;
    }
}
