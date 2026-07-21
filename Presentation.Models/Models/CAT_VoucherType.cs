using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục loại voucher, danh sách phẳng, hỗ trợ mặc định
    /// CAT_VoucherTypes
    /// </summary>
    [Table("CAT_VoucherTypes")]
    public class CAT_VoucherType : BaseEntity
    {
        /// <summary>Danh sách voucher thuộc loại này</summary>
        [InverseProperty(nameof(Voucher.VoucherType))]
        public virtual ICollection<Voucher> Vouchers { get; set; } = new List<Voucher>();
    }
}
