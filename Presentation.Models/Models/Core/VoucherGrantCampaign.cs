using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Một đợt cấp voucher cụ thể do admin/maintainer khởi tạo.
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
        /// Trạng thái nghiệp vụ của đợt: Draft là khởi tạo, Published là đã hoàn thành.
        /// </summary>
        public BusinessStatus BusinessStatus { get; set; } = BusinessStatus.Draft;

        /// <summary>
        /// Người cập nhật đợt cấp gần nhất.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string? UpdatedBy { get; set; }

        /// <summary>
        /// Bộ điều kiện cấp voucher duy nhất của campaign.
        /// </summary>
        public virtual VoucherGrantRules? Rules { get; set; }

        /// <summary>
        /// Kết quả xử lý theo từng user trong đợt.
        /// </summary>
        public virtual ICollection<VoucherGrantCampaignResult> Results { get; set; } = new List<VoucherGrantCampaignResult>();

        /// <summary>
        /// Các quyền voucher được tạo bởi đợt này.
        /// </summary>
        [InverseProperty(nameof(UserVoucher.GrantCampaign))]
        public virtual ICollection<UserVoucher> UserVouchers { get; set; } = new List<UserVoucher>();
    }
}
