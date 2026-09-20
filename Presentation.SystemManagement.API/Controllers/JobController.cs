using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Services.Jobs;

namespace Presentation.SystemManagement.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public sealed class JobController : ControllerBase
{
    private readonly JobProgressTracker _tracker;
    private readonly ILogger<JobController> _logger;
    private readonly IStringLocalizer _localizer;

    public JobController(
        JobProgressTracker tracker,
        ILogger<JobController> logger,
        IStringLocalizerFactory localizerFactory)
    {
        _tracker = tracker;
        _logger = logger;
        _localizer = localizerFactory.Create("JobController", "Presentation.SystemManagement.API");
    }

    /// <summary>
    /// Theo dõi trạng thái job được xử lý bởi System module.
    /// </summary>
    [HttpGet("[action]/{jobId}")]
    public IActionResult TrackingProgress(string jobId)
    {
        try
        {
            var progress = _tracker.GetProgress(jobId);
            if (progress is null)
                return NotFound(_localizer["job_not_found"].Value);

            return Ok(new
            {
                jobId = progress.JobId,
                type = progress.JobType,
                status = progress.Status.ToString(),
                createdAt = progress.CreatedAt,
                completedAt = progress.CompletedAt,
                error = progress.ErrorMessage
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get progress for job {JobId}", jobId);
            return StatusCode(StatusCodes.Status500InternalServerError, _localizer["internal_server_error"].Value);
        }
    }
}
