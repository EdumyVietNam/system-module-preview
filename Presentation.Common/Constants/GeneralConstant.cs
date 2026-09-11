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
        Archived = 2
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

    public enum TransactionProcessStatus
    {
        Pending = 0,
        Matched = 1,
        Unmatched = 2,
        AmountMismatch = 3,
        Duplicate = 4,
        Ignored = 5
    }
}
