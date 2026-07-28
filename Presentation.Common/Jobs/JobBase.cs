namespace Presentation.Common.Jobs;

public abstract record JobBase
{
    public string Id { get; init; } = Guid.NewGuid().ToString();

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public string? CorrelationId { get; set; }

    public int Priority { get; set; }

    public Dictionary<string, object?>? Metadata { get; set; }
}
