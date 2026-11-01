using Presentation.Common.Constants;
using Presentation.Context.DTOs.Report;

namespace Presentation.Context.ViewModels;

public sealed class ReportVM
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string ReporterName { get; set; } = string.Empty;
    public int? CourseId { get; set; }
    public int? ExamId { get; set; }
    public ReportTargetType TargetType { get; set; }
    public string TargetTitle { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public ReportStatus ReportStatus { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ResolutionNote { get; set; }
    public string? ResolvedBy { get; set; }
    public string? ResolverName { get; set; }
    public DateTime? ResolvedAt { get; set; }
}
