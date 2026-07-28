using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Presentation.Common.Jobs;

namespace Presentation.Services.Jobs;

public sealed class JobConsumerService : BackgroundService
{
    private const int DegreeOfParallelism = 4;

    private readonly JobBuffer _buffer;
    private readonly JobProgressTracker _progressTracker;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<JobConsumerService> _logger;

    public JobConsumerService(
        JobBuffer buffer,
        JobProgressTracker progressTracker,
        IServiceScopeFactory scopeFactory,
        ILogger<JobConsumerService> logger)
    {
        _buffer = buffer ?? throw new ArgumentNullException(nameof(buffer));
        _progressTracker = progressTracker ?? throw new ArgumentNullException(nameof(progressTracker));
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Job consumer started | parallelism: {Degree}", DegreeOfParallelism);

        var consumers = Enumerable
            .Range(0, DegreeOfParallelism)
            .Select(i => ConsumeLoopAsync(i, stoppingToken));

        await Task.WhenAll(consumers);

        _logger.LogInformation("Job consumer stopped");
    }

    private async Task ConsumeLoopAsync(int consumerId, CancellationToken ct)
    {
        try
        {
            await foreach (var item in _buffer.Reader.ReadAllAsync(ct))
            {
                using var scope = _scopeFactory.CreateScope();
                await ProcessJobAsync(consumerId, item, scope.ServiceProvider, ct);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogDebug("Consumer {Id} cancelled on shutdown", consumerId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Consumer {Id} crashed and stopped", consumerId);
        }
    }

    private async Task ProcessJobAsync(int consumerId, JobItem item, IServiceProvider provider, CancellationToken ct)
    {
        _progressTracker.MarkProcessing(item.JobId);

        try
        {
            var jobType = item.Job.GetType();
            var handlerType = typeof(IJobHandler<>).MakeGenericType(jobType);

            var handler = provider.GetRequiredService(handlerType);

            var handleAsync = handlerType.GetMethod(
                nameof(IJobHandler<JobBase>.HandleAsync),
                new[] { jobType, typeof(CancellationToken) });

            if (handleAsync is null)
            {
                _logger.LogError(
                    "HandleAsync not found on {HandlerType} for {JobType} | consumer: {ConsumerId}",
                    handlerType.Name, jobType.Name, consumerId);
                _progressTracker.MarkFailed(item.JobId, "HandleAsync not found");
                return;
            }

            var task = (Task<JobResult>)handleAsync.Invoke(
                handler, [item.Job, ct])!;

            var result = await task;

            if (!result.Success)
            {
                _logger.LogWarning(
                    "Job {JobId} failed: {Error} | retry: {Retry}/{MaxRetries} | consumer: {ConsumerId}",
                    item.JobId, result.ErrorMessage, item.RetryCount, item.MaxRetries, consumerId);

                if (item.RetryCount < item.MaxRetries)
                {
                    item.RetryCount++;
                    await _buffer.Writer.WriteAsync(item, ct);
                }
                else
                {
                    _logger.LogError(
                        "Job {JobId} exhausted retries | type: {JobType} | consumer: {ConsumerId}",
                        item.JobId, jobType.Name, consumerId);
                    _progressTracker.MarkFailed(item.JobId, result.ErrorMessage ?? "Exhausted retries");
                }
            }
            else
            {
                _progressTracker.MarkCompleted(item.JobId);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Job {JobId} cancelled on shutdown | consumer: {ConsumerId}", item.JobId, consumerId);
            _progressTracker.MarkFailed(item.JobId, "Operation was cancelled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled error processing job {JobId} | consumer: {ConsumerId}", item.JobId, consumerId);
            _progressTracker.MarkFailed(item.JobId, ex.Message);
        }
    }
}
