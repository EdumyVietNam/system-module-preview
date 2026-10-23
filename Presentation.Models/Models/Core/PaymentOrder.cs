using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Đơn thanh toán - được tạo khi người dùng nhấn thanh toán giỏ hàng.
    /// <para>Code (PaymentCode) được nhúng vào nội dung QR VietQR để SePay bóc tách khi webhook đến.</para>
    /// <para>Khi thanh toán thành công, các row Enrollment/ExamEnrollment có PaymentOrderId trỏ về đơn sẽ được set Status = Active.</para>
    /// PaymentOrders
    /// </summary>
    [Table("PaymentOrders")]
    public class PaymentOrder : BaseEntity
    {
        /// <summary>
        /// FK đến người dùng tạo đơn thanh toán
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng tạo đơn thanh toán
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// Tổng tiền trước giảm giá (VNĐ)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; } = 0;

        /// <summary>
        /// Số tiền được giảm (VNĐ)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0;

        /// <summary>
        /// Tổng tiền phải thanh toán (VNĐ)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; } = 0;

        /// <summary>
        /// FK đến voucher áp dụng cho đơn (nếu có)
        /// </summary>
        public int? VoucherId { get; set; }

        /// <summary>
        /// Mã voucher tại thời điểm tạo đơn.
        /// Giá trị null với đơn cũ hoặc đơn không dùng voucher.
        /// </summary>
        [Column(TypeName = "varchar(100)")]
        public string? VoucherCodeSnapshot { get; set; }

        /// <summary>
        /// Voucher áp dụng cho đơn
        /// </summary>
        [ForeignKey(nameof(VoucherId))]
        public virtual Voucher? Voucher { get; set; }

        /// <summary>
        /// Trạng thái đơn thanh toán
        /// </summary>
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;

        /// <summary>
        /// Cho biết mọi sản phẩm trong đơn đã được snapshot khi tạo đơn.
        /// </summary>
        public bool ItemsComplete { get; set; }

        /// <summary>
        /// Khóa idempotency do client dùng để retry tạo đơn.
        /// </summary>
        public Guid? RequestId { get; set; }

        /// <summary>
        /// Dấu vân tay selection và voucher của request tạo đơn.
        /// </summary>
        [Column(TypeName = "varchar(128)")]
        public string? RequestFingerprint { get; set; }

        /// <summary>
        /// Số tài khoản nhận tiền (tham số acc trong QR VietQR)
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? AccountNumber { get; set; }

        /// <summary>
        /// Tên ngân hàng (tham số bank trong QR VietQR)
        /// </summary>
        [Column(TypeName = "varchar(50)")]
        public string? BankName { get; set; }

        /// <summary>
        /// URL ảnh QR VietQR động
        /// </summary>
        [Column(TypeName = "varchar(1000)")]
        public string? QrUrl { get; set; }

        /// <summary>
        /// Thời gian hết hạn đơn/QR (null = không hết hạn)
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? ExpiredAt { get; set; }

        /// <summary>
        /// Thời gian thanh toán thành công (null nếu chưa thanh toán)
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? PaidAt { get; set; }

        /// <summary>
        /// Thời gian hủy đơn (null nếu chưa hủy)
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? CancelledAt { get; set; }

        /// <summary>
        /// Danh sách giao dịch webhook liên quan đến đơn
        /// </summary>
        [InverseProperty(nameof(PaymentTransaction.PaymentOrder))]
        public virtual ICollection<PaymentTransaction> Transactions { get; set; } = new List<PaymentTransaction>();

        /// <summary>
        /// Các sản phẩm được snapshot trong đơn thanh toán.
        /// </summary>
        public virtual ICollection<PaymentOrderItem> Items { get; set; } = new List<PaymentOrderItem>();

        /// <summary>
        /// Các usage voucher gắn với đơn thanh toán này.
        /// </summary>
        public virtual ICollection<VoucherUsage> VoucherUsages { get; set; } = new List<VoucherUsage>();

        /// <summary>
        /// Danh sách ghi danh khóa học thuộc đơn thanh toán
        /// </summary>
        [InverseProperty(nameof(Enrollment.PaymentOrder))]
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        /// <summary>
        /// Danh sách ghi danh đề thi thuộc đơn thanh toán
        /// </summary>
        [InverseProperty(nameof(ExamEnrollment.PaymentOrder))]
        public virtual ICollection<ExamEnrollment> ExamEnrollments { get; set; } = new List<ExamEnrollment>();
    }
}
