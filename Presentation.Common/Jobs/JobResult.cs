namespace Presentation.Common.Jobs;

public record JobResult
{
    public bool Success { get; init; }

    public string? ErrorMessage { get; init; }

    public string? JobId { get; init; }

    public static JobResult Ok(string? jobId = null) =>
        new() { Success = true, JobId = jobId };

    public static JobResult Fail(string error, string? jobId = null) =>
        new() { Success = false, ErrorMessage = error, JobId = jobId };
}
