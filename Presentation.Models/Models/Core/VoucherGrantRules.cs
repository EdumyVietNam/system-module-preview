using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Bộ điều kiện typed dùng để chọn người nhận voucher theo campaign.
    /// </summary>
    [Table("VoucherGrantRules")]
    public class VoucherGrantRules : BaseEntity
    {
        /// <summary>
        /// Khóa ngoại đến campaign sở hữu bộ điều kiện.
        /// </summary>
        public int CampaignId { get; set; }

        /// <summary>
        /// Campaign sở hữu bộ điều kiện.
        /// </summary>
        [ForeignKey(nameof(CampaignId))]
        public virtual VoucherGrantCampaign? Campaign { get; set; }

        /// <summary>
        /// Phiên bản cấu trúc điều kiện được lưu trữ.
        /// </summary>
        public int RulesVersion { get; set; } = 1;

        /// <summary>
        /// Cận dưới thời điểm tạo tài khoản theo UTC, thuộc khoảng bao gồm.
        /// </summary>
        public DateTime? RegisteredFromUtc { get; set; }

        /// <summary>
        /// Cận trên thời điểm tạo tài khoản theo UTC, thuộc khoảng loại trừ.
        /// </summary>
        public DateTime? RegisteredToUtc { get; set; }

        /// <summary>
        /// Khoảng số khóa học đã ghi danh Active.
        /// </summary>
        public VoucherGrantRange? EnrolledCourses { get; set; }

        /// <summary>
        /// Khoảng số đề thi đã ghi danh Active.
        /// </summary>
        public VoucherGrantRange? EnrolledExams { get; set; }

        /// <summary>
        /// Khoảng tổng số khóa học và đề thi đã ghi danh Active.
        /// </summary>
        public VoucherGrantRange? EnrolledProductsTotal { get; set; }

        /// <summary>
        /// Khoảng số chứng chỉ Active đã phát hành.
        /// </summary>
        public VoucherGrantRange? CertificateCount { get; set; }

        /// <summary>
        /// Điều kiện tổng tiền các đơn Paid theo snapshot.
        /// </summary>
        public VoucherGrantPaidAmountRule? PaidAmount { get; set; }

        /// <summary>
        /// Khoảng số khóa học Published của instructor.
        /// </summary>
        public VoucherGrantRange? PublishedCourses { get; set; }

        /// <summary>
        /// Khoảng số đề thi Published của instructor.
        /// </summary>
        public VoucherGrantRange? PublishedExams { get; set; }

        /// <summary>
        /// Khoảng tổng số sản phẩm Published của instructor.
        /// </summary>
        public VoucherGrantRange? PublishedProductsTotal { get; set; }
    }

    /// <summary>
    /// Khoảng số nguyên không âm dùng trong điều kiện cấp voucher.
    /// </summary>
    public class VoucherGrantRange
    {
        /// <summary>
        /// Giá trị nhỏ nhất được chấp nhận, bao gồm cận.
        /// </summary>
        public int? Min { get; set; }

        /// <summary>
        /// Giá trị lớn nhất được chấp nhận, bao gồm cận.
        /// </summary>
        public int? Max { get; set; }
    }

    /// <summary>
    /// Điều kiện tổng tiền Paid và khoảng thời gian giao dịch.
    /// </summary>
    public class VoucherGrantPaidAmountRule
    {
        /// <summary>
        /// Giá trị tiền nhỏ nhất được chấp nhận.
        /// </summary>
        public decimal? Min { get; set; }

        /// <summary>
        /// Giá trị tiền lớn nhất được chấp nhận.
        /// </summary>
        public decimal? Max { get; set; }

        /// <summary>
        /// Cận dưới thời gian Paid theo UTC, thuộc khoảng bao gồm.
        /// </summary>
        public DateTime? PaidFromUtc { get; set; }

        /// <summary>
        /// Cận trên thời gian Paid theo UTC, thuộc khoảng loại trừ.
        /// </summary>
        public DateTime? PaidToUtc { get; set; }
    }
}
