using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    [Table("CAT_Provinces")]
    public class CatalogProvince : BaseEntity
    {
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        public int SortOrder { get; set; } = 0;

        public int? CatalogProvinceId { get; set; }

        [ForeignKey("CatalogProvinceId")]
        public virtual CatalogProvince? CatalogProvinc { get; set; }

        [InverseProperty("CatalogProvinc")]
        public virtual ICollection<CatalogProvince> ListCatalogProvince { get; set; }
            = new List<CatalogProvince>();
    }
}
