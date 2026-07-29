namespace Presentation.Common.Jobs;

public interface IJobPublisher
{
    Task<string> PublishAsync(JobBase job, CancellationToken cancellationToken = default);
}
