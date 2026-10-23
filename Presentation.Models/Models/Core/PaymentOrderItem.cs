using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>
    /// Snapshot chi tiết sản phẩm được chốt tại thời điểm tạo đơn thanh toán.
    /// </summary>
    [Table("PaymentOrderItems")]
    public class PaymentOrderItem
    {
        /// <summary>
        /// FK đến đơn thanh toán.
        /// </summary>
        public int PaymentOrderId { get; set; }

        /// <summary>
        /// Đơn thanh toán chứa item.
        /// </summary>
        [ForeignKey(nameof(PaymentOrderId))]
        public virtual PaymentOrder? PaymentOrder { get; set; }

        /// <summary>
        /// Loại sản phẩm được mua.
        /// </summary>
        public OrderItemType ItemType { get; set; }

        /// <summary>
        /// ID sản phẩm được mua.
        /// </summary>
        public int ItemId { get; set; }

        /// <summary>
        /// Tên sản phẩm tại thời điểm tạo đơn.
        /// </summary>
        [Column(TypeName = "text")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Giá sản phẩm trước voucher.
        /// Giá trị null với dữ liệu lịch sử chưa có snapshot.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? UnitPrice { get; set; }

        /// <summary>
        /// Phần discount được phân bổ cho item.
        /// Giá trị null với dữ liệu lịch sử chưa có snapshot.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountAmount { get; set; }

        /// <summary>
        /// Giá ròng của item sau khi phân bổ discount.
        /// Giá trị null với dữ liệu lịch sử chưa có snapshot.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? NetAmount { get; set; }

        /// <summary>
        /// ID instructor tại thời điểm bán sản phẩm.
        /// Giá trị null với dữ liệu lịch sử chưa có snapshot.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string? CreatorIdSnapshot { get; set; }
    }
}
