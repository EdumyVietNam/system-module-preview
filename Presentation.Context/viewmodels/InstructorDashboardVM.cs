using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels;

public sealed class InstructorDashboardVM
{
    public DateTime GeneratedAtUtc { get; set; }
    public required SystemDashboardRangeVM Range { get; set; }
    public required InstructorDashboardKpiVM Kpis { get; set; }
    public required InstructorDashboardTrendVM PerformanceTrend { get; set; }
    public IReadOnlyList<InstructorDashboardContentVM> TopContent { get; set; }
        = Array.Empty<InstructorDashboardContentVM>();
    public IReadOnlyList<InstructorDashboardEnrollmentVM> RecentEnrollments { get; set; }
        = Array.Empty<InstructorDashboardEnrollmentVM>();
    public IReadOnlyList<InstructorDashboardReviewVM> RecentReviews { get; set; }
        = Array.Empty<InstructorDashboardReviewVM>();
    public required InstructorDashboardQueueVM WorkQueue { get; set; }
}

public sealed class InstructorDashboardKpiVM
{
    public int PublishedContent { get; set; }
    public int DraftContent { get; set; }
    public int TotalStudents { get; set; }
    public int NewEnrollments { get; set; }
    public decimal Revenue { get; set; }
    public decimal? RevenueChangePercent { get; set; }
    public decimal? AverageRating { get; set; }
    public int UnreadMessages { get; set; }
}

public sealed class InstructorDashboardTrendVM
{
    public decimal TotalRevenue { get; set; }
    public decimal ComparisonRevenue { get; set; }
    public decimal? ChangePercent { get; set; }
    public IReadOnlyList<InstructorDashboardTrendPointVM> Points { get; set; }
        = Array.Empty<InstructorDashboardTrendPointVM>();
}

public sealed class InstructorDashboardTrendPointVM
{
    public DateTime BucketStartUtc { get; set; }
    public DateTime ComparisonBucketStartUtc { get; set; }
    public decimal Revenue { get; set; }
    public decimal ComparisonRevenue { get; set; }
    public int Enrollments { get; set; }
    public int ComparisonEnrollments { get; set; }
}

public sealed class InstructorDashboardContentVM
{
    public string ContentType { get; set; } = string.Empty;
    public int ContentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public BusinessStatus BusinessStatus { get; set; }
    public int Enrollments { get; set; }
    public decimal Revenue { get; set; }
    public decimal? AverageRating { get; set; }
}

public sealed class InstructorDashboardEnrollmentVM
{
    /// <summary>ID đơn thanh toán liên quan, null với ghi danh không qua đơn.</summary>
    public int? PaymentOrderId { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public int ContentId { get; set; }
    public string ContentTitle { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? StudentAvatarUrl { get; set; }
    public DateTime EnrolledAtUtc { get; set; }
}

public sealed class InstructorDashboardReviewVM
{
    public int Id { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public int ContentId { get; set; }
    public string ContentTitle { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string? StudentAvatarUrl { get; set; }
    public int Rating { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class InstructorDashboardQueueVM
{
    public int DraftCourses { get; set; }
    public int DraftExams { get; set; }
    public int UnreadMessages { get; set; }
}
