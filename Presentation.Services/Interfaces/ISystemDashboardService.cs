using Presentation.Context.DTOs.SystemDashboard;
using Presentation.Context.ViewModels;

namespace Presentation.Services.Interfaces;

public interface ISystemDashboardService
{
    Task<SystemDashboardVM> GetOverviewAsync(
        SystemDashboardPeriod period,
        CancellationToken cancellationToken = default);

    Task<InstructorDashboardVM> GetInstructorOverviewAsync(
        string instructorId,
        SystemDashboardPeriod period,
        CancellationToken cancellationToken = default);
}
