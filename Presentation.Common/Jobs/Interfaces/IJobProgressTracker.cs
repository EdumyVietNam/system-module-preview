namespace Presentation.Common.Jobs;

public interface IJobProgressTracker
{
    void Track(string jobId, string jobType);

    void MarkProcessing(string jobId);

    void MarkCompleted(string jobId, string? result = null);

    void MarkFailed(string jobId, string error);

    JobProgressInfo? GetProgress(string jobId);
}
