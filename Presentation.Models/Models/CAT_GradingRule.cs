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
    public class CAT_GradingRule : BaseEntity
    {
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
    }
}
