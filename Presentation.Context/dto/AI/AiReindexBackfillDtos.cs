using System.ComponentModel.DataAnnotations;

namespace Presentation.Context.DTOs.AI;

/// <summary>Yêu cầu enqueue reindex cho các khóa học đã tồn tại.</summary>
public sealed class AiReindexBackfillRequest
{
    /// <summary>Danh sách course cần xử lý; bỏ trống để xử lý toàn bộ Active + Published.</summary>
    [MaxLength(1000)]
    public List<int>? CourseIds { get; set; }

    /// <summary>Ép kiểm tra lại cả course đã có generation ready + active.</summary>
    public bool Force { get; set; }
}

/// <summary>Kết quả enqueue reindex thủ công.</summary>
public sealed class AiReindexBackfillResponse
{
    public string RequestId { get; set; } = string.Empty;
    public int TotalEligible { get; set; }
    public int Queued { get; set; }
    public int SkippedReady { get; set; }
    public int SkippedInProgress { get; set; }
    public int SkippedInvalid { get; set; }
}
