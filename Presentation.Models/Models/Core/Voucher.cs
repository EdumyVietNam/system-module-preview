using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Voucher/mã giảm giá
    /// <para>Mỗi voucher thuộc một loại (VoucherType) và có thể được phát cho nhiều người dùng</para>
    /// Vouchers
    /// </summary>
    [Table("Vouchers")]
    public class Voucher : BaseEntity
    {
        /// <summary>
        /// Mã voucher (duy nhất, người dùng nhập để áp dụng)
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// FK đến danh mục loại voucher (cho khóa học, đề thi, cả 2)
        /// </summary>
        public int VoucherTypeId { get; set; }

        /// <summary>
        /// Loại voucher
        /// </summary>
        [ForeignKey(nameof(VoucherTypeId))]
        public virtual CAT_VoucherType? VoucherType { get; set; }

        /// <summary>
        /// Loại giảm giá: 0 = Phần trăm (%), 1 = Số tiền cố định (VNĐ)
        /// </summary>
        public int DiscountType { get; set; } = 0;

        /// <summary>
        /// Giá trị giảm giá (số phần trăm hoặc số tiền tùy theo DiscountType)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; } = 0;

        /// <summary>
        /// Điều kiện áp dụng (VD: đơn tối thiểu 100,000đ)
        /// </summary>
        [Column(TypeName = "longtext")]
        public string? Condition { get; set; }

        /// <summary>
        /// Số lần sử dụng tối đa (0 = không giới hạn)
        /// </summary>
        public int MaxUsage { get; set; } = 0;

        /// <summary>
        /// Số lần đã sử dụng
        /// </summary>
        public int CurrentUsage { get; set; } = 0;

        /// <summary>
        /// Ngày bắt đầu có hiệu lực (null = không giới hạn)
        /// </summary>
        [Column(TypeName = "datetime(6)")]
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Ngày kết thúc hiệu lực (null = không giới hạn)
        /// </summary>
        [Column(TypeName = "datetime(6)")]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Danh sách người dùng đã nhận voucher này
        /// </summary>
        [InverseProperty(nameof(UserVoucher.Voucher))]
        public virtual ICollection<UserVoucher> UserVouchers { get; set; } = new List<UserVoucher>();
    }
}
