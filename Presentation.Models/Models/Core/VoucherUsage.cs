using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>
    /// Ledger bất biến tương đối cho một lần giữ, consume hoặc release voucher.
    /// </summary>
    [Table("VoucherUsages")]
    public class VoucherUsage
    {
        /// <summary>
        /// Khóa chính tự tăng của usage ledger.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        /// <summary>
        /// FK đến người dùng sở hữu quyền voucher.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// FK đến voucher được sử dụng.
        /// </summary>
        public int VoucherId { get; set; }

        /// <summary>
        /// Grant cụ thể đã tạo ra lượt sử dụng này.
        /// </summary>
        public long? UserVoucherId { get; set; }

        /// <summary>
        /// Voucher được sử dụng trong usage ledger.
        /// </summary>
        [ForeignKey(nameof(VoucherId))]
        public virtual Voucher? Voucher { get; set; }

        /// <summary>
        /// Quyền voucher liên kết theo khóa ghép UserId và VoucherId.
        /// </summary>
        public virtual UserVoucher? UserVoucher { get; set; }

        /// <summary>
        /// FK đến đơn thanh toán giữ hoặc consume voucher.
        /// </summary>
        public int PaymentOrderId { get; set; }

        /// <summary>
        /// Đơn thanh toán liên quan đến usage.
        /// </summary>
        [ForeignKey(nameof(PaymentOrderId))]
        public virtual PaymentOrder? PaymentOrder { get; set; }

        /// <summary>
        /// Số tiền giảm đã snapshot cho usage.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Trạng thái hiện tại của usage ledger.
        /// </summary>
        public VoucherUsageStatus Status { get; set; } = VoucherUsageStatus.Reserved;

        /// <summary>
        /// Thời điểm tạo reservation.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime ReservedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Thời điểm reservation không còn hiệu lực.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? ReservedUntil { get; set; }

        /// <summary>
        /// Thời điểm usage được consume khi Paid.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? ConsumedAt { get; set; }

        /// <summary>
        /// Thời điểm reservation được release.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? ReleasedAt { get; set; }

        /// <summary>
        /// Lý do release reservation.
        /// </summary>
        [Column(TypeName = "text")]
        public string? ReleaseReason { get; set; }
    }
}
