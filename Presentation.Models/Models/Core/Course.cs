using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models
{
    /// <summary>
    /// Khóa học trên hệ thống
    /// <para>Mỗi khóa học thuộc về một hình thức khóa học (CourseType), một tác giả (User),</para>
    /// <para>có thể gắn thẻ tag và danh mục môn học</para>
    /// Courses
    /// </summary>
    [Table("Courses")]
    public class Course : BaseEntity
    {
        /// <summary>
        /// Tiêu đề khóa học
        /// </summary>
        [Column(TypeName = "varchar(255)")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Giá khóa học (VNĐ)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; } = 0;

        public decimal? PromotionPrice { get; set; }

        /// <summary>
        /// Khóa học có cấp chứng chỉ hay không.
        /// </summary>
        public bool HasCertificate { get; set; } = false;

        /// <summary>
        /// Khóa học có bài kiểm tra tự luận hay không; null khi chưa xác định.
        /// </summary>
        public bool? HasEssay { get; set; } = false;

        /// <summary>
        /// URL ảnh thumbnail đại diện khóa học
        /// </summary>
        [Column(TypeName = "varchar(500)")]
        public string? ThumbnailUrl { get; set; }

        /// <summary>
        /// FK đến danh mục hình thức khóa học (trực tuyến, 1-1, ...)
        /// </summary>
        public int CourseTypeId { get; set; }

        /// <summary>
        /// Hình thức khóa học
        /// </summary>
        [ForeignKey(nameof(CourseTypeId))]
        public virtual CAT_CourseType? CourseType { get; set; }

        /// <summary>
        /// FK đến người dùng là tác giả khóa học
        /// </summary>
        [Column(TypeName = "varchar(36)")]
        public string CreatorId { get; set; } = string.Empty;

        /// <summary>
        /// Tác giả khóa học
        /// </summary>
        [ForeignKey(nameof(CreatorId))]
        public virtual ApplicationUser? Creator { get; set; }

        /// <summary>
        /// FK đến danh mục thẻ tag (có thể null)
        /// </summary>
        public int? TagId { get; set; }

        /// <summary>
        /// Thẻ tag của khóa học
        /// </summary>
        [ForeignKey(nameof(TagId))]
        public virtual CAT_Tag? Tag { get; set; }

        /// <summary>
        /// FK đến danh mục môn học (có thể null)
        /// </summary>
        public int? SubjectCategoryId { get; set; }

        /// <summary>
        /// Danh mục môn học của khóa học
        /// </summary>
        [ForeignKey(nameof(SubjectCategoryId))]
        public virtual CAT_SubjectCategory? SubjectCategory { get; set; }

        /// <summary>
        /// Trạng thái xuất bản: Draft = nháp, Published = đã xuất bản, Archived = đã lưu trữ
        /// </summary>
        public BusinessStatus BusinessStatus { get; set; } = BusinessStatus.Draft;

        /// <summary>Thời điểm giảng viên gửi khóa học để quản trị viên duyệt.</summary>
        public DateTime? SubmittedAt { get; set; }

        /// <summary>Thời điểm quản trị viên hoàn tất lần duyệt gần nhất.</summary>
        public DateTime? ReviewedAt { get; set; }

        /// <summary>UserId của quản trị viên thực hiện lần duyệt gần nhất.</summary>
        [Column(TypeName = "varchar(36)")]
        public string? ReviewedBy { get; set; }

        /// <summary>Phản hồi của quản trị viên khi từ chối khóa học.</summary>
        [Column(TypeName = "varchar(2000)")]
        public string? ReviewNote { get; set; }

        /// <summary>
        /// Danh sách đề thi thuộc khóa học
        /// </summary>
        [InverseProperty(nameof(Exam.Course))]
        public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();

        /// <summary>
        /// Danh sách đăng ký/ghi danh của người dùng vào khóa học
        /// </summary>
        [InverseProperty(nameof(Enrollment.Course))]
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        /// <summary>
        /// Danh sách chương của khóa học
        /// </summary>
        [InverseProperty(nameof(CourseSection.Course))]
        public virtual ICollection<CourseSection> Sections { get; set; } = new List<CourseSection>();

        /// <summary>
        /// Danh sách bình luận đánh giá khóa học
        /// </summary>
        [InverseProperty(nameof(CourseComment.Course))]
        public virtual ICollection<CourseComment> Comments { get; set; } = new List<CourseComment>();

        /// <summary>
        /// Danh sách chứng chỉ cấp cho khóa học này
        /// </summary>
        [InverseProperty(nameof(Certificate.Course))]
        public virtual ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();

        /// <summary>
        /// Danh sách phòng chat Q&A trong khóa học
        /// </summary>
        [InverseProperty(nameof(Conversation.Course))]
        public virtual ICollection<Conversation> Conversations { get; set; }
            = new List<Conversation>();
    }
}
