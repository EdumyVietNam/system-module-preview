using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.SystemDashboard;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class SystemDashboardController : ControllerBase
    {
        private readonly ILogger<SystemDashboardController> _logger;
        private readonly IStringLocalizer _localizer;
        private readonly ISystemDashboardService _dashboardService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="stringLocalizerFactory"></param>
        /// <param name="dashboardService"></param>
        public SystemDashboardController(
            ILogger<SystemDashboardController> logger,
            IStringLocalizerFactory stringLocalizerFactory,
            ISystemDashboardService dashboardService
        )
        {
            _logger = logger;
            _localizer = stringLocalizerFactory.Create("SystemDashboardController", "Presentation.SystemManagement.API");
            _dashboardService = dashboardService;
        }

        /// <summary>Lấy dữ liệu tổng hợp cho dashboard quản trị hệ thống.</summary>
        [HttpGet]
        public async Task<IActionResult> GetOverview(
            [FromQuery] SystemDashboardPeriod period = SystemDashboardPeriod.Last30Days,
            CancellationToken cancellationToken = default)
        {
            try
            {
                return Ok(await _dashboardService.GetOverviewAsync(period, cancellationToken));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return new StatusCodeResult(499);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Lỗi khi lấy dữ liệu dashboard quản trị");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }
    }
}
