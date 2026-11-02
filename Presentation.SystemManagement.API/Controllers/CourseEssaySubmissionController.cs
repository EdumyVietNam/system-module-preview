using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Npgsql;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;
using Presentation.Common.Interfaces;
using Presentation.Context.DTOs.CourseEssaySubmission;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Models.Configurations;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers;

/// <summary>Nhận bài tự luận và ghi nhận kết quả chấm của giảng viên.</summary>
[ApiController]
[Route("[controller]")]
[Authorize]
public sealed class CourseEssaySubmissionController : ControllerBase
{
    private readonly ILogger<CourseEssaySubmissionController> _logger;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer _localizer;
    private readonly ICourseEssaySubmissionService _submissions;
    private readonly ICourseEssayAssignmentService _assignments;
    private readonly ICourseService _courses;
    private readonly IEnrollmentService _enrollments;
    private readonly ISupabaseService _storage;
    private readonly IDocumentFileValidator _validator;
    private readonly IOptions<SupabaseConfiguration> _storageOptions;

    public CourseEssaySubmissionController(
        ILogger<CourseEssaySubmissionController> logger,
        IMapper mapper,
        IStringLocalizerFactory localizerFactory,
        ICourseEssaySubmissionService submissions,
        ICourseEssayAssignmentService assignments,
        ICourseService courses,
        IEnrollmentService enrollments,
        ISupabaseService storage,
        IDocumentFileValidator validator,
        IOptions<SupabaseConfiguration> storageOptions)
    {
        _logger = logger;
        _mapper = mapper;
        _localizer = localizerFactory.Create("CourseEssaySubmissionController", "Presentation.SystemManagement.API");
        _submissions = submissions;
        _assignments = assignments;
        _courses = courses;
        _enrollments = enrollments;
        _storage = storage;
        _validator = validator;
        _storageOptions = storageOptions;
    }

    /// <summary>Xem chi tiết bài nộp của học viên hoặc khóa học mình quản lý.</summary>
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        try
        {
            var submission = _submissions.GetMany(x => x.Id == id && x.Status != GeneralStatus.Deleted).Include(x => x.Student).Include(x => x.Assignment).FirstOrDefault();
            if (submission is null) return NotFound(_localizer["submission_not_found"].Value);
            var assignment = FindAssignment(submission.AssignmentId);
            if (assignment is null) return NotFound(_localizer["assignment_not_found"].Value);
            if (submission.StudentId != CurrentUserId() && !CanManage(assignment.CourseId)) return Forbid();
            return Ok(_mapper.Map<CourseEssaySubmissionVM>(submission));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not read essay submission {SubmissionId}", id);
            return ServerError();
        }
    }

    /// <summary>Upload bài làm và lưu một lần nộp mới.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CourseEssaySubmissionCreate request, CancellationToken cancellationToken)
    {
        string? uploadedPath = null;
        try
        {
            if (request is null || request.AssignmentId <= 0) return BadRequest(_localizer["invalid_request"].Value);
            var assignment = FindAssignment(request.AssignmentId);
            if (assignment is null || string.IsNullOrWhiteSpace(assignment.PublicUrl))
                return BadRequest(_localizer["assignment_unavailable"].Value);
            var course = _courses.GetById(assignment.CourseId);
            if (course is null || course.Status != GeneralStatus.Active) return BadRequest(_localizer["assignment_unavailable"].Value);
            var userId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
            if (!_enrollments.GetMany(x => x.CourseId == assignment.CourseId && x.UserId == userId
                && x.Status == GeneralStatus.Active).Any()) return Forbid();
            var previous = _submissions.GetMany(x => x.AssignmentId == assignment.Id && x.StudentId == userId
                && x.Status != GeneralStatus.Deleted).OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id).FirstOrDefault();
            if (previous is not null && previous.GradingResult != EssayGradingResult.Failed)
                return Conflict(_localizer["resubmission_blocked"].Value);
            var maxBytes = _storageOptions.Value.MaxDocumentBytes > 0
                ? _storageOptions.Value.MaxDocumentBytes : 20L * 1024 * 1024;
            var (valid, errorKey) = _validator.Validate(request.File!, maxBytes);
            if (!valid) return BadRequest(_localizer[errorKey].Value);
            uploadedPath = await _storage.UploadFileAsync(request.File!,
                $"course-essay-submissions/{assignment.CourseId}/{assignment.Id}/{userId}", cancellationToken);
            var publicUrl = _storage.GetPublicUrl(uploadedPath);
            if (string.IsNullOrWhiteSpace(publicUrl) || publicUrl.Length > 1000)
                throw new InvalidOperationException("Invalid uploaded file URL.");
            var submission = new CourseEssaySubmission
            {
                AssignmentId = assignment.Id,
                StudentId = userId,
                SubmissionUrl = publicUrl,
                GradingResult = EssayGradingResult.Pending,
                Status = GeneralStatus.Active,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            };
            _submissions.Add(submission);
            _submissions.SaveChanges();
            uploadedPath = null;
            return CreatedAtAction(nameof(GetById), new { id = submission.Id }, _mapper.Map<CourseEssaySubmissionVM>(ReadSubmission(submission.Id)));
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException postgres
            && postgres.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            _logger.LogWarning(exception, "Duplicate pending essay submission");
            return Conflict(_localizer["resubmission_blocked"].Value);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not create essay submission");
            return ServerError();
        }
        finally
        {
            if (uploadedPath is not null) await TryDeleteUploadedFile(uploadedPath);
        }
    }

    /// <summary>Học viên xem các lần nộp của mình.</summary>
    [HttpPost("my/Pagination")]
    public IActionResult MyPagination([FromBody] CourseEssaySubmissionPagingRequest request)
    {
        try
        {
            if (!ValidPaging(request)) return BadRequest(_localizer["invalid_request"].Value);
            var userId = CurrentUserId();
            if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
            var query = _submissions.GetMany(x => x.StudentId == userId && x.Status != GeneralStatus.Deleted).AsNoTracking();
            if (request.CourseId.HasValue)
            {
                var assignmentIds = _assignments.GetMany(x => x.CourseId == request.CourseId.Value).Select(x => x.Id);
                query = query.Where(x => assignmentIds.Contains(x.AssignmentId));
            }
            if (request.GradingResult.HasValue) query = query.Where(x => x.GradingResult == request.GradingResult.Value);
            return Ok(Page(query, request));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not list student essay submissions");
            return ServerError();
        }
    }

    /// <summary>Giảng viên xem bài nộp thuộc khóa học mình sở hữu; admin được xem.</summary>
    [HttpPost("Pagination")]
    [Authorize(Policy = AuthorizePolicies.AdminOrInstructor)]
    public IActionResult Pagination([FromBody] CourseEssaySubmissionPagingRequest request)
    {
        try
        {
            if (!ValidPaging(request)) return BadRequest(_localizer["invalid_request"].Value);
            var courseIds = _courses.GetMany(x => x.Status == GeneralStatus.Active
                && (User.IsInRole(SystemRole.Admin.ToRoleName()) || x.CreatorId == CurrentUserId()))
                .Select(x => x.Id);
            if (request.CourseId.HasValue) courseIds = courseIds.Where(x => x == request.CourseId.Value);
            var assignmentIds = _assignments.GetMany(x => x.Status != GeneralStatus.Deleted
                && courseIds.Contains(x.CourseId)).Select(x => x.Id);
            var query = _submissions.GetMany(x => x.Status != GeneralStatus.Deleted
                && assignmentIds.Contains(x.AssignmentId)).AsNoTracking();
            if (request.GradingResult.HasValue) query = query.Where(x => x.GradingResult == request.GradingResult.Value);
            return Ok(Page(query, request));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not list instructor essay submissions");
            return ServerError();
        }
    }

    /// <summary>Giảng viên chấm một bài đang chờ chấm.</summary>
    [HttpPut("{id:int}/grade")]
    [Authorize(Policy = AuthorizePolicies.InstructorOnly)]
    public IActionResult Grade(int id, [FromBody] CourseEssaySubmissionGrade request)
    {
        try
        {
            if (request is null || request.GradingResult is not (EssayGradingResult.Passed or EssayGradingResult.Failed)
                || request.Score is < 0 or > 10) return BadRequest(_localizer["invalid_grade"].Value);
            var submission = _submissions.GetMany(x => x.Id == id && x.Status != GeneralStatus.Deleted).Include(x => x.Student).Include(x => x.Assignment).FirstOrDefault();
            if (submission is null) return NotFound(_localizer["submission_not_found"].Value);
            var assignment = FindAssignment(submission.AssignmentId);
            if (assignment is null) return NotFound(_localizer["assignment_not_found"].Value);
            if (!OwnsCourse(assignment.CourseId)) return Forbid();
            if (submission.GradingResult != EssayGradingResult.Pending)
                return Conflict(_localizer["already_graded"].Value);
            var gradedAt = DateTime.UtcNow;
            var gradedBy = CurrentUserId();
            var note = request.GradingNote?.Trim();
            var changed = _submissions.GetMany(x => x.Id == id && x.GradingResult == EssayGradingResult.Pending)
                .ExecuteUpdate(update => update
                    .SetProperty(x => x.GradingResult, request.GradingResult)
                    .SetProperty(x => x.Score, request.Score)
                    .SetProperty(x => x.GradingNote, note)
                    .SetProperty(x => x.GradedBy, gradedBy)
                    .SetProperty(x => x.GradedAt, gradedAt)
                    .SetProperty(x => x.UpdatedAt, gradedAt));
            if (changed == 0) return Conflict(_localizer["already_graded"].Value);
            var graded = ReadSubmission(id);
            return Ok(_mapper.Map<CourseEssaySubmissionVM>(graded));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not grade essay submission {SubmissionId}", id);
            return ServerError();
        }
    }

    private CourseEssaySubmission ReadSubmission(int id) => _submissions.GetMany(x => x.Id == id)
        .AsNoTracking().Include(x => x.Student).Include(x => x.Assignment).First();

    private CourseEssayAssignment? FindAssignment(int id) => _assignments.GetMany(x => x.Id == id
        && x.Status != GeneralStatus.Deleted).FirstOrDefault();
    private string? CurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
    private bool OwnsCourse(int courseId) => _courses.GetMany(x => x.Id == courseId
        && x.Status == GeneralStatus.Active && x.CreatorId == CurrentUserId()).Any();
    private bool CanManage(int courseId) => User.IsInRole(SystemRole.Admin.ToRoleName()) || OwnsCourse(courseId);
    private IActionResult ServerError() => StatusCode(500, _localizer["interal_server_error"].Value);
    private static bool ValidPaging(CourseEssaySubmissionPagingRequest? request) => request is not null
        && request.PageNumber > 0 && (!request.CourseId.HasValue || request.CourseId.Value > 0)
        && (!request.GradingResult.HasValue || Enum.IsDefined(request.GradingResult.Value));
    private PagingResponse<CourseEssaySubmissionVM> Page(IQueryable<CourseEssaySubmission> query,
        CourseEssaySubmissionPagingRequest request) => new()
    {
        Records = _mapper.Map<List<CourseEssaySubmissionVM>>(query.OrderByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id).Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize).Include(x => x.Student).Include(x => x.Assignment).ToList()),
        TotalRecords = query.Count(),
        PageNumber = request.PageNumber
    };

    private async Task TryDeleteUploadedFile(string path)
    {
        try
        {
            if (!await _storage.DeleteFileAsync(path, CancellationToken.None))
                _logger.LogWarning("Could not clean up uploaded essay file {Path}", path);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Could not clean up uploaded essay file {Path}", path);
        }
    }
}
