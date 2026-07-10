using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    [Table("CAT_DocumentCategories")]
    public class CatalogDocumentCategory : BaseEntity
    {
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        public int? CatalogDocumentCategoryId { get; set; }

        [ForeignKey("CatalogDocumentCategoryId")]
        public virtual CatalogDocumentCategory? CatalogDocumentCategor { get; set; }

        [InverseProperty("CatalogDocumentCategor")]
        public virtual ICollection<CatalogDocumentCategory> ListCatalogDocumentCategory { get; set; }
            = new List<CatalogDocumentCategory>();
    }
}
