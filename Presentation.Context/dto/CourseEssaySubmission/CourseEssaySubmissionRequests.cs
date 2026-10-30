using Presentation.Common.Constants;
using Microsoft.AspNetCore.Http;
using Presentation.Context.DTOs.Pagination;

namespace Presentation.Context.DTOs.CourseEssaySubmission;

/// <summary>Thông tin nộp bài tự luận cùng tệp.</summary>
public sealed class CourseEssaySubmissionCreate
{
    public int AssignmentId { get; set; }
    public IFormFile? File { get; set; }
}

/// <summary>Kết luận và nhận xét của giảng viên.</summary>
public sealed class CourseEssaySubmissionGrade
{
    public EssayGradingResult GradingResult { get; set; }
    public decimal? Score { get; set; }
    public string? GradingNote { get; set; }
}

/// <summary>Bộ lọc danh sách bài nộp.</summary>
public sealed class CourseEssaySubmissionPagingRequest : PagingRequest
{
    public int? CourseId { get; set; }
    public EssayGradingResult? GradingResult { get; set; }
}
