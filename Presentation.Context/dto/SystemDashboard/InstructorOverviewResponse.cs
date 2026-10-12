namespace Presentation.Context.DTOs.SystemDashboard;

/// <summary>Public instructor identity and currently available catalog counts.</summary>
public sealed class InstructorOverviewResponse
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
    public string? Job { get; set; }
    public string? level { get; set; }
    public string? Description { get; set; }
    public int CourseCount { get; set; }
    public int ExamCount { get; set; }
    /// <summary>Distinct users with an active enrollment in the instructor's eligible courses or standalone exams.</summary>
    public int TotalStudents { get; set; }
    /// <summary>Root ratings (1-5, not deleted) on the instructor's eligible courses and standalone exams.</summary>
    public int TotalReviews { get; set; }
    public double? AverageRating { get; set; }
}
