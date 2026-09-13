using Presentation.Common.Jobs;

namespace Presentation.Common.Jobs.Job;

public record DocumentUploadJob : JobBase
{
    public required string UserId { get; init; }

    public required byte[] FileBytes { get; init; }

    public required string ContentType { get; init; }

    public required string Extension { get; init; }

    public required string OriginalFileName { get; init; }

    public required int ApplicationTypeId { get; init; }

    public string? UploadedBy { get; init; }
}
