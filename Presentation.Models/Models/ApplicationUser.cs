using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;

namespace Presentation.Models
{
    /// <summary>
    /// Người dùng hệ thống, kế thừa ASP.NET IdentityUser
    /// AspNetUsers
    /// </summary>
    [Index(nameof(GoogleId), IsUnique = true)]
    [Index(nameof(CreatedAt))]
    public class ApplicationUser : IdentityUser
    {
        /// <summary>
        /// Họ và tên đầy đủ
        /// </summary>
        public string FullName { get; set; } = "Guest";

        /// <summary>
        /// Mô tả người dùng
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// URL ảnh đại diện
        /// </summary>
        public string? AvatarUrl { get; set; }

        /// <summary>
        /// Ngày sinh
        /// </summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// Giới tính
        /// </summary>
        public Gender? Gender { get; set; }

        /// <summary>
        /// Địa chỉ
        /// </summary>
        public string? Address { get; set; }

        /// <summary>
        /// Google ID (duy nhất) dùng cho đăng nhập Google
        /// </summary>
        public string? GoogleId { get; set; }

        /// <summary>
        /// Thời gian đăng nhập gần nhất
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? LastLoginAt { get; set; }

        /// <summary>
        /// Thời gian tạo tài khoản
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Thời gian cập nhật gần nhất
        /// </summary>
        [Column(TypeName = "timestamp with time zone")]
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Trạng thái tài khoản: Deleted = -1, InActive = 0, Active = 1
        /// </summary>
        public GeneralStatus Status { get; set; } = GeneralStatus.Active;

        /// <summary>
        /// Danh sách token của người dùng (quên mật khẩu, xác thực email)
        /// </summary>
        [InverseProperty("User")]
        public virtual ICollection<UserActionToken> ListUserActionToken { get; set; }
            = new List<UserActionToken>();
        /// <summary>
        /// FK đến Danh mục địa bàn hành chính (Nên trỏ đến ID cấp Xã/Phường sâu nhất)
        /// </summary>
        public int? ProvinceId { get; set; }

        [ForeignKey(nameof(ProvinceId))]
        public virtual CAT_Province? Province { get; set; }

        /// <summary>
        /// FK đến Danh mục ngành nghề
        /// </summary>
        public int? OccupationId { get; set; }

        [ForeignKey(nameof(OccupationId))]
        public virtual CAT_Occupation? Occupation { get; set; }

        /// <summary>
        /// FK đến Danh mục trình độ học vấn
        /// </summary>
        public int? LevelId { get; set; }

        [ForeignKey(nameof(LevelId))]
        public virtual CAT_Level? Level { get; set; }

        /// <summary>Danh sách khóa học do người dùng tạo (vai trò giảng viên/tác giả)</summary>
        [InverseProperty(nameof(Course.Creator))]
        public virtual ICollection<Course> CreatedCourses { get; set; } = new List<Course>();

        /// <summary>Danh sách đề thi do người dùng tạo</summary>
        [InverseProperty(nameof(Exam.Creator))]
        public virtual ICollection<Exam> CreatedExams { get; set; } = new List<Exam>();

        /// <summary>Danh sách câu hỏi do người dùng tạo</summary>
        [InverseProperty(nameof(Question.Creator))]
        public virtual ICollection<Question> CreatedQuestions { get; set; } = new List<Question>();

        /// <summary>Danh sách khóa học người dùng đã đăng ký/ghi danh</summary>
        [InverseProperty(nameof(Enrollment.User))]
        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        /// <summary>Danh sách lịch sử thi của người dùng</summary>
        [InverseProperty(nameof(ExamAttempt.User))]
        public virtual ICollection<ExamAttempt> ExamAttempts { get; set; } = new List<ExamAttempt>();

        /// <summary>Danh sách đề thi bán lẻ người dùng đã mua/đăng ký</summary>
        [InverseProperty(nameof(ExamEnrollment.User))]
        public virtual ICollection<ExamEnrollment> ExamEnrollments { get; set; } = new List<ExamEnrollment>();

        /// <summary>Danh sách tài liệu người dùng đã upload (CV, bằng cấp, ...)</summary>
        [InverseProperty(nameof(UserDocument.User))]
        public virtual ICollection<UserDocument> UserDocuments { get; set; } = new List<UserDocument>();

        /// <summary>Danh sách yêu cầu trở thành giảng viên</summary>
        [InverseProperty(nameof(InstructorRequest.User))]
        public virtual ICollection<InstructorRequest> InstructorRequests { get; set; } = new List<InstructorRequest>();

        /// <summary>Danh sách voucher người dùng đã nhận</summary>
        [InverseProperty(nameof(UserVoucher.User))]
        public virtual ICollection<UserVoucher> UserVouchers { get; set; } = new List<UserVoucher>();

        /// <summary>Danh sách chứng chỉ của người dùng</summary>
        [InverseProperty(nameof(Certificate.User))]
        public virtual ICollection<Certificate> Certificates { get; set; } = new List<Certificate>();

        /// <summary>Danh sách bình luận khóa học của người dùng</summary>
        [InverseProperty(nameof(CourseComment.User))]
        public virtual ICollection<CourseComment> CourseComments { get; set; } = new List<CourseComment>();

        /// <summary>Danh sách bình luận đề thi của người dùng</summary>
        [InverseProperty(nameof(ExamComment.User))]
        public virtual ICollection<ExamComment> ExamComments { get; set; } = new List<ExamComment>();

        /// <summary>Danh sách thông báo của người dùng</summary>
        [InverseProperty(nameof(UserNotification.User))]
        public virtual ICollection<UserNotification> UserNotifications { get; set; } = new List<UserNotification>();

        /// <summary>Danh sách phòng chat với tư cách học viên</summary>
        [InverseProperty(nameof(Conversation.Student))]
        public virtual ICollection<Conversation> StudentConversations { get; set; }
            = new List<Conversation>();

        /// <summary>Danh sách phòng chat với tư cách giảng viên</summary>
        [InverseProperty(nameof(Conversation.Instructor))]
        public virtual ICollection<Conversation> InstructorConversations { get; set; }
            = new List<Conversation>();

        /// <summary>Danh sách tin nhắn đã gửi</summary>
        [InverseProperty(nameof(ChatMessage.Sender))]
        public virtual ICollection<ChatMessage> SentMessages { get; set; }
            = new List<ChatMessage>();
    }
}
