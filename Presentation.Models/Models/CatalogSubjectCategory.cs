using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    [Table("CAT_SubjectCategories")]
    public class CatalogSubjectCategory : BaseEntity
    {
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        public int? CatalogSubjectCategoryId { get; set; }

        [ForeignKey("CatalogSubjectCategoryId")]
        public virtual CatalogSubjectCategory? CatalogSubjectCategor { get; set; }

        [InverseProperty("CatalogSubjectCategor")]
        public virtual ICollection<CatalogSubjectCategory> ListCatalogSubjectCategory { get; set; }
            = new List<CatalogSubjectCategory>();
    }
}
