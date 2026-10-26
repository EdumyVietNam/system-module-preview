using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>
    /// Một lần chạy cấp voucher được lưu bền vững để worker có thể tiếp tục sau restart.
    /// </summary>
    [Table("VoucherGrantRuns")]
    public class VoucherGrantRun
    {
        /// <summary>
        /// Khóa chính tự tăng của đợt cấp.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// FK đến campaign tạo đợt cấp.
        /// </summary>
        public int CampaignId { get; set; }

        /// <summary>
        /// Campaign tạo đợt cấp.
        /// </summary>
        [ForeignKey(nameof(CampaignId))]
        public virtual VoucherGrantCampaign? Campaign { get; set; }

        /// <summary>
        /// Khóa idempotency do client quản trị cung cấp.
        /// </summary>
        public Guid RequestId { get; set; }

        /// <summary>
        /// Dấu vân tay payload dùng để phát hiện retry khác nội dung.
        /// </summary>
        [Column(TypeName = "varchar(128)")]
        public string RequestFingerprint { get; set; } = string.Empty;

        /// <summary>
        /// Bản snapshot rules bất biến của đợt cấp.
        /// </summary>
        [Column(TypeName = "jsonb")]
        public string RulesSnapshot { get; set; } = "{}";

        /// <summary>
        /// Phiên bản rules được dùng khi tạo snapshot.
        /// </summary>
        public int RulesVersion { get; set; } = 1;

        /// <summary>
        /// Người yêu cầu tạo đợt cấp.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string RequestedBy { get; set; } = string.Empty;

        /// <summary>
        /// Thời điểm người quản trị yêu cầu tạo đợt.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Thời điểm tập recipient và evidence được chốt.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? SnapshotAt { get; set; }

        /// <summary>
        /// Trạng thái lifecycle của đợt cấp.
        /// </summary>
        public VoucherGrantRunStatus Status { get; set; } = VoucherGrantRunStatus.Pending;

        /// <summary>
        /// Tổng số recipient trong snapshot.
        /// </summary>
        public int TotalRecipients { get; set; }

        /// <summary>
        /// Số recipient đã tạo quyền mới.
        /// </summary>
        public int GrantedCount { get; set; }

        /// <summary>
        /// Số recipient đã có quyền từ trước.
        /// </summary>
        public int AlreadyGrantedCount { get; set; }

        /// <summary>
        /// Số recipient bị bỏ qua vì lỗi nghiệp vụ hoặc thay đổi an toàn.
        /// </summary>
        public int SkippedCount { get; set; }

        /// <summary>
        /// Số recipient kết thúc ở trạng thái Failed.
        /// </summary>
        public int FailedCount { get; set; }

        /// <summary>
        /// Token fencing của worker đang giữ lease.
        /// </summary>
        public Guid? LeaseToken { get; set; }

        /// <summary>
        /// Thời điểm lease hiện tại hết hạn.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? LeaseUntil { get; set; }

        /// <summary>
        /// Lỗi cuối cùng của worker.
        /// </summary>
        [Column(TypeName = "text")]
        public string? LastError { get; set; }

        /// <summary>
        /// Thời điểm worker bắt đầu xử lý.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? StartedAt { get; set; }

        /// <summary>
        /// Thời điểm đợt kết thúc.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? FinishedAt { get; set; }

        /// <summary>
        /// Thời điểm có yêu cầu hủy đợt.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? CancellationRequestedAt { get; set; }

        /// <summary>
        /// Kết quả xử lý từng recipient trong đợt.
        /// </summary>
        [InverseProperty(nameof(VoucherGrantRecipient.Run))]
        public virtual ICollection<VoucherGrantRecipient> Recipients { get; set; } = new List<VoucherGrantRecipient>();
    }
}
