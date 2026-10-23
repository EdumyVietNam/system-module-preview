using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Chương trình voucher dùng chung cho sản phẩm khóa học và đề thi bán lẻ.
    /// </summary>
    [Table("Vouchers")]
    public class Voucher : BaseEntity
    {
        /// <summary>
        /// FK đến danh mục thể hiện mục đích tạo voucher.
        /// </summary>
        public int VoucherTypeId { get; set; }

        /// <summary>
        /// Danh mục mục đích tạo voucher.
        /// </summary>
        [ForeignKey(nameof(VoucherTypeId))]
        public virtual CAT_VoucherType? VoucherType { get; set; }

        /// <summary>
        /// Loại giảm giá: 0 là phần trăm và 1 là số tiền cố định.
        /// </summary>
        public int DiscountType { get; set; } = 0;

        /// <summary>
        /// Giá trị giảm giá theo loại giảm giá đã chọn.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; } = 0;

        /// <summary>
        /// Mô tả điều kiện legacy để hiển thị hoặc đối soát.
        /// Không được thực thi như mã điều kiện.
        /// </summary>
        [Column(TypeName = "text")]
        public string? Condition { get; set; }

        /// <summary>
        /// Số lượt thanh toán thành công tối đa.
        /// Giá trị 0 nghĩa là không giới hạn.
        /// </summary>
        public int MaxUsage { get; set; } = 0;

        /// <summary>
        /// Số lượt đã chuyển sang trạng thái Consumed.
        /// </summary>
        public int CurrentUsage { get; set; } = 0;

        /// <summary>
        /// Thời điểm bắt đầu áp dụng voucher.
        /// Giá trị null nghĩa là không giới hạn cận dưới.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Thời điểm kết thúc áp dụng voucher.
        /// Giá trị null nghĩa là không giới hạn cận trên.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? EndDate { get; set; }

        /// <summary>
        /// Giá trị đơn hàng tối thiểu trước khi áp dụng voucher.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal MinOrderAmount { get; set; } = 0;

        /// <summary>
        /// Mức giảm tối đa đối với voucher phần trăm.
        /// Giá trị null nghĩa là không đặt trần giảm.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MaxDiscountAmount { get; set; }

        /// <summary>
        /// Số lượt đang được giữ bởi các đơn chưa thanh toán.
        /// </summary>
        public int ReservedUsage { get; set; } = 0;

        /// <summary>
        /// Danh sách quyền voucher đã cấp cho người dùng.
        /// </summary>
        [InverseProperty(nameof(UserVoucher.Voucher))]
        public virtual ICollection<UserVoucher> UserVouchers { get; set; } = new List<UserVoucher>();

        /// <summary>
        /// Các campaign dùng voucher này để cấp hàng loạt.
        /// </summary>
        [InverseProperty(nameof(VoucherGrantCampaign.Voucher))]
        public virtual ICollection<VoucherGrantCampaign> GrantCampaigns { get; set; } = new List<VoucherGrantCampaign>();

        /// <summary>
        /// Các lượt sử dụng voucher được ghi trong ledger.
        /// </summary>
        public virtual ICollection<VoucherUsage> Usages { get; set; } = new List<VoucherUsage>();
    }
}
