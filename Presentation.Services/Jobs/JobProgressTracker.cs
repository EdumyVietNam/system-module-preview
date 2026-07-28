using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Presentation.Common.Constants;
using Presentation.Common.Jobs;

namespace Presentation.Services.Jobs;

public sealed class JobProgressTracker : IJobProgressTracker, IDisposable
{
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan ExpirationDelay = TimeSpan.FromMinutes(2);

    private readonly ConcurrentDictionary<string, JobProgressInfo> _jobs = new();
    private readonly ILogger<JobProgressTracker> _logger;
    private readonly Timer _cleanupTimer;
    private bool _disposed;

    public JobProgressTracker(ILogger<JobProgressTracker> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _cleanupTimer = new Timer(
            CleanupExpired, null,
            CleanupInterval, CleanupInterval);
    }

    public void Track(string jobId, string jobType)
    {
        ArgumentNullException.ThrowIfNull(jobId);
        ArgumentNullException.ThrowIfNull(jobType);

        var info = new JobProgressInfo
        {
            JobId = jobId,
            JobType = jobType,
            Status = JobProgressStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _jobs[jobId] = info;

        _logger.LogDebug(
            "Tracked job {JobId} | type: {JobType} | status: Pending",
            jobId, jobType);
    }

    public void MarkProcessing(string jobId)
    {
        if (_jobs.TryGetValue(jobId, out var info))
        {
            info.Status = JobProgressStatus.Processing;
        }
    }

    public void MarkCompleted(string jobId, string? result = null)
    {
        if (_jobs.TryGetValue(jobId, out var info))
        {
            info.Status = JobProgressStatus.Completed;
            info.CompletedAt = DateTime.UtcNow;

            _logger.LogInformation(
                "Job {JobId} completed | type: {JobType}",
                jobId, info.JobType);
        }
    }

    public void MarkFailed(string jobId, string error)
    {
        if (_jobs.TryGetValue(jobId, out var info))
        {
            info.Status = JobProgressStatus.Failed;
            info.ErrorMessage = error;
            info.CompletedAt = DateTime.UtcNow;

            _logger.LogWarning(
                "Job {JobId} failed | type: {JobType} | error: {Error}",
                jobId, info.JobType, error);
        }
    }

    public JobProgressInfo? GetProgress(string jobId)
    {
        _jobs.TryGetValue(jobId, out var info);
        return info;
    }

    private void CleanupExpired(object? state)
    {
        var cutoff = DateTime.UtcNow - ExpirationDelay;

        foreach (var kvp in _jobs)
        {
            var info = kvp.Value;

            if (info.Status is JobProgressStatus.Completed or JobProgressStatus.Failed
                && info.CompletedAt.HasValue
                && info.CompletedAt.Value <= cutoff)
            {
                if (_jobs.TryRemove(kvp.Key, out _))
                {
                    _logger.LogDebug(
                        "Cleaned up job {JobId} | type: {JobType} | status: {Status}",
                        kvp.Key, info.JobType, info.Status);
                }
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _cleanupTimer.Dispose();
    }
}
