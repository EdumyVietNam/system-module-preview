using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Danh mục mục đích tạo voucher, được lưu dưới dạng danh sách phẳng.
    /// </summary>
    [Table("CAT_VoucherTypes")]
    public class CAT_VoucherType : BaseEntity
    {
        /// <summary>
        /// Danh sách voucher thuộc mục đích này.
        /// </summary>
        [InverseProperty(nameof(Voucher.VoucherType))]
        public virtual ICollection<Voucher> Vouchers { get; set; } = new List<Voucher>();
    }
}
