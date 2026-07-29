using Presentation.Common.Constants;

namespace Presentation.Common.Jobs;

public interface IJobHandler<in TJob> where TJob : JobBase
{
    JobType JobType { get; }

    Task<JobResult> HandleAsync(TJob job, CancellationToken cancellationToken = default);
}
