using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục địa bàn hành chính (Tỉnh/Huyện/Xã), cấu trúc cây 3 cấp
    /// CAT_Provinces
    /// </summary>
    [Table("CAT_Provinces")]
    public class CatalogProvince : BaseEntity
    {
        /// <summary>
        /// Tên địa bàn (Tỉnh/Huyện/Xã)
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả địa bàn
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// FK đến địa bàn cha (null = Tỉnh, cấp 2 = Huyện, cấp 3 = Xã)
        /// </summary>
        public int? CatalogProvinceId { get; set; }

        /// <summary>
        /// Địa bàn cha
        /// </summary>
        [ForeignKey("CatalogProvinceId")]
        public virtual CatalogProvince? CatalogProvinc { get; set; }

        /// <summary>
        /// Danh sách địa bàn con
        /// </summary>
        [InverseProperty("CatalogProvinc")]
        public virtual ICollection<CatalogProvince> ListCatalogProvince { get; set; }
            = new List<CatalogProvince>();
    }
}
