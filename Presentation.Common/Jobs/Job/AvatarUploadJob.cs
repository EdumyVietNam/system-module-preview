using Presentation.Common.Jobs;

namespace Presentation.Common.Jobs.Job;

public record AvatarUploadJob : JobBase
{
    public required string UserId { get; init; }
    public required byte[] FileBytes { get; init; }
    public required string ContentType { get; init; }
    public required string Extension { get; init; }
    public string? OldAvatarUrl { get; init; }
}