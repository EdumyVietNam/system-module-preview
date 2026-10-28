using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>
    /// Quyền sử dụng một voucher được cấp cho một người dùng.
    /// Khóa ghép bảo đảm mỗi người dùng chỉ nhận một quyền cho mỗi voucher.
    /// </summary>
    [Table("UserVouchers")]
    public class UserVoucher
    {
        /// <summary>
        /// Khóa riêng của từng lần cấp voucher. Cho phép lưu nhiều lần cấp lại
        /// cho cùng một user và voucher mà vẫn giữ nguyên lịch sử cũ.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        /// <summary>
        /// FK đến người dùng nhận voucher.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng nhận voucher.
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// FK đến voucher đã phát cho người dùng.
        /// </summary>
        public int VoucherId { get; set; }

        /// <summary>
        /// Voucher được cấp.
        /// </summary>
        [ForeignKey(nameof(VoucherId))]
        public virtual Voucher? Voucher { get; set; }

        /// <summary>
        /// Thời điểm hết hạn riêng của quyền voucher này.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? ExpireAt { get; set; }

        /// <summary>
        /// Cho biết quyền đã được mirror sang trạng thái Consumed hay chưa.
        /// </summary>
        [Column(TypeName = "boolean")]
        public bool IsUsed { get; set; } = false;

        /// <summary>
        /// Thời điểm usage chuyển sang Consumed.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? UsedAt { get; set; }

        /// <summary>
        /// FK legacy đến đơn thanh toán đã consume quyền voucher.
        /// </summary>
        public int? PaymentOrderId { get; set; }

        /// <summary>
        /// Đơn thanh toán đã consume voucher.
        /// </summary>
        [ForeignKey(nameof(PaymentOrderId))]
        public virtual PaymentOrder? PaymentOrder { get; set; }

        /// <summary>
        /// Thời điểm quyền voucher được tạo.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Người tạo quyền voucher hoặc nguồn actor legacy nếu có.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string? GrantedBy { get; set; }

        /// <summary>
        /// Nguồn phát sinh quyền voucher.
        /// </summary>
        public VoucherGrantSource GrantSource { get; set; } = VoucherGrantSource.Legacy;

        /// <summary>
        /// Campaign đã tạo quyền voucher này, nếu được cấp theo đợt.
        /// </summary>
        public int? GrantCampaignId { get; set; }

        /// <summary>
        /// Đợt cấp voucher liên quan.
        /// </summary>
        [ForeignKey(nameof(GrantCampaignId))]
        public virtual VoucherGrantCampaign? GrantCampaign { get; set; }

        /// <summary>
        /// Thời điểm quyền bị thu hồi.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? RevokedAt { get; set; }

        /// <summary>
        /// Người thực hiện thu hồi quyền voucher.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string? RevokedBy { get; set; }

        /// <summary>
        /// Lý do thu hồi quyền voucher.
        /// </summary>
        [Column(TypeName = "text")]
        public string? RevokeReason { get; set; }

        /// <summary>
        /// Các lần reservation hoặc consume của quyền voucher.
        /// </summary>
        public virtual ICollection<VoucherUsage> Usages { get; set; } = new List<VoucherUsage>();
    }
}
