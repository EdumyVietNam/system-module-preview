using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục địa bàn hành chính (Tỉnh/Huyện/Xã), cấu trúc cây 3 cấp
    /// CAT_Provinces
    /// </summary>
    [Table("CAT_Provinces")]
    public class CAT_Province : BaseEntity
    {
        /// <summary>
        /// FK đến địa bàn cha (null = Tỉnh, cấp 2 = Huyện, cấp 3 = Xã)
        /// </summary>
        public int? CAT_ProvinceId { get; set; }

        /// <summary>
        /// Địa bàn cha
        /// </summary>
        [ForeignKey(nameof(CAT_ProvinceId))]
        public virtual CAT_Province? Province { get; set; }

        /// <summary>
        /// Danh sách địa bàn con
        /// </summary>
        [InverseProperty(nameof(Province))]
        public virtual ICollection<CAT_Province> ListProvince { get; set; }
            = new List<CAT_Province>();
    }
}
