using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    /// <summary>
    /// Giỏ hàng của người dùng — chứa danh sách khóa học và đề thi standalone chưa thanh toán
    /// </summary>
    public class EnrollmentVM
    {
        /// <summary>
        /// Tổng số item trong giỏ hàng (Courses + Exams)
        /// </summary>
        public int TotalItems { get; set; }

        /// <summary>
        /// Tổng tiền trước khi giảm giá (dùng PromotionPrice khi hợp lệ: có giá trị, Price &gt; 0 và PromotionPrice &lt; Price; ngược lại dùng Price)
        /// </summary>
        public decimal SubTotal { get; set; }

        /// <summary>
        /// Mã voucher đã áp dụng (null nếu không có)
        /// </summary>
        public string? VoucherCode { get; set; }

        /// <summary>
        /// Số tiền giảm giá từ voucher (0 nếu không có voucher)
        /// </summary>
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Tổng tiền sau khi giảm giá
        /// </summary>
        public decimal TotalAfterDiscount { get; set; }

        /// <summary>
        /// Lỗi áp dụng voucher, null khi voucher hợp lệ hoặc không được truyền.
        /// </summary>
        public VoucherErrorVM? VoucherError { get; set; }

        /// <summary>
        /// Danh sách khóa học trong giỏ hàng (Enrollment.Status = InActive)
        /// </summary>
        public List<EnrollmentCourseVM> Courses { get; set; } = new List<EnrollmentCourseVM>();

        /// <summary>
        /// Danh sách đề thi standalone trong giỏ hàng (ExamEnrollment.Status = InActive)
        /// </summary>
        public List<EnrollmentExamVM> Exams { get; set; } = new List<EnrollmentExamVM>();
    }

    /// <summary>
    /// Mã lỗi và thông điệp hiển thị khi voucher không khả dụng.
    /// </summary>
    public class VoucherErrorVM
    {
        /// <summary>Mã lỗi ổn định cho frontend.</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>Thông điệp lỗi đã localize.</summary>
        public string Message { get; set; } = string.Empty;
    }

    /// <summary>
    /// Thông tin khóa học trong giỏ hàng
    /// </summary>
    public class EnrollmentCourseVM
    {
        /// <summary>
        /// ID của khóa học
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Tên khóa học
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// URL hình ảnh thumbnail
        /// </summary>
        public string? ThumbnailUrl { get; set; }

        /// <summary>
        /// Giá gốc
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Giá khuyến mãi (null nếu không có)
        /// </summary>
        public decimal? PromotionPrice { get; set; }

        /// <summary>
        /// Giá thực tế phải thanh toán (PromotionPrice khi hợp lệ: có giá trị, Price &gt; 0 và PromotionPrice &lt; Price; ngược lại Price)
        /// </summary>
        public decimal FinalPrice { get; set; }

        /// <summary>
        /// Số lượng đề thi đi kèm khóa học
        /// </summary>
        public int TotalExams { get; set; }

        /// <summary>
        /// Thời gian thêm vào giỏ hàng
        /// </summary>
        public DateTime EnrolledAt { get; set; }

        /// <summary>
        /// Trạng thái ghi danh
        /// </summary>
        public GeneralStatus Status { get; set; }
    }

    /// <summary>
    /// Thông tin đề thi standalone trong giỏ hàng
    /// </summary>
    public class EnrollmentExamVM
    {
        /// <summary>
        /// ID của đề thi
        /// </summary>
        public int ExamId { get; set; }

        /// <summary>
        /// Tên đề thi
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// URL hình ảnh thumbnail
        /// </summary>
        public string? ThumbnailUrl { get; set; }

        /// <summary>
        /// Thời gian làm bài (phút)
        /// </summary>
        public int DurationMinutes { get; set; }

        /// <summary>
        /// Điểm tối đa cố định
        /// </summary>
        public decimal MaxScore => 10m;

        /// <summary>
        /// Số câu hỏi được rút cho mỗi lượt làm bài
        /// </summary>
        public int QuestionsPerAttempt { get; set; }

        /// <summary>
        /// Điểm đạt tối thiểu
        /// </summary>
        public decimal? PassingScore { get; set; }

        /// <summary>
        /// Giá gốc
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Giá khuyến mãi (null nếu không có)
        /// </summary>
        public decimal? PromotionPrice { get; set; }

        /// <summary>
        /// Giá thực tế phải thanh toán (PromotionPrice khi hợp lệ: có giá trị, Price &gt; 0 và PromotionPrice &lt; Price; ngược lại Price)
        /// </summary>
        public decimal FinalPrice { get; set; }

        /// <summary>
        /// Tổng số câu hỏi
        /// </summary>
        public int TotalQuestions { get; set; }

        /// <summary>
        /// Thời gian thêm vào giỏ hàng
        /// </summary>
        public DateTime EnrolledAt { get; set; }

        /// <summary>
        /// Trạng thái ghi danh
        /// </summary>
        public GeneralStatus Status { get; set; }
    }
}
