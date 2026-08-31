using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>
    /// Bảng ghi danh đề thi bán lẻ - lưu thông tin người dùng đã mua/đăng ký đề thi standalone
    /// <para>Chỉ dùng cho đề thi bán lẻ (không thuộc khóa học). Khóa học dùng bảng Enrollment.</para>
    /// ExamEnrollments
    /// </summary>
    [Table("ExamEnrollments")]
    public class ExamEnrollment
    {
        /// <summary>
        /// FK đến người dùng mua/đăng ký đề thi
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Người dùng mua/đăng ký
        /// </summary>
        [ForeignKey(nameof(UserId))]
        public virtual ApplicationUser? User { get; set; }

        /// <summary>
        /// FK đến đề thi được mua/đăng ký
        /// </summary>
        public int ExamId { get; set; }

        /// <summary>
        /// Đề thi được mua/đăng ký
        /// </summary>
        [ForeignKey(nameof(ExamId))]
        public virtual Exam? Exam { get; set; }

        /// <summary>
        /// Thời gian mua/đăng ký
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Trạng thái: Active = đã mua/đã kích hoạt, InActive = chưa kích hoạt
        /// </summary>
        public GeneralStatus Status { get; set; } = GeneralStatus.Active;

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
