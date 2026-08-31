using System.ComponentModel.DataAnnotations.Schema;

namespace Presentation.Models
{
    /// <summary>
    /// Bảng trung gian giữa người dùng và voucher
    /// <para>Một người dùng có thể nhận nhiều voucher, một voucher có thể được phát cho nhiều người dùng</para>
    /// UserVouchers
    /// </summary>
    [Table("UserVouchers")]
    public class UserVoucher
    {
        /// <summary>
        /// FK đến người dùng nhận voucher
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng nhận voucher
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// FK đến voucher đã phát cho người dùng
        /// </summary>
        public int VoucherId { get; set; }

        /// <summary>
        /// Voucher
        /// </summary>
        [ForeignKey(nameof(VoucherId))]
        public virtual Voucher? Voucher { get; set; }

        /// <summary>
        /// Thời gian hết hạn của voucher đối với người dùng này
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? ExpireAt { get; set; }

        /// <summary>
        /// Đã sử dụng voucher chưa
        /// </summary>
        [Column(TypeName = "boolean")]
        public bool IsUsed { get; set; } = false;

        /// <summary>
        /// Thời điểm sử dụng voucher (null nếu chưa dùng)
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? UsedAt { get; set; }

        /// <summary>
        /// FK đến đơn thanh toán đã sử dụng voucher (nếu có)
        /// </summary>
        public int? PaymentOrderId { get; set; }

        /// <summary>
        /// Đơn thanh toán đã sử dụng voucher
        /// </summary>
        [ForeignKey(nameof(PaymentOrderId))]
        public virtual PaymentOrder? PaymentOrder { get; set; }

        /// <summary>
        /// Thời gian nhận voucher
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
