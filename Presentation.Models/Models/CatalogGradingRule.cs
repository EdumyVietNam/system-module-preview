using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    [Table("CAT_GradingRules")]
    public class CatalogGradingRule : BaseEntity
    {
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal MinScore { get; set; } = 0;

        [Column(TypeName = "decimal(5,2)")]
        public decimal MaxScore { get; set; } = 10;

        [Column(TypeName = "tinyint(1)")]
        public bool IsPass { get; set; } = false;

        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        public int SortOrder { get; set; } = 0;
    }
}
