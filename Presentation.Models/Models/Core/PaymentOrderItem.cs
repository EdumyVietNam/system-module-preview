using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>Immutable product details captured when a payment order is created.</summary>
    [Table("PaymentOrderItems")]
    public class PaymentOrderItem
    {
        public int PaymentOrderId { get; set; }

        [ForeignKey(nameof(PaymentOrderId))]
        public virtual PaymentOrder? PaymentOrder { get; set; }

        public OrderItemType ItemType { get; set; }
        public int ItemId { get; set; }

        [Column(TypeName = "text")]
        public string Title { get; set; } = string.Empty;

        /// <summary>Giá sản phẩm đã tính vào đơn trước voucher; null với dữ liệu cũ.</summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? UnitPrice { get; set; }
    }
}
