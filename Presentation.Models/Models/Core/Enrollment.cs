using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>
    /// Bảng ghi danh - lưu thông tin người dùng đăng ký/ghi danh vào khóa học
    /// <para>Bao gồm trạng thái active/inactive (ví dụ: giỏ hàng khi chưa active)</para>
    /// Enrollments
    /// </summary>
    [Table("Enrollments")]
    public class Enrollment
    {
        /// <summary>
        /// FK đến người dùng đăng ký khóa học
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng đăng ký
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// FK đến khóa học được đăng ký
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Khóa học được đăng ký
        /// </summary>
        [ForeignKey(nameof(CourseId))]
        public virtual Course? Course { get; set; }

        /// <summary>
        /// Thời gian đăng ký/ghi danh
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Thời gian hoàn thành khóa học (null nếu chưa hoàn thành)
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? CompletedAt { get; set; }

        /// <summary>
        /// Tiến độ học tập (0.00 - 100.00%)
        /// </summary>
        [Column(TypeName = "decimal(5,2)")]
        public decimal Progress { get; set; } = 0;

        /// <summary>
        /// Trạng thái: Active = đã đăng ký, InActive = trong giỏ hàng/chưa kích hoạt
        /// </summary>
        public GeneralStatus Status { get; set; } = GeneralStatus.Active;

        /// <summary>
        /// Đã cấp chứng chỉ cho enrollment này chưa
        /// </summary>
        [Column(TypeName = "boolean")]
        public bool IsCertificateIssued { get; set; } = false;

        /// <summary>
        /// FK đến đơn thanh toán chứa ghi danh này (null khi chưa thuộc đơn thanh toán nào)
        /// </summary>
        public int? PaymentOrderId { get; set; }

        /// <summary>
        /// Đơn thanh toán chứa ghi danh này
        /// </summary>
        [ForeignKey(nameof(PaymentOrderId))]
        public virtual PaymentOrder? PaymentOrder { get; set; }
    }
}
