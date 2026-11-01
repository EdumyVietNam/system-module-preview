using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.Report;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers;

/// <summary>Student course and exam reports, and Admin resolution.</summary>
[ApiController]
[Route("[controller]")]
[Authorize]
public sealed class ReportController : ControllerBase
{
    public const int MaxContentLength = 5000;
    public const int MaxResolutionNoteLength = 2000;

    private readonly IReportService _reports;
    private readonly IStringLocalizer _localizer;
    private readonly ILogger<ReportController> _logger;

    public ReportController(IReportService reports, IStringLocalizerFactory localizers,
        ILogger<ReportController> logger)
    {
        _reports = reports;
        _localizer = localizers.Create("ReportController", "Presentation.SystemManagement.API");
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReportRequest? request,
        CancellationToken cancellationToken)
    {
        if (request == null || request.CourseId.HasValue == request.ExamId.HasValue
            || request.CourseId is <= 0 || request.ExamId is <= 0)
            return BadRequest(_localizer["invalid_target"].Value);
        if (string.IsNullOrWhiteSpace(request.Content) || request.Content.Trim().Length > MaxContentLength)
            return BadRequest(_localizer["invalid_content"].Value);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        try
        {
            var (report, failure) = await _reports.CreateAsync(userId, request, cancellationToken);
            return failure switch
            {
                ReportCreateFailure.TargetNotFound => NotFound(_localizer["target_not_found"].Value),
                ReportCreateFailure.AccessDenied => StatusCode(403, _localizer["access_denied"].Value),
                _ => StatusCode(201, report)
            };
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to create report");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    [HttpPost("my/Pagination")]
    public async Task<IActionResult> MyPagination([FromBody] MyReportPagingRequest? request,
        CancellationToken cancellationToken)
    {
        if (request == null || !ValidPage(request) || !ValidFilters(request.ReportStatus, request.TargetType))
            return BadRequest(_localizer["invalid_filter"].Value);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
        try
        {
            return Ok(await _reports.GetMyPageAsync(userId, request, cancellationToken));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to page own reports");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        if (id <= 0) return NotFound(_localizer["report_not_found"].Value);
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
        try
        {
            var report = await _reports.GetByIdAsync(id, userId,
                User.IsInRole(SystemRole.Admin.ToRoleName()), cancellationToken);
            return report == null ? NotFound(_localizer["report_not_found"].Value) : Ok(report);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to read report {ReportId}", id);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    [HttpPost("Pagination")]
    [Authorize(Policy = AuthorizePolicies.AdminOnly)]
    public async Task<IActionResult> Pagination([FromBody] ReportPagingRequest? request,
        CancellationToken cancellationToken)
    {
        if (request == null || !ValidPage(request) || !ValidFilters(request.ReportStatus, request.TargetType)
            || request.TargetId is <= 0 || (request.TargetId.HasValue && !request.TargetType.HasValue)
            || request.CreatedFromUtc?.Kind is not (null or DateTimeKind.Utc)
            || request.CreatedToUtc?.Kind is not (null or DateTimeKind.Utc)
            || (request.CreatedFromUtc.HasValue && request.CreatedToUtc.HasValue
                && request.CreatedFromUtc > request.CreatedToUtc))
            return BadRequest(_localizer["invalid_filter"].Value);
        try
        {
            return Ok(await _reports.GetAdminPageAsync(request, cancellationToken));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to page reports");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    [HttpPut("{id:int}/resolve")]
    [Authorize(Policy = AuthorizePolicies.AdminOnly)]
    public async Task<IActionResult> Resolve(int id, [FromBody] ResolveReportRequest? request,
        CancellationToken cancellationToken)
    {
        if (id <= 0) return NotFound(_localizer["report_not_found"].Value);
        if (request == null || string.IsNullOrWhiteSpace(request.ResolutionNote)
            || request.ResolutionNote.Trim().Length > MaxResolutionNoteLength)
            return BadRequest(_localizer["invalid_note"].Value);
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(adminId)) return Unauthorized();
        try
        {
            var (report, failure) = await _reports.ResolveAsync(id, adminId,
                request.ResolutionNote.Trim(), cancellationToken);
            return failure switch
            {
                ReportResolveFailure.NotFound => NotFound(_localizer["report_not_found"].Value),
                ReportResolveFailure.AlreadyResolved => Conflict(_localizer["already_resolved"].Value),
                _ => Ok(report)
            };
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Failed to resolve report {ReportId}", id);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    private static bool ValidPage(PagingRequest request) => request.PageNumber >= 1
        && request.PageSize >= 1 && request.PageSize <= 20
        && request.PageNumber <= int.MaxValue / request.PageSize
        && string.IsNullOrWhiteSpace(request.Keyword)
        && (string.IsNullOrWhiteSpace(request.SortBy)
            || request.SortBy.Equals("createdAt", StringComparison.OrdinalIgnoreCase)
            || request.SortBy.Equals("id", StringComparison.OrdinalIgnoreCase)
            || request.SortBy.Equals("reportStatus", StringComparison.OrdinalIgnoreCase));

    private static bool ValidFilters(ReportStatus? status, ReportTargetType? type) =>
        (!status.HasValue || Enum.IsDefined(status.Value))
        && (!type.HasValue || Enum.IsDefined(type.Value));
}
