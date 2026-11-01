using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Common.Constants;
using Presentation.Model.Interfaces;

namespace Presentation.Models;

/// <summary>
/// Một lần nộp bài tự luận của học viên.
/// </summary>
[Table("CourseEssaySubmissions")]
public class CourseEssaySubmission : BaseEntity
{
    /// <summary>
    /// Mã đề tự luận được nộp.
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Đề tự luận được nộp.
    /// </summary>
    public CourseEssayAssignment? Assignment { get; set; }

    /// <summary>
    /// Mã học viên nộp bài.
    /// </summary>
    [Column(TypeName = "varchar(36)")]
    public string StudentId { get; set; } = string.Empty;

    /// <summary>
    /// Học viên nộp bài.
    /// </summary>
    public ApplicationUser? Student { get; set; }

    /// <summary>
    /// URL tài liệu bài làm của học viên.
    /// </summary>
    [Column(TypeName = "varchar(1000)")]
    public string SubmissionUrl { get; set; } = string.Empty;

    /// <summary>
    /// Kết luận chấm bài quyết định đạt hay không đạt.
    /// </summary>
    public EssayGradingResult GradingResult { get; set; } = EssayGradingResult.Pending;

    /// <summary>
    /// Điểm tham khảo theo thang 10, không quyết định kết luận.
    /// </summary>
    [Column(TypeName = "decimal(4,2)")]
    public decimal? Score { get; set; }

    /// <summary>
    /// Mã giảng viên chấm bài.
    /// </summary>
    [Column(TypeName = "varchar(36)")]
    public string? GradedBy { get; set; }

    /// <summary>
    /// Giảng viên chấm bài.
    /// </summary>
    public ApplicationUser? Grader { get; set; }

    /// <summary>
    /// Thời điểm chấm bài.
    /// </summary>
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? GradedAt { get; set; }

    /// <summary>
    /// Nhận xét của giảng viên.
    /// </summary>
    [Column(TypeName = "text")]
    public string? GradingNote { get; set; }
}
