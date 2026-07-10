using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục thẻ tag, danh sách phẳng, không có cấu trúc cây và không hỗ trợ mặc định
    /// CAT_Tags
    /// </summary>
    [Table("CAT_Tags")]
    public class CatalogTag : BaseEntity
    {
        /// <summary>
        /// Tên thẻ
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả thẻ
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; } = 0;
    }
}
