using System.Diagnostics;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    private readonly ILogger<AiAssistantController> _logger;

    public AiAssistantController(IAiAssistantService service, ILogger<AiAssistantController> logger)
    {
        _service = service;
        _logger = logger;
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
