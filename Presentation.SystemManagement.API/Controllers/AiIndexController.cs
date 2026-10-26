using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.AI;
using Presentation.Context.DTOs.Pagination;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;

namespace Presentation.SystemManagement.API.Controllers;

/// <summary>
/// API quản trị tình trạng index AI của các khóa học.
/// </summary>
[ApiController]
[Route("ai/admin/indexes")]
[Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
public sealed class AiIndexController : ControllerBase
{
    private readonly IAiIndexStatusService _service;
    private readonly ILogger<AiIndexController> _logger;

    public AiIndexController(
        IAiIndexStatusService service,
        ILogger<AiIndexController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet("summary")]
    [ProducesResponseType(typeof(AiIndexStatusSummaryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetSummary(
        [FromQuery] string? scope,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _service.GetSummaryAsync(scope, cancellationToken));
        }
        catch (AiIndexStatusException exception)
        {
            return StatusCode(exception.StatusCode, new { code = exception.Code, message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "AI index summary failed");
            return StatusCode(503, new { code = "AI_UNAVAILABLE", message = "AI index status is unavailable." });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagingResponse<AiIndexCourseStatusItem>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetPage(
        [FromQuery] AiIndexStatusQuery query,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _service.GetPageAsync(query, cancellationToken));
        }
        catch (AiIndexStatusException exception)
        {
            return StatusCode(exception.StatusCode, new { code = exception.Code, message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "AI index status list failed");
            return StatusCode(503, new { code = "AI_UNAVAILABLE", message = "AI index status is unavailable." });
        }
    }

    [HttpGet("{courseId:int}")]
    [ProducesResponseType(typeof(AiIndexCourseStatusItem), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetCourse(
        int courseId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetCourseAsync(courseId, cancellationToken);
            return result is null ? NotFound() : Ok(result);
        }
        catch (AiIndexStatusException exception)
        {
            return StatusCode(exception.StatusCode, new { code = exception.Code, message = exception.Message });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "AI index status detail failed for course {CourseId}", courseId);
            return StatusCode(503, new { code = "AI_UNAVAILABLE", message = "AI index status is unavailable." });
        }
    }
}
