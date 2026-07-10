using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    [Table("CAT_ExamCategories")]
    public class CatalogExamCategory : BaseEntity
    {
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        public int? CatalogExamCategoryId { get; set; }

        [ForeignKey("CatalogExamCategoryId")]
        public virtual CatalogExamCategory? CatalogExamCategor { get; set; }

        [InverseProperty("CatalogExamCategor")]
        public virtual ICollection<CatalogExamCategory> ListCatalogExamCategory { get; set; }
            = new List<CatalogExamCategory>();
    }
}
