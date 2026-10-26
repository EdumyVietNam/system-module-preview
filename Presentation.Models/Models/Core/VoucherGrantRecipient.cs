using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>
    /// Snapshot một người nhận và evidence dùng để giải thích kết quả cấp voucher.
    /// </summary>
    [Table("VoucherGrantRecipients")]
    public class VoucherGrantRecipient
    {
        /// <summary>
        /// FK đến đợt cấp voucher.
        /// </summary>
        public int RunId { get; set; }

        /// <summary>
        /// Đợt cấp chứa recipient này.
        /// </summary>
        [ForeignKey(nameof(RunId))]
        public virtual VoucherGrantRun? Run { get; set; }

        /// <summary>
        /// FK đến người dùng trong snapshot.
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng được đánh giá trong snapshot.
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// Số khóa học đã ghi danh Active tại snapshot.
        /// </summary>
        public int EnrolledCourses { get; set; }

        /// <summary>
        /// Số đề thi đã ghi danh Active tại snapshot.
        /// </summary>
        public int EnrolledExams { get; set; }

        /// <summary>
        /// Tổng số sản phẩm đã ghi danh tại snapshot.
        /// </summary>
        public int EnrolledProductsTotal { get; set; }

        /// <summary>
        /// Số chứng chỉ Active đã phát hành tại snapshot.
        /// </summary>
        public int CertificateCount { get; set; }

        /// <summary>
        /// Tổng tiền các đơn Paid trong phạm vi rule tại snapshot.
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidAmount { get; set; }

        /// <summary>
        /// Số khóa học Published của instructor tại snapshot.
        /// </summary>
        public int PublishedCourses { get; set; }

        /// <summary>
        /// Số đề thi Published của instructor tại snapshot.
        /// </summary>
        public int PublishedExams { get; set; }

        /// <summary>
        /// Tổng số sản phẩm Published của instructor tại snapshot.
        /// </summary>
        public int PublishedProductsTotal { get; set; }

        /// <summary>
        /// Kết quả xử lý recipient.
        /// </summary>
        public VoucherGrantRecipientStatus Status { get; set; } = VoucherGrantRecipientStatus.Pending;

        /// <summary>
        /// Mã giải thích kết quả xử lý.
        /// </summary>
        [Column(TypeName = "varchar(100)")]
        public string? ReasonCode { get; set; }

        /// <summary>
        /// Số lần worker đã thử xử lý recipient.
        /// </summary>
        public int AttemptCount { get; set; }

        /// <summary>
        /// Thời điểm được phép thử lại nếu lỗi tạm thời.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? NextAttemptAt { get; set; }

        /// <summary>
        /// Thời điểm quyền được tạo thành công.
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? GrantedAt { get; set; }
    }
}
