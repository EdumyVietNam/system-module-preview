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
        public int? ParentId { get; set; }

        /// <summary>
        /// Địa bàn cha
        /// </summary>
        [ForeignKey(nameof(ParentId))]
        public virtual CAT_Province? Parent { get; set; }

        /// <summary>
        /// Danh sách địa bàn con
        /// </summary>
        [InverseProperty(nameof(Parent))]
        public virtual ICollection<CAT_Province> Children { get; set; }
            = new List<CAT_Province>();
    }
}
