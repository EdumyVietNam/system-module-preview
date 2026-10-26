using Presentation.Context.DTOs.AI;

namespace Presentation.Services.Interfaces;

public interface IAiReindexBackfillService
{
    Task<AiReindexBackfillResponse> EnqueueAsync(
        AiReindexBackfillRequest request,
        string requestId,
        CancellationToken cancellationToken = default);
}
