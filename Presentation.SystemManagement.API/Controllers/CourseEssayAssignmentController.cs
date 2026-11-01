using System.Security.Claims;
using AutoMapper;
using Microsoft.Extensions.Localization;
using Npgsql;
using Presentation.Context.DTOs.CourseEssayAssignment;
using Presentation.Context.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;
using Presentation.Common.Interfaces;
using Presentation.Models;
using Presentation.Models.Configurations;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers;

/// <summary>
/// Quản lý đề tự luận của khóa học cấp chứng chỉ.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize]
public sealed class CourseEssayAssignmentController : ControllerBase
{
    private readonly ILogger<CourseEssayAssignmentController> _logger;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer _localizer;
    private readonly ICourseEssayAssignmentService _assignments;
    private readonly ICourseEssaySubmissionService _submissions;
    private readonly ICourseService _courses;
    private readonly IEnrollmentService _enrollments;
    private readonly ISupabaseService _storage;
    private readonly IDocumentFileValidator _validator;
    private readonly IOptions<SupabaseConfiguration> _storageOptions;

    public CourseEssayAssignmentController(
        ILogger<CourseEssayAssignmentController> logger,
        IMapper mapper,
        IStringLocalizerFactory localizerFactory,
        ICourseEssayAssignmentService assignments,
        ICourseEssaySubmissionService submissions,
        ICourseService courses,
        IEnrollmentService enrollments,
        ISupabaseService storage,
        IDocumentFileValidator validator,
        IOptions<SupabaseConfiguration> storageOptions)
    {
        _logger = logger;
        _mapper = mapper;
        _localizer = localizerFactory.Create("CourseEssayAssignmentController", "Presentation.SystemManagement.API");
        _assignments = assignments;
        _submissions = submissions;
        _courses = courses;
        _enrollments = enrollments;
        _storage = storage;
        _validator = validator;
        _storageOptions = storageOptions;
    }

    /// <summary>
    /// Xem đề theo mã đề.
    /// </summary>
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        try
        {
            var assignment = Find(id);
            if (assignment is null) return NotFound(_localizer["assignment_not_found"].Value);
            return CanRead(assignment.CourseId) ? Ok(_mapper.Map<CourseEssayAssignmentVM>(assignment)) : Forbid();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Course essay assignment action GetById failed");
            return StatusCode(500, _localizer["interal_server_error"].Value);
        }
    }

    /// <summary>
    /// Xem đề theo mã khóa học.
    /// </summary>
    [HttpGet("course/{courseId:int}")]
    public IActionResult GetByCourse(int courseId)
    {
        try
        {
            var assignment = _assignments.GetMany(x => x.CourseId == courseId && x.Status != GeneralStatus.Deleted)
                .AsNoTracking().FirstOrDefault();
            if (assignment is null) return NotFound(_localizer["assignment_not_found"].Value);
            return CanRead(courseId) ? Ok(_mapper.Map<CourseEssayAssignmentVM>(assignment)) : Forbid();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Course essay assignment action GetByCourse failed");
            return StatusCode(500, _localizer["interal_server_error"].Value);
        }
    }

    /// <summary>
    /// Tạo đề trước khi upload tệp.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = AuthorizePolicies.InstructorOnly)]
    public IActionResult Create([FromBody] CourseEssayAssignmentCreate request)
    {
        try
        {
            if (request is null || request.CourseId <= 0 || string.IsNullOrWhiteSpace(request.Name)
                || request.Name.Length > 255) return BadRequest(_localizer["invalid_request"].Value);
            var course = _courses.GetById(request.CourseId);
            if (course is null || course.Status != GeneralStatus.Active || !course.HasCertificate) return BadRequest(_localizer["course_not_eligible"].Value);
            if (course.CreatorId != CurrentUserId()) return Forbid();
            if (_assignments.GetMany(x => x.CourseId == request.CourseId && x.Status != GeneralStatus.Deleted).Any())
                return Conflict(_localizer["assignment_exists"].Value);
            var now = DateTime.UtcNow;
            var assignment = new CourseEssayAssignment
            {
                CourseId = request.CourseId,
                Name = request.Name.Trim(),
                Description = request.Description?.Trim(),
                PublicUrl = null,
                StoragePath = null,
                Status = GeneralStatus.Active,
                CreatedBy = CurrentUserId(),
                CreatedAt = now,
                UpdatedAt = now
            };
            _assignments.Add(assignment);
            _assignments.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = assignment.Id }, _mapper.Map<CourseEssayAssignmentVM>(assignment));
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException postgres
            && postgres.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            _logger.LogWarning(exception, "Duplicate essay assignment for course {CourseId}", request.CourseId);
            return Conflict(_localizer["assignment_exists"].Value);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Could not create essay assignment for course {CourseId}", request?.CourseId);
            return StatusCode(500, _localizer["interal_server_error"].Value);
        }
    }

    /// <summary>
    /// Sửa tên và mô tả đề.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthorizePolicies.InstructorOnly)]
    public IActionResult Update(int id, [FromBody] CourseEssayAssignmentUpdate request)
    {
        try
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Name) || request.Name.Length > 255)
                return BadRequest(_localizer["invalid_request"].Value);
            var assignment = Find(id);
            if (assignment is null) return NotFound(_localizer["assignment_not_found"].Value);
            if (!OwnsCourse(assignment.CourseId)) return Forbid();
            assignment.Name = request.Name.Trim();
            assignment.Description = request.Description?.Trim();
            assignment.UpdatedAt = DateTime.UtcNow;
            _assignments.Update(assignment);
            _assignments.SaveChanges();
            return Ok(_mapper.Map<CourseEssayAssignmentVM>(assignment));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Course essay assignment action Update failed");
            return StatusCode(500, _localizer["interal_server_error"].Value);
        }
    }

    /// <summary>
    /// Upload hoặc thay tệp đề khi chưa có bài nộp.
    /// </summary>
    [HttpPost("{id:int}/upload")]
    [Consumes("multipart/form-data")]
    [Authorize(Policy = AuthorizePolicies.InstructorOnly)]
    public async Task<IActionResult> UploadEssay(int id, IFormFile file, CancellationToken cancellationToken)
    {
        string? uploadedPath = null;
        try
        {
            var assignment = Find(id);
            if (assignment is null) return NotFound(_localizer["assignment_not_found"].Value);
            if (!OwnsCourse(assignment.CourseId)) return Forbid();
            if (HasSubmissions(id)) return Conflict(_localizer["assignment_has_submissions"].Value);
            var maxBytes = _storageOptions.Value.MaxDocumentBytes > 0
                ? _storageOptions.Value.MaxDocumentBytes : 20L * 1024 * 1024;
            var (valid, errorKey) = _validator.Validate(file, maxBytes);
            if (!valid) return BadRequest(_localizer[errorKey].Value);
            uploadedPath = await _storage.UploadFileAsync(file, $"course-essays/{assignment.CourseId}/{id}", cancellationToken);
            var publicUrl = _storage.GetPublicUrl(uploadedPath);
            if (string.IsNullOrWhiteSpace(publicUrl) || publicUrl.Length > 1000 || uploadedPath.Length > 1000)
                throw new InvalidOperationException("Invalid uploaded file URL or path.");
            if (HasSubmissions(id)) return Conflict(_localizer["assignment_has_submissions"].Value);
            var oldPath = assignment.StoragePath;
            assignment.StoragePath = uploadedPath;
            assignment.PublicUrl = publicUrl;
            assignment.UpdatedAt = DateTime.UtcNow;
            _assignments.Update(assignment);
            _assignments.SaveChanges();
            uploadedPath = null;
            if (!string.IsNullOrEmpty(oldPath)) await TryDeleteFile(oldPath, cancellationToken);
            return Ok(_mapper.Map<CourseEssayAssignmentVM>(assignment));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Essay upload failed for assignment {AssignmentId}", id);
            return StatusCode(500, _localizer["interal_server_error"].Value);
        }
        finally
        {
            if (!string.IsNullOrEmpty(uploadedPath)) await TryDeleteFile(uploadedPath, CancellationToken.None);
        }
    }

    /// <summary>
    /// Xóa mềm đề chưa có bài nộp.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthorizePolicies.InstructorOnly)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var assignment = Find(id);
            if (assignment is null) return NotFound(_localizer["assignment_not_found"].Value);
            if (!OwnsCourse(assignment.CourseId)) return Forbid();
            if (HasSubmissions(id)) return Conflict(_localizer["assignment_has_submissions"].Value);
            assignment.Status = GeneralStatus.Deleted;
            assignment.UpdatedAt = DateTime.UtcNow;
            _assignments.Update(assignment);
            _assignments.SaveChanges();
            if (!string.IsNullOrEmpty(assignment.StoragePath))
                await TryDeleteFile(assignment.StoragePath, cancellationToken);
            return NoContent();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Course essay assignment action Delete failed");
            return StatusCode(500, _localizer["interal_server_error"].Value);
        }
    }

    private CourseEssayAssignment? Find(int id) => id <= 0 ? null : _assignments.GetMany(
        x => x.Id == id && x.Status != GeneralStatus.Deleted).FirstOrDefault();
    private string? CurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);
    private bool OwnsCourse(int courseId) => _courses.GetMany(x => x.Id == courseId
        && x.Status == GeneralStatus.Active && x.CreatorId == CurrentUserId()).Any();
    private bool CanRead(int courseId) => User.IsInRole(SystemRole.Admin.ToRoleName())
        || OwnsCourse(courseId)
        || _enrollments.GetMany(x => x.CourseId == courseId && x.UserId == CurrentUserId()
            && x.Status == GeneralStatus.Active).Any();
    private bool HasSubmissions(int assignmentId) => _submissions.GetMany(
        x => x.AssignmentId == assignmentId).Any();

    private async Task TryDeleteFile(string path, CancellationToken cancellationToken)
    {
        try
        {
            if (!await _storage.DeleteFileAsync(path, cancellationToken))
                _logger.LogWarning("Could not delete essay file {StoragePath}", path);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Could not delete essay file {StoragePath}", path);
        }
    }

}
