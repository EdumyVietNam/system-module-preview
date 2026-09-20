namespace Presentation.Context.ViewModels
{
    public class ProfileDashboardVM
    {
        public int RegisteredCourseCount { get; set; }
        public int RegisteredExamCount { get; set; }
        public int CartCourseCount { get; set; }
        public int CartExamCount { get; set; }
        public List<RecentCourseEnrollmentVM> RecentCourses { get; set; } = new();
        public List<RecentExamEnrollmentVM> RecentExams { get; set; } = new();
    }

    public class RecentCourseEnrollmentVM
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public DateTime EnrolledAt { get; set; }
        public decimal Progress { get; set; }
    }

    public class RecentExamEnrollmentVM
    {
        public int ExamId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public DateTime EnrolledAt { get; set; }
        public int DurationMinutes { get; set; }
    }
}
