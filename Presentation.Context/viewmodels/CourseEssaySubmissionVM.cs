using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels;

/// <summary>Một lần nộp bài tự luận và kết quả chấm.</summary>
public sealed class CourseEssaySubmissionVM
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public string? StudentName { get; set; }
    public string? StudentEmail { get; set; }
    public string? AssignmentName { get; set; }
    public string SubmissionUrl { get; set; } = string.Empty;
    public EssayGradingResult GradingResult { get; set; }
    public decimal? Score { get; set; }
    public string? GradedBy { get; set; }
    public DateTime? GradedAt { get; set; }
    public string? GradingNote { get; set; }
    public DateTime CreatedAt { get; set; }
}
