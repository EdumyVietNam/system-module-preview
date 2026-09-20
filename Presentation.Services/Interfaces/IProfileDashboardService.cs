using Presentation.Context.ViewModels;

namespace Presentation.Services.Interfaces;

public interface IProfileDashboardService
{
    ProfileDashboardVM Get(string userId);
}
