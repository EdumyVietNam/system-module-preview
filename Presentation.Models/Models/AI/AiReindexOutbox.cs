namespace Presentation.Models;

/// <summary>Yêu cầu bền vững để CourseManagement đồng bộ lại chỉ mục AI.</summary>
public sealed class AiReindexOutbox
{
    public long Id { get; set; }
    public int CourseId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "pending";
    public int AttemptCount { get; set; }
    public DateTime NextAttemptAt { get; set; } = DateTime.UtcNow;
    public DateTime? LeaseUntil { get; set; }
    public Guid? RemoteJobId { get; set; }
    public Guid? RemoteGenerationId { get; set; }
    public string? LastError { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
