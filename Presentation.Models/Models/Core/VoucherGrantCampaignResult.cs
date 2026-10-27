using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>
    /// Kết quả cấp voucher cho một user trong một campaign cụ thể.
    /// </summary>
    [Table("VoucherGrantCampaignResults")]
    public class VoucherGrantCampaignResult
    {
        /// <summary>
        /// Campaign/đợt cấp voucher.
        /// </summary>
        public int CampaignId { get; set; }

        [ForeignKey(nameof(CampaignId))]
        public virtual VoucherGrantCampaign? Campaign { get; set; }

        /// <summary>
        /// User được đánh giá trong đợt cấp.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// Kết quả cuối cùng của user trong đợt.
        /// </summary>
        public VoucherGrantCampaignResultStatus Status { get; set; } = VoucherGrantCampaignResultStatus.Pending;

        /// <summary>
        /// Mã lý do nghiệp vụ hoặc mã lỗi khi user không được cấp.
        /// </summary>
        [Column(TypeName = "varchar(100)")]
        public string? ReasonCode { get; set; }

        /// <summary>
        /// Thời điểm xử lý kết quả.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? ProcessedAt { get; set; }

        /// <summary>
        /// Thời điểm tạo quyền voucher thành công.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? GrantedAt { get; set; }
    }
}
