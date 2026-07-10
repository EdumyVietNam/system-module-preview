using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    [Table("CAT_Occupations")]
    public class CatalogOccupation : BaseEntity
    {
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        public int? CatalogOccupationId { get; set; }

        [ForeignKey("CatalogOccupationId")]
        public virtual CatalogOccupation? CatalogOccupatio { get; set; }

        [InverseProperty("CatalogOccupatio")]
        public virtual ICollection<CatalogOccupation> ListCatalogOccupation { get; set; }
            = new List<CatalogOccupation>();
    }
}
