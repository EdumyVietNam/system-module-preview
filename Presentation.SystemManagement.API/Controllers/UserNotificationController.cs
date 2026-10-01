using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Context.DTOs.Notification;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    /// <summary>
    /// API quản lý thông báo của người dùng đang đăng nhập.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class UserNotificationController : ControllerBase
    {
        private readonly ILogger<UserNotificationController> _logger;
        private readonly IStringLocalizer _localizer;
        private readonly IUserNotificationService _userNotificationService;

        public UserNotificationController(
            ILogger<UserNotificationController> logger,
            IUserNotificationService userNotificationService,
            IStringLocalizerFactory stringLocalizerFactory)
        {
            _logger = logger;
            _userNotificationService = userNotificationService;
            _localizer = stringLocalizerFactory.Create("UserNotificationController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy danh sách thông báo của người dùng đang đăng nhập.
        /// Sắp xếp theo ngày tạo giảm dần.
        /// </summary>
        /// <param name="request">Thông tin phân trang.</param>
        /// <returns>Danh sách thông báo đã phân trang.</returns>
        [HttpPost("[action]")]
        public async Task<IActionResult> Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(_localizer["invalid_request"].Value);

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var result = await _userNotificationService.GetMyNotificationsAsync(userId, request);
                return Ok(result);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi lấy danh sách thông báo của người dùng");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy chi tiết một thông báo của người dùng đang đăng nhập.
        /// </summary>
        /// <param name="notificationId">ID của thông báo.</param>
        /// <returns>Thông tin chi tiết thông báo.</returns>
        [HttpGet("{notificationId:int}")]
        public async Task<IActionResult> GetById(int notificationId)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var notification = await _userNotificationService.GetByIdAsync(userId, notificationId);
                if (notification == null)
                    return NotFound(_localizer["notification_not_found"].Value);

                return Ok(notification);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi lấy thông báo {NotificationId} của người dùng", notificationId);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>Đếm thông báo chưa đọc của người dùng đang đăng nhập.</summary>
        /// <returns>Số thông báo chưa đọc.</returns>
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();
            return Ok(await _userNotificationService.GetUnreadCountAsync(userId));
        }

        /// <summary>
        /// Đánh dấu danh sách thông báo là đã đọc.
        /// </summary>
        /// <param name="request">Danh sách ID thông báo cần đánh dấu.</param>
        /// <returns>true nếu thành công.</returns>
        [HttpPut("read")]
        public async Task<IActionResult> MarkAsRead([FromBody] MarkAsReadRequest request)
        {
            try
            {
                if (request == null || request.NotificationIds == null || !request.NotificationIds.Any())
                    return BadRequest(_localizer["empty_notification_ids"].Value);

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                await _userNotificationService.MarkAsReadAsync(userId, request);
                return Ok(true);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi đánh dấu danh sách thông báo đã đọc");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>Đánh dấu toàn bộ thông báo chưa đọc của người dùng đang đăng nhập.</summary>
        /// <returns>Số thông báo được cập nhật.</returns>
        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                var updatedCount = await _userNotificationService.MarkAllAsReadAsync(userId);
                return Ok(updatedCount);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi đánh dấu tất cả thông báo đã đọc");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }
    }
}
