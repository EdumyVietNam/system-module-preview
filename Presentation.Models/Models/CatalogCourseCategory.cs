using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    [Table("CAT_CourseCategories")]
    public class CatalogCourseCategory : BaseEntity
    {
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        public int SortOrder { get; set; } = 0;

        public int? CatalogCourseCategoryId { get; set; }

        [ForeignKey("CatalogCourseCategoryId")]
        public virtual CatalogCourseCategory? CatalogCourseCategor { get; set; }

        [InverseProperty("CatalogCourseCategor")]
        public virtual ICollection<CatalogCourseCategory> ListCatalogCourseCategory { get; set; }
            = new List<CatalogCourseCategory>();
    }
}
