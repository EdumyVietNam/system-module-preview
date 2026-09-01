using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Presentation.Context.DTOs.Notification;
using Presentation.Model;
using Presentation.Models.Configurations;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers;

/// <summary>
/// Internal API cho phep cac Business Module (Course, Payment, ...) goi sang
/// de yeu cau System Module push notification. Khong su dung JWT auth,
/// ma dung co che X-Internal-Token header de dam bao chi module noi bo moi goi duoc.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("internal/notifications")]
public class InternalNotificationController : ControllerBase
{
    private readonly IOptions<InternalApiConfiguration> _internalApiConfig;
    private readonly INotificationService _notificationService;
    private readonly ILogger<InternalNotificationController> _logger;

    public InternalNotificationController(
        IOptions<InternalApiConfiguration> internalApiConfig,
        INotificationService notificationService,
        ILogger<InternalNotificationController> logger)
    {
        _internalApiConfig = internalApiConfig;
        _notificationService = notificationService;
        _logger = logger;
    }

    /// <summary>
    /// Nhan yeu cau gui notification tu Business Module.
    /// </summary>
    /// <param name="token">X-Internal-Token header - xac thuc module noi bo.</param>
    /// <param name="request">Thong tin notification can gui.</param>
    /// <returns>200 neu thanh cong, 401 neu token sai, 400 neu thieu thong tin, 500 neu loi he thong.</returns>
    /// <remarks>
    /// Endpoint nay KHONG su dung JWT authentication ma dung [AllowAnonymous] de bypass.
    /// Token kiem tra thu cong tu InternalApiConfiguration.
    ///
    /// Sample request:
    ///     POST /system-module/api/v2/internal/notifications
    ///     Header: X-Internal-Token: {token}
    ///     {
    ///         "userId": "user-id",
    ///         "notificationTypeCode": "COURSE_ENROLLED",
    ///         "title": "Dang ky khoa hoc thanh cong",
    ///         "message": "Ban da dang ky khoa hoc ABC thanh cong.",
    ///         "actionUrl": "/courses/123",
    ///         "entityId": 123,
    ///         "entityType": "Course"
    ///     }
    /// </remarks>
    [HttpPost]
    public async Task<IActionResult> PushNotification(
        [FromHeader(Name = "X-Internal-Token")] string? token,
        [FromBody] PushNotificationRequest request)
    {
        // 1. Kiem tra X-Internal-Token header
        var expectedToken = _internalApiConfig.Value.Token;
        if (string.IsNullOrEmpty(token) || token != expectedToken)
        {
            return Unauthorized(new ResultModel
            {
                Success = false,
                Error = "Invalid or missing X-Internal-Token header."
            });
        }

        // 2. Validate du lieu dau vao
        if (request == null
            || string.IsNullOrEmpty(request.UserId)
            || string.IsNullOrEmpty(request.NotificationTypeCode))
        {
            return BadRequest(new ResultModel
            {
                Success = false,
                Error = "UserId and NotificationTypeCode are required."
            });
        }

        // 3. Gui notification
        try
        {
            await _notificationService.PushNotificationAsync(request);
            return Ok(new ResultModel
            {
                Success = true,
                Data = "Notification sent successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid notification request");
            return BadRequest(new ResultModel
            {
                Success = false,
                Error = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error pushing notification to user {UserId}", request.UserId);
            return StatusCode(500, new ResultModel
            {
                Success = false,
                Error = "An internal error occurred while pushing notification."
            });
        }
    }
}
