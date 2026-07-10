using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục thang điểm đánh giá, hỗ trợ mặc định
    /// CAT_GradingRules
    /// </summary>
    [Table("CAT_GradingRules")]
    public class CatalogGradingRule : BaseEntity
    {
        /// <summary>
        /// Tên thang điểm
        /// </summary>
        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Mô tả thang điểm
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Description { get; set; }

        /// <summary>
        /// Điểm tối thiểu
        /// </summary>
        [Column(TypeName = "decimal(5,2)")]
        public decimal MinScore { get; set; } = 0;

        /// <summary>
        /// Điểm tối đa
        /// </summary>
        [Column(TypeName = "decimal(5,2)")]
        public decimal MaxScore { get; set; } = 10;

        /// <summary>
        /// Là điểm đạt (true = đạt, false = không đạt)
        /// </summary>
        [Column(TypeName = "tinyint(1)")]
        public bool IsPass { get; set; } = false;

        /// <summary>
        /// Là thang điểm mặc định
        /// </summary>
        [Column(TypeName = "tinyint(1)")]
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// Thứ tự sắp xếp
        /// </summary>
        public int SortOrder { get; set; } = 0;
    }
}
