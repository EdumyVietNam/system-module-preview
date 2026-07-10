using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục ngành nghề, cấu trúc cây và hỗ trợ mặc định
    /// CAT_Occupations
    /// </summary>
    [Table("CAT_Occupations")]
    public class CatalogOccupation : BaseEntity
    {
        /// <summary>
        /// Tên ngành nghề
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả ngành nghề
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        /// <summary>
        /// Là ngành nghề mặc định
        /// </summary>
        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; } = 0;

        /// <summary>
        /// FK đến ngành nghề cha (null nếu là cấp 1)
        /// </summary>
        public int? CatalogOccupationId { get; set; }

        /// <summary>
        /// Ngành nghề cha
        /// </summary>
        [ForeignKey("CatalogOccupationId")]
        public virtual CatalogOccupation? CatalogOccupatio { get; set; }

        /// <summary>
        /// Danh sách ngành nghề con
        /// </summary>
        [InverseProperty("CatalogOccupatio")]
        public virtual ICollection<CatalogOccupation> ListCatalogOccupation { get; set; }
            = new List<CatalogOccupation>();
    }
}
