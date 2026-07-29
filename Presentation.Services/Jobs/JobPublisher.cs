using Microsoft.Extensions.Logging;
using Presentation.Common.Jobs;

namespace Presentation.Services.Jobs;

public class JobPublisher : IJobPublisher
{
    private readonly JobBuffer _buffer;
    private readonly JobProgressTracker _progressTracker;
    private readonly ILogger<JobPublisher> _logger;

    public JobPublisher(
        JobBuffer buffer,
        JobProgressTracker progressTracker,
        ILogger<JobPublisher> logger)
    {
        _buffer = buffer ?? throw new ArgumentNullException(nameof(buffer));
        _progressTracker = progressTracker ?? throw new ArgumentNullException(nameof(progressTracker));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<string> PublishAsync(JobBase job, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(job);

        var item = new JobItem
        {
            Job = job,
            RetryCount = 0,
            MaxRetries = 3
        };

        await _buffer.Writer.WriteAsync(item, cancellationToken);

        _progressTracker.Track(item.JobId, job.GetType().Name);

        _logger.LogDebug(
            "Published job {JobId} | type: {JobType} | correlationId: {CorrelationId}",
            item.JobId, job.GetType().Name, job.CorrelationId);

        return item.JobId;
    }
}
