namespace Presentation.Common.Constants
{
    public enum Gender : byte
    {
        Other = 0,
        Male = 1,
        Female = 2
    }

    public enum GeneralStatus
    {
        Deleted = -1,
        InActive = 0,
        Active = 1
    }

    public enum BusinessStatus
    {
        Draft = 0,
        Published = 1,
        Archived = 2,
        PendingReview = 3
    }

    public enum TokenType : byte
    {
        RefreshToken = 0,
        EmailVerification = 1,
        PasswordReset = 2
    }
    public enum SystemRole
    {
        Admin,
        Maintainer,
        Instructor,
        User
    }

    public enum MediaType
    {
        Video = 0, // video
        Document = 1, // document
        Article = 2, // ddinhj ddangj markdown
        Other = 3 //khac
    }

    public enum LessonType
    {
        Video = 0,      // Video
        Document = 1,   // Tài liệu (PDF, Slide)
        Article = 2,    // Bài viết (Markdown)
        Quiz = 3        // Bài kiểm tra
    }

    public enum VideoStatus : byte
    {
        /// <summary>
        /// Chờ xử lý — video vừa upload, chưa vào queue
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Đang encode — FFmpeg đang chạy
        /// </summary>
        Processing = 1,

        /// <summary>
        /// Hoàn thành — đã encode, upload storage, sẵn sàng phát
        /// </summary>
        Ready = 2,

        /// <summary>
        /// Thất bại — có lỗi, xem ErrorMessage để biết chi tiết
        /// </summary>
        Failed = 3
    }

    public enum JobProgressStatus
    {
        Pending,
        Processing,
        Completed,
        Failed
    }

    public enum JobType
    {
        Email,
        AvatarUpload,
        DocumentUpload
    }

    public enum OrderStatus
    {
        Pending = 0,
        Paid = 1,
        Failed = 2,
        Cancelled = 3,
        Expired = 4
    }

    public enum OrderItemType
    {
        Course = 0,
        Exam = 1
    }

    /// <summary>
    /// Nguồn phát sinh quyền voucher.
    /// </summary>
    public enum VoucherGrantSource
    {
        /// <summary>
        /// Quyền voucher tồn tại từ dữ liệu legacy trước khi có campaign.
        /// </summary>
        Legacy = 0,

        /// <summary>
        /// Quyền được gán trực tiếp bởi quản trị viên.
        /// </summary>
        Manual = 1,

        /// <summary>
        /// Quyền được tạo bởi một campaign cấp hàng loạt.
        /// </summary>
        Campaign = 2
    }

    /// <summary>
    /// Trạng thái một lượt sử dụng voucher trong ledger.
    /// </summary>
    public enum VoucherUsageStatus
    {
        /// <summary>
        /// Lượt sử dụng đang giữ quota cho đơn chờ thanh toán.
        /// </summary>
        Reserved = 0,

        /// <summary>
        /// Lượt sử dụng đã được xác nhận thanh toán thành công.
        /// </summary>
        Consumed = 1,

        /// <summary>
        /// Lượt giữ quota đã được giải phóng và có thể thử lại.
        /// </summary>
        Released = 2
    }

    /// <summary>
    /// Vòng đời của một đợt cấp voucher.
    /// </summary>
    public enum VoucherGrantRunStatus
    {
        /// <summary>
        /// Đợt đã tạo nhưng worker chưa nhận xử lý.
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Worker đang tạo snapshot người nhận.
        /// </summary>
        Preparing = 1,

        /// <summary>
        /// Worker đang cấp quyền theo snapshot.
        /// </summary>
        Running = 2,

        /// <summary>
        /// Đợt hoàn tất không có lỗi nghiệp vụ cuối cùng.
        /// </summary>
        Completed = 3,

        /// <summary>
        /// Đợt hoàn tất nhưng có recipient lỗi hoặc bị bỏ qua.
        /// </summary>
        CompletedWithErrors = 4,

        /// <summary>
        /// Đợt thất bại trước khi hoàn tất.
        /// </summary>
        Failed = 5,

        /// <summary>
        /// Đợt đã được yêu cầu dừng và không cấp tiếp recipient chưa xử lý.
        /// </summary>
        Cancelled = 6
    }

    /// <summary>
    /// Kết quả xử lý một người nhận trong đợt cấp voucher.
    /// </summary>
    public enum VoucherGrantRecipientStatus
    {
        /// <summary>
        /// Recipient đang chờ worker xử lý.
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Đã tạo quyền voucher thành công.
        /// </summary>
        Granted = 1,

        /// <summary>
        /// Người dùng đã có quyền voucher từ trước.
        /// </summary>
        AlreadyGranted = 2,

        /// <summary>
        /// Recipient bị bỏ qua vì không còn đủ điều kiện cấp tại thời điểm xử lý.
        /// </summary>
        Skipped = 3,

        /// <summary>
        /// Recipient gặp lỗi sau khi đã thử theo chính sách retry.
        /// </summary>
        Failed = 4
    }

    public enum TransactionProcessStatus
    {
        Pending = 0,
        Matched = 1,
        Unmatched = 2,
        AmountMismatch = 3,
        Duplicate = 4,
        Ignored = 5
    }
    /// <summary>
    /// Code type của notification.
    /// FE phải khai báo đúng code trong này.
    /// </summary>
    public static class NotificationType
    {
        
        // SYSTEM
        public const string System = "SYSTEM";
        public const string SystemMaintenance = "SYSTEM_MAINTENANCE";
        public const string SystemAnnouncement = "SYSTEM_ANNOUNCEMENT";
        public const string SystemUpdate = "SYSTEM_UPDATE";
        public const string SystemError = "SYSTEM_ERROR";

        
        // USER / ACCOUNT
        public const string UserRegistered = "USER_REGISTERED";
        public const string UserInvited = "USER_INVITED";
        public const string UserActivated = "USER_ACTIVATED";
        public const string UserDeactivated = "USER_DEACTIVATED";
        public const string UserSuspended = "USER_SUSPENDED";
        public const string UserUnsuspended = "USER_UNSUSPENDED";
        public const string UserUpdated = "USER_UPDATED";
        public const string UserDeleted = "USER_DELETED";

        // Authentication / Security
        public const string PasswordChanged = "PASSWORD_CHANGED";
        public const string PasswordResetRequested = "PASSWORD_RESET_REQUESTED";
        public const string PasswordReset = "PASSWORD_RESET";
        public const string EmailChanged = "EMAIL_CHANGED";
        public const string EmailVerified = "EMAIL_VERIFIED";
        public const string LoginNewDevice = "LOGIN_NEW_DEVICE";
        public const string AccountLocked = "ACCOUNT_LOCKED";
        public const string AccountUnlocked = "ACCOUNT_UNLOCKED";

        // COURSE       
        public const string CourseCreated = "COURSE_CREATED";
        public const string CourseUpdated = "COURSE_UPDATED";
        public const string CoursePublished = "COURSE_PUBLISHED";
        public const string CourseUnpublished = "COURSE_UNPUBLISHED";
        public const string CourseArchived = "COURSE_ARCHIVED";
        public const string CourseRestored = "COURSE_RESTORED";

        public const string CourseEnrolled = "COURSE_ENROLLED";
        public const string CourseEnrollmentCancelled = "COURSE_ENROLLMENT_CANCELLED";
        public const string CourseEnrollmentExpired = "COURSE_ENROLLMENT_EXPIRED";

        public const string CourseStarted = "COURSE_STARTED";
        public const string CourseProgressUpdated = "COURSE_PROGRESS_UPDATED";
        public const string CourseCompleted = "COURSE_COMPLETED";

        public const string CourseDeadlineApproaching = "COURSE_DEADLINE_APPROACHING";
        public const string CourseDeadlineReached = "COURSE_DEADLINE_REACHED";

        
        // COURSE CONTENT
        
        public const string SectionCreated = "SECTION_CREATED";
        public const string SectionUpdated = "SECTION_UPDATED";
        public const string SectionDeleted = "SECTION_DELETED";

        public const string LessonCreated = "LESSON_CREATED";
        public const string LessonUpdated = "LESSON_UPDATED";
        public const string LessonDeleted = "LESSON_DELETED";
        public const string LessonCompleted = "LESSON_COMPLETED";

        
        // ENROLLMENT
        public const string EnrollmentCreated = "ENROLLMENT_CREATED";
        public const string EnrollmentConfirmed = "ENROLLMENT_CONFIRMED";
        public const string EnrollmentCancelled = "ENROLLMENT_CANCELLED";
        public const string EnrollmentExpired = "ENROLLMENT_EXPIRED";
        public const string EnrollmentCompleted = "ENROLLMENT_COMPLETED";
        public const string EnrollmentRenewed = "ENROLLMENT_RENEWED";

        
        // PAYMENT
        public const string PaymentCreated = "PAYMENT_CREATED";
        public const string PaymentPending = "PAYMENT_PENDING";
        public const string PaymentSuccess = "PAYMENT_SUCCESS";
        public const string PaymentFailed = "PAYMENT_FAILED";
        public const string PaymentCancelled = "PAYMENT_CANCELLED";
        public const string PaymentExpired = "PAYMENT_EXPIRED";
        public const string PaymentRefundRequested = "PAYMENT_REFUND_REQUESTED";
        public const string PaymentRefunded = "PAYMENT_REFUNDED";
        public const string PaymentPartiallyRefunded = "PAYMENT_PARTIALLY_REFUNDED";

        
        // EXAM
        public const string ExamCreated = "EXAM_CREATED";
        public const string ExamUpdated = "EXAM_UPDATED";
        public const string ExamPublished = "EXAM_PUBLISHED";
        public const string ExamUnpublished = "EXAM_UNPUBLISHED";
        public const string ExamArchived = "EXAM_ARCHIVED";

        public const string ExamEnrolled = "EXAM_ENROLLED";
        public const string ExamEnrollmentCancelled = "EXAM_ENROLLMENT_CANCELLED";
        public const string ExamExpired = "EXAM_EXPIRED";

        public const string ExamStarted = "EXAM_STARTED";
        public const string ExamCompleted = "EXAM_COMPLETED";
        public const string ExamPassed = "EXAM_PASSED";
        public const string ExamFailed = "EXAM_FAILED";
        public const string ExamResultPublished = "EXAM_RESULT_PUBLISHED";
        public const string ExamAttemptSubmitted = "EXAM_ATTEMPT_SUBMITTED";

        
        // CERTIFICATE
        public const string CertificateIssued = "CERTIFICATE_ISSUED";
        public const string CertificateUpdated = "CERTIFICATE_UPDATED";
        public const string CertificateExpiring = "CERTIFICATE_EXPIRING";
        public const string CertificateExpired = "CERTIFICATE_EXPIRED";
        public const string CertificateRevoked = "CERTIFICATE_REVOKED";
        public const string CertificateRestored = "CERTIFICATE_RESTORED";

        
        // COMMENT
        public const string CommentAdded = "COMMENT_ADDED";
        public const string CommentEdited = "COMMENT_EDITED";
        public const string CommentDeleted = "COMMENT_DELETED";
        public const string CommentReply = "COMMENT_REPLY";
        public const string CommentMentioned = "COMMENT_MENTIONED";
        public const string CommentLiked = "COMMENT_LIKED";
        public const string CommentUnliked = "COMMENT_UNLIKED";

        
        // CHAT / CONVERSATION
        public const string ConversationCreated = "CONVERSATION_CREATED";
        public const string ConversationUpdated = "CONVERSATION_UPDATED";
        public const string ConversationDeleted = "CONVERSATION_DELETED";
        public const string ConversationArchived = "CONVERSATION_ARCHIVED";

        public const string ChatMessageSent = "CHAT_MESSAGE_SENT";
        public const string ChatMessageReceived = "CHAT_MESSAGE_RECEIVED";
        public const string ChatMessageDelivered = "CHAT_MESSAGE_DELIVERED";
        public const string ChatMessageRead = "CHAT_MESSAGE_READ";
        public const string ChatMessageEdited = "CHAT_MESSAGE_EDITED";
        public const string ChatMessageDeleted = "CHAT_MESSAGE_DELETED";

        public const string UserAddedToConversation = "USER_ADDED_TO_CONVERSATION";
        public const string UserRemovedFromConversation = "USER_REMOVED_FROM_CONVERSATION";
        public const string UserLeftConversation = "USER_LEFT_CONVERSATION";

        
        // INSTRUCTOR
        public const string InstructorApplicationSubmitted = "INSTRUCTOR_APPLICATION_SUBMITTED";
        public const string InstructorApplicationApproved = "INSTRUCTOR_APPLICATION_APPROVED";
        public const string InstructorApplicationRejected = "INSTRUCTOR_APPLICATION_REJECTED";

        public const string InstructorCourseApproved = "INSTRUCTOR_COURSE_APPROVED";
        public const string InstructorCourseRejected = "INSTRUCTOR_COURSE_REJECTED";
        public const string InstructorExamApproved = "INSTRUCTOR_EXAM_APPROVED";
        public const string InstructorExamRejected = "INSTRUCTOR_EXAM_REJECTED";

        
        // REVENUE
        public const string RevenueGenerated = "REVENUE_GENERATED";
        public const string RevenueUpdated = "REVENUE_UPDATED";
        public const string RevenueAvailable = "REVENUE_AVAILABLE";
        public const string PayoutRequested = "PAYOUT_REQUESTED";
        public const string PayoutProcessing = "PAYOUT_PROCESSING";
        public const string PayoutCompleted = "PAYOUT_COMPLETED";
        public const string PayoutFailed = "PAYOUT_FAILED";
        public const string PayoutCancelled = "PAYOUT_CANCELLED";

        
        // ADMIN / MODERATION
        public const string ContentReported = "CONTENT_REPORTED";
        public const string ContentReportResolved = "CONTENT_REPORT_RESOLVED";
        public const string ContentApproved = "CONTENT_APPROVED";
        public const string ContentRejected = "CONTENT_REJECTED";

        public const string UserReported = "USER_REPORTED";
        public const string UserReportResolved = "USER_REPORT_RESOLVED";

        
        // NOTIFICATION LIFECYCLE
        public const string NotificationCreated = "NOTIFICATION_CREATED";
        public const string NotificationRead = "NOTIFICATION_READ";
        public const string NotificationUnread = "NOTIFICATION_UNREAD";
        public const string NotificationDeleted = "NOTIFICATION_DELETED";
        public const string NotificationArchived = "NOTIFICATION_ARCHIVED";
    }
}
