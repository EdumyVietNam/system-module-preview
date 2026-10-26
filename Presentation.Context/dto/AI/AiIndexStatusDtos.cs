using System.ComponentModel.DataAnnotations;

namespace Presentation.Context.DTOs.AI;

/// <summary>Tham số truy vấn trạng thái index AI của các khóa học.</summary>
public sealed class AiIndexStatusQuery
{
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    /// <summary>active-published hoặc all.</summary>
    public string Scope { get; set; } = "active-published";

    /// <summary>ready, pending, processing, building, failed, interrupted hoặc never_indexed.</summary>
    public string? Status { get; set; }

    /// <summary>pending, processing, succeeded hoặc failed.</summary>
    public string? OutboxStatus { get; set; }

    public int? CourseId { get; set; }

    [MaxLength(200)]
    public string? Keyword { get; set; }
}

public sealed class AiIndexStatusSummaryResponse
{
    public string Scope { get; set; } = string.Empty;
    public int TotalCourses { get; set; }
    public int Ready { get; set; }
    public int Pending { get; set; }
    public int Processing { get; set; }
    public int Building { get; set; }
    public int Failed { get; set; }
    public int Interrupted { get; set; }
    public int NeverIndexed { get; set; }
    public DateTime? LastUpdatedAt { get; set; }
}

public sealed class AiIndexCourseStatusItem
{
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public int CourseStatus { get; set; }
    public int BusinessStatus { get; set; }
    public string Status { get; set; } = string.Empty;
    public Guid? GenerationId { get; set; }
    public bool IsActive { get; set; }
    public string? IndexStatus { get; set; }
    public DateTime? IndexUpdatedAt { get; set; }
    public int ChunkCount { get; set; }
    public AiIndexLatestJob? LatestJob { get; set; }
    public AiIndexLatestOutbox? LatestOutbox { get; set; }
}

public sealed class AiIndexLatestJob
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public int SourceCount { get; set; }
    public int ChunkCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
    public string? ErrorCode { get; set; }
}

public sealed class AiIndexLatestOutbox
{
    public long Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public int AttemptCount { get; set; }
    public DateTime NextAttemptAt { get; set; }
    public DateTime? LeaseUntil { get; set; }
    public Guid? RemoteJobId { get; set; }
    public Guid? RemoteGenerationId { get; set; }
    public string? LastError { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
