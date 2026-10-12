using Presentation.Context.DTOs.SystemDashboard;

namespace Presentation.Services.Interfaces;

public interface IInstructorOverviewService
{
    Task<InstructorOverviewResponse?> GetAsync(
        string instructorId, CancellationToken cancellationToken = default);
}
