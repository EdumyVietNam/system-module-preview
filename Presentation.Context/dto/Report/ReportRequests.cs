using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;

namespace Presentation.Context.DTOs.Report;

public enum ReportTargetType
{
    Course = 0,
    Exam = 1
}

public sealed class CreateReportRequest
{
    public int? CourseId { get; set; }
    public int? ExamId { get; set; }
    public string? Content { get; set; }
}

public sealed class MyReportPagingRequest : PagingRequest
{
    public ReportStatus? ReportStatus { get; set; }
    public ReportTargetType? TargetType { get; set; }
}

public sealed class ReportPagingRequest : PagingRequest
{
    public ReportStatus? ReportStatus { get; set; }
    public ReportTargetType? TargetType { get; set; }
    public int? TargetId { get; set; }
    public DateTime? CreatedFromUtc { get; set; }
    public DateTime? CreatedToUtc { get; set; }
}

public sealed class ResolveReportRequest
{
    public string? ResolutionNote { get; set; }
}
