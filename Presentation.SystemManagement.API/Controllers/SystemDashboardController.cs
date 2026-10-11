using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.SystemDashboard;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class SystemDashboardController : ControllerBase
    {
        private readonly ILogger<SystemDashboardController> _logger;
        private readonly IStringLocalizer _localizer;
        private readonly ISystemDashboardService _dashboardService;
        private readonly IInstructorOverviewService _instructorOverviewService;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="stringLocalizerFactory"></param>
        /// <param name="dashboardService"></param>
        /// <param name="instructorOverviewService"></param>
        public SystemDashboardController(
            ILogger<SystemDashboardController> logger,
            IStringLocalizerFactory stringLocalizerFactory,
            ISystemDashboardService dashboardService,
            IInstructorOverviewService instructorOverviewService
        )
        {
            _logger = logger;
            _localizer = stringLocalizerFactory.Create("SystemDashboardController", "Presentation.SystemManagement.API");
            _dashboardService = dashboardService;
            _instructorOverviewService = instructorOverviewService;
        }

        /// <summary>Public instructor profile and available course/standalone-exam counts.</summary>
        [HttpGet("instructors/{instructorId}/overview")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(InstructorOverviewResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPublicInstructorOverview(
            string instructorId, CancellationToken cancellationToken = default)
        {
            try
            {
                var overview = await _instructorOverviewService.GetAsync(instructorId, cancellationToken);
                return overview == null ? NotFound() : Ok(overview);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return new StatusCodeResult(499);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Error fetching public instructor overview {InstructorId}", instructorId);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>Lấy dữ liệu tổng hợp cho dashboard quản trị hệ thống.</summary>
        [HttpGet]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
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

        /// <summary>Lấy dữ liệu tổng hợp thuộc phạm vi của giảng viên hiện tại.</summary>
        [HttpGet("instructor")]
        [Authorize(Policy = AuthorizePolicies.InstructorOnly)]
        public async Task<IActionResult> GetInstructorOverview(
            [FromQuery] SystemDashboardPeriod period = SystemDashboardPeriod.Last30Days,
            CancellationToken cancellationToken = default)
        {
            var instructorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(instructorId))
                return Unauthorized();

            try
            {
                return Ok(await _dashboardService.GetInstructorOverviewAsync(
                    instructorId,
                    period,
                    cancellationToken));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return new StatusCodeResult(499);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Lỗi khi lấy dữ liệu dashboard giảng viên {InstructorId}", instructorId);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }
    }
}
