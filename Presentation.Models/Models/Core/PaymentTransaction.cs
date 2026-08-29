using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Nhật ký giao dịch thanh toán - ghi lại toàn bộ webhook từ SePay.
    /// <para>GatewayTransactionId (SePay id) là duy nhất để chống xử lý trùng khi SePay gửi lại.</para>
    /// PaymentTransactions
    /// </summary>
    [Table("PaymentTransactions")]
    public class PaymentTransaction : BaseEntity
    {
        /// <summary>
        /// FK đến đơn thanh toán (null nếu chưa match được đơn)
        /// </summary>
        public int? PaymentOrderId { get; set; }

        /// <summary>
        /// Đơn thanh toán liên quan
        /// </summary>
        [ForeignKey(nameof(PaymentOrderId))]
        public virtual PaymentOrder? PaymentOrder { get; set; }

        /// <summary>
        /// ID giao dịch bên SePay (duy nhất, dùng để chống trùng webhook)
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string GatewayTransactionId { get; set; } = string.Empty;

        /// <summary>
        /// Tên ngân hàng của giao dịch (vd Vietcombank)
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? Gateway { get; set; }

        /// <summary>
        /// Số tài khoản nhận tiền
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? AccountNumber { get; set; }

        /// <summary>
        /// Số tài khoản ảo (VA) nếu có
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? SubAccount { get; set; }

        /// <summary>
        /// Mã thanh toán SePay bóc tách được (chứa PaymentCode của đơn)
        /// </summary>
        [Column(TypeName = "varchar(100)")]
        public string? PaymentCode { get; set; }

        /// <summary>
        /// Nội dung chuyển khoản gốc từ ngân hàng
        /// </summary>
        [Column(TypeName = "varchar(500)")]
        public string? Content { get; set; }

        /// <summary>
        /// Loại giao dịch: "in" (nhận tiền) hoặc "out" (chuyển tiền)
        /// </summary>
        [Column(TypeName = "varchar(10)")]
        public string? TransferType { get; set; }

        /// <summary>
        /// Số tiền chuyển khoản (VNĐ)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TransferAmount { get; set; } = 0;

        /// <summary>
        /// Mã tham chiếu từ ngân hàng
        /// </summary>
        [Column(TypeName = "varchar(100)")]
        public string? ReferenceCode { get; set; }

        /// <summary>
        /// Thời điểm giao dịch bên ngân hàng
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? TransactionDate { get; set; }

        /// <summary>
        /// Toàn bộ payload JSON của webhook (phục vụ audit)
        /// </summary>
        [Column(TypeName = "text")]
        public string? RawPayload { get; set; }

        /// <summary>
        /// Trạng thái xử lý giao dịch
        /// </summary>
        public TransactionProcessStatus ProcessStatus { get; set; } = TransactionProcessStatus.Pending;

        /// <summary>
        /// Thời điểm xử lý giao dịch (null nếu chưa xử lý)
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? ProcessedAt { get; set; }
    }
}