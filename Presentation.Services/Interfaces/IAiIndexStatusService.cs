using Presentation.Context.DTOs.AI;
using Presentation.Context.DTOs.Pagination;

namespace Presentation.Services.Interfaces;

public interface IAiIndexStatusService
{
    Task<AiIndexStatusSummaryResponse> GetSummaryAsync(
        string? scope,
        CancellationToken cancellationToken = default);

    Task<PagingResponse<AiIndexCourseStatusItem>> GetPageAsync(
        AiIndexStatusQuery query,
        CancellationToken cancellationToken = default);

    Task<AiIndexCourseStatusItem?> GetCourseAsync(
        int courseId,
        CancellationToken cancellationToken = default);
}
