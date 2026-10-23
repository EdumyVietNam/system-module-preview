using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Cấu hình campaign dùng để cấp voucher hàng loạt.
    /// </summary>
    [Table("VoucherGrantCampaigns")]
    public class VoucherGrantCampaign : BaseEntity
    {
        /// <summary>
        /// FK đến voucher được cấp trong campaign.
        /// </summary>
        public int VoucherId { get; set; }

        /// <summary>
        /// Voucher được campaign sử dụng.
        /// </summary>
        [ForeignKey(nameof(VoucherId))]
        public virtual Voucher? Voucher { get; set; }

        /// <summary>
        /// Phiên bản schema của rules JSON.
        /// </summary>
        public int RulesVersion { get; set; } = 1;

        /// <summary>
        /// Điều kiện cấp voucher dạng JSONB đã được validate.
        /// </summary>
        [Column(TypeName = "jsonb")]
        public string Rules { get; set; } = "{}";

        /// <summary>
        /// Người cập nhật cấu hình campaign gần nhất.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// Các đợt cấp được tạo từ campaign này.
        /// </summary>
        [InverseProperty(nameof(VoucherGrantRun.Campaign))]
        public virtual ICollection<VoucherGrantRun> Runs { get; set; } = new List<VoucherGrantRun>();
    }
}
