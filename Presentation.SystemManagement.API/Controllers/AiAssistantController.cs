using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.AI;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;

namespace Presentation.SystemManagement.API.Controllers;

/// <summary>
/// Controller xử lý rag AI
/// </summary>
[ApiController]
[Route("ai")]
public class AiAssistantController : ControllerBase
{
    private readonly IAiAssistantService _service;
    private readonly IAiReindexBackfillService _backfillService;
    private readonly ILogger<AiAssistantController> _logger;

    public AiAssistantController(
        IAiAssistantService service,
        IAiReindexBackfillService backfillService,
        ILogger<AiAssistantController> logger)
    {
        _service = service;
        _backfillService = backfillService;
        _logger = logger;
    }

    /// <summary>
    /// Enqueue reindex cho toàn bộ course Active + Published hoặc danh sách course được chỉ định.
    /// Không gọi AIModule trong request; CourseManagement worker xử lý outbox bất đồng bộ.
    /// </summary>
    [HttpPost("admin/reindex/courses")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    [ProducesResponseType(typeof(AiReindexBackfillResponse), StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ReindexCourses(
        [FromBody] AiReindexBackfillRequest? request,
        CancellationToken cancellationToken)
    {
        var requestId = Activity.Current?.TraceId.ToString() ?? HttpContext.TraceIdentifier;
        try
        {
            var response = await _backfillService.EnqueueAsync(
                request ?? new AiReindexBackfillRequest(), requestId, cancellationToken);
            return Accepted(response);
        }
        catch (AiReindexBackfillException exception)
        {
            return StatusCode(exception.StatusCode, new { code = exception.Code, message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "AI course reindex backfill failed");
            return StatusCode(503, new { code = "AI_UNAVAILABLE", message = "AI reindex is unavailable." });
        }
    }

    [HttpGet("courses/{courseId:int}/assistant/readiness")]
    [ProducesResponseType(typeof(AiAssistantReadinessResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Readiness(
        int courseId,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { code = "AI_UNAUTHORIZED", message = "Authenticated user is required." });

        try
        {
            return Ok(await _service.GetReadinessAsync(userId, courseId, cancellationToken));
        }
        catch (AiAssistantException exception)
        {
            return StatusCode(exception.StatusCode, new { code = exception.Code, message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "AI assistant readiness request failed for course {CourseId}", courseId);
            return StatusCode(503, new { code = "AI_UNAVAILABLE", message = "AI service is unavailable." });
        }
    }

    [HttpPost("courses/{courseId:int}/assistant/messages")]
    public async Task<IActionResult> Answer(
        int courseId,
        [FromBody] AiAssistantRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { code = "AI_UNAUTHORIZED", message = "Authenticated user is required." });

        var requestId = Activity.Current?.TraceId.ToString() ?? HttpContext.TraceIdentifier;
        try
        {
            var response = await _service.AnswerAsync(
                userId,
                courseId,
                request,
                requestId,
                cancellationToken);
            return Ok(response);
        }
        catch (AiAssistantException exception)
        {
            return StatusCode(exception.StatusCode, new { code = exception.Code, message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "AI assistant request failed for course {CourseId}", courseId);
            return StatusCode(503, new { code = "AI_UNAVAILABLE", message = "AI service is unavailable." });
        }
    }

    [HttpGet("courses/{courseId:int}/assistant/messages")]
    public async Task<IActionResult> History(
        int courseId,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized(new { code = "AI_UNAUTHORIZED", message = "Authenticated user is required." });

        var requestId = Activity.Current?.TraceId.ToString() ?? HttpContext.TraceIdentifier;
        try
        {
            var response = await _service.GetHistoryAsync(
                userId,
                courseId,
                requestId,
                cancellationToken);
            return Ok(response);
        }
        catch (AiAssistantException exception)
        {
            return StatusCode(exception.StatusCode, new { code = exception.Code, message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "AI assistant history request failed for course {CourseId}", courseId);
            return StatusCode(503, new { code = "AI_UNAVAILABLE", message = "AI service is unavailable." });
        }
    }
}
