namespace Presentation.Common.Jobs;

public class JobItem
{
    public string JobId { get; init; } = Guid.NewGuid().ToString();

    public required JobBase Job { get; init; }

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public int RetryCount { get; set; }

    public int MaxRetries { get; init; } = 3;
}
