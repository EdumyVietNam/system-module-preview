using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục ngành nghề, cấu trúc cây và hỗ trợ mặc định
    /// CAT_Occupations
    /// </summary>
    [Table("CAT_Occupations")]
    public class CAT_Occupation : BaseEntity
    {
        /// <summary>
        /// FK đến ngành nghề cha (null nếu là cấp 1)
        /// </summary>
        public int? CAT_OccupationId { get; set; }

        /// <summary>
        /// Ngành nghề cha
        /// </summary>
        [ForeignKey(nameof(CAT_OccupationId))]
        public virtual CAT_Occupation? Occupation { get; set; }

        /// <summary>
        /// Danh sách ngành nghề con
        /// </summary>
        [InverseProperty(nameof(Occupation))]
        public virtual ICollection<CAT_Occupation> ListOccupation { get; set; }
            = new List<CAT_Occupation>();
    }
}
