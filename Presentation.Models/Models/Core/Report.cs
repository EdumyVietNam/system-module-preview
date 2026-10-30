using System.ComponentModel.DataAnnotations.Schema;
using Presentation.Model.Interfaces;
using Presentation.Common.Constants;

namespace Presentation.Models;

/// <summary>
/// Báo cáo của học viên về một khóa học hoặc một đề thi.
/// </summary>
[Table("Reports")]
public class Report : BaseEntity
{
    /// <summary>
    /// Mã người gửi báo cáo.
    /// </summary>
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Người gửi báo cáo.
    /// </summary>
    public ApplicationUser? User { get; set; }

    /// <summary>
    /// Mã khóa học được báo cáo, nếu đối tượng là khóa học.
    /// </summary>
    public int? CourseId { get; set; }

    /// <summary>
    /// Khóa học được báo cáo.
    /// </summary>
    public Course? Course { get; set; }

    /// <summary>
    /// Mã đề thi được báo cáo, nếu đối tượng là đề thi.
    /// </summary>
    public int? ExamId { get; set; }

    /// <summary>
    /// Đề thi được báo cáo.
    /// </summary>
    public Exam? Exam { get; set; }

    /// <summary>
    /// Nội dung báo cáo do học viên nhập.
    /// </summary>
    [Column(TypeName = "text")]
    public string Content { get; set; } = string.Empty;

    /// <summary>
    /// Trạng thái xử lý báo cáo.
    /// </summary>
    public ReportStatus ReportStatus { get; set; } = ReportStatus.Pending;

    /// <summary>
    /// Ghi chú xử lý của admin.
    /// </summary>
    [Column(TypeName = "text")]
    public string? ResolutionNote { get; set; }

    /// <summary>
    /// Mã admin xử lý báo cáo.
    /// </summary>
    [Column(TypeName = "varchar(36)")]
    public string? ResolvedBy { get; set; }

    /// <summary>
    /// Admin xử lý báo cáo.
    /// </summary>
    public ApplicationUser? Resolver { get; set; }

    /// <summary>
    /// Thời điểm hoàn tất xử lý báo cáo.
    /// </summary>
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? ResolvedAt { get; set; }
}
