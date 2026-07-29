using Presentation.Common.Constants;

namespace Presentation.Common.Jobs;

public class JobProgressInfo
{
    public required string JobId { get; init; }

    public required string JobType { get; init; }

    public JobProgressStatus Status { get; set; }

    public DateTime CreatedAt { get; init; }

    public DateTime? CompletedAt { get; set; }

    public string? ErrorMessage { get; set; }
}
