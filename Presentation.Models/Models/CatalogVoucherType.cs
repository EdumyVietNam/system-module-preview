using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại voucher, danh sách phẳng, hỗ trợ mặc định
    /// CAT_VoucherTypes
    /// </summary>
    [Table("CAT_VoucherTypes")]
    public class CatalogVoucherType : BaseEntity
    {
        /// <summary>
        /// Tên loại voucher
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả loại voucher
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        /// <summary>
        /// Là loại voucher mặc định
        /// </summary>
        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; } = 0;
    }
}
