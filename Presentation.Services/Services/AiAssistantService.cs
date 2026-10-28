using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.AI;
using Presentation.Models;
using Presentation.Services.Clients;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public sealed class AiAssistantService : IAiAssistantService
{
    private readonly ApplicationDbContext _db;
    private readonly IAiModuleClient _client;

    public AiAssistantService(ApplicationDbContext db, IAiModuleClient client)
    {
        _db = db;
        _client = client;
    }

    public async Task<AiAssistantReadinessResponse> GetReadinessAsync(
        string userId,
        int courseId,
        CancellationToken cancellationToken = default)
    {
        await EnsureAccessAsync(userId, courseId, cancellationToken);

        var index = await _db.AiCourseIndexes.AsNoTracking()
            .Where(item => item.CourseId == courseId && item.IsActive)
            .OrderByDescending(item => item.UpdatedAt)
            .Select(item => new { item.Status, item.IsActive, item.UpdatedAt })
            .FirstOrDefaultAsync(cancellationToken);
        var outbox = await _db.AiReindexOutboxes.AsNoTracking()
            .Where(item => item.CourseId == courseId)
            .OrderByDescending(item => item.Id)
            .Select(item => new { item.Status, item.CreatedAt })
            .FirstOrDefaultAsync(cancellationToken);
        var aiModuleAvailable = await _client.CheckReadinessAsync(cancellationToken);

        var status = outbox?.Status?.ToLowerInvariant() switch
        {
            "pending" => "pending",
            "processing" => "processing",
            _ when index is not null => index.Status.ToString().ToLowerInvariant(),
            "failed" => "failed",
            _ => "never_indexed"
        };

        return new AiAssistantReadinessResponse
        {
            CourseId = courseId,
            CanChat = index?.IsActive == true
                && index.Status == AiIndexStatus.Ready
                && aiModuleAvailable,
            Status = status,
            UpdatedAt = index?.UpdatedAt ?? outbox?.CreatedAt
        };
    }

    public async Task<AiAssistantResponse> AnswerAsync(
        string userId,
        int courseId,
        AiAssistantRequest request,
        string requestId,
        CancellationToken cancellationToken = default)
    {
        if (courseId <= 0)
            throw new AiAssistantException("AI_INVALID_REQUEST", 400, "Course id must be positive.");
        if (string.IsNullOrWhiteSpace(request.Question))
            throw new AiAssistantException("AI_INVALID_REQUEST", 400, "Question is required.");

        var userActive = await _db.Users.AsNoTracking().AnyAsync(
            user => user.Id == userId && user.Status == GeneralStatus.Active,
            cancellationToken);
        if (!userActive)
            throw new AiAssistantException("AI_USER_INACTIVE", 403, "User is not active.");

        var courseExists = await _db.Courses.AsNoTracking().AnyAsync(
            course => course.Id == courseId && course.Status != GeneralStatus.Deleted,
            cancellationToken);
        if (!courseExists)
            throw new AiAssistantException("AI_COURSE_NOT_FOUND", 404, "Course was not found.");

        var enrolled = await _db.Enrollments.AsNoTracking().AnyAsync(
            enrollment => enrollment.UserId == userId
                && enrollment.CourseId == courseId
                && enrollment.Status == GeneralStatus.Active,
            cancellationToken);
        if (!enrolled)
            throw new AiAssistantException("AI_ENROLLMENT_REQUIRED", 403, "Active enrollment is required.");

        try
        {
            var response = await _client.AnswerAsync(
                courseId,
                new AiModuleAnswerRequest
                {
                    UserId = userId,
                    Question = request.Question.Trim(),
                    SessionId = request.SessionId
                },
                requestId,
                cancellationToken);
            return new AiAssistantResponse
            {
                CourseId = response.CourseId,
                SessionId = response.SessionId,
                SessionReset = response.SessionReset,
                Answer = response.Answer,
                AnswerBasis = response.AnswerBasis,
                Sources = response.Sources
            };
        }
        catch (AiModuleClientException exception)
        {
            throw new AiAssistantException(exception.Code, exception.StatusCode, exception.Message);
        }
    }

    public async Task<AiAssistantHistoryResponse> GetHistoryAsync(
        string userId,
        int courseId,
        string requestId,
        CancellationToken cancellationToken = default)
    {
        await EnsureAccessAsync(userId, courseId, cancellationToken);
        try
        {
            var response = await _client.GetHistoryAsync(courseId, userId, requestId, cancellationToken);
            return new AiAssistantHistoryResponse
            {
                CourseId = response.CourseId,
                SessionId = response.SessionId,
                Items = response.Items.Select(item => new AiAssistantHistoryItem
                {
                    Id = item.Id,
                    Question = item.Question,
                    Answer = item.Answer,
                    AnswerBasis = item.AnswerBasis,
                    Sources = item.Sources,
                    CreatedAt = item.CreatedAt
                }).ToList()
            };
        }
        catch (AiModuleClientException exception)
        {
            throw new AiAssistantException(exception.Code, exception.StatusCode, exception.Message);
        }
    }

    private async Task EnsureAccessAsync(string userId, int courseId, CancellationToken cancellationToken)
    {
        if (courseId <= 0)
            throw new AiAssistantException("AI_INVALID_REQUEST", 400, "Course id must be positive.");

        var userActive = await _db.Users.AsNoTracking().AnyAsync(
            user => user.Id == userId && user.Status == GeneralStatus.Active,
            cancellationToken);
        if (!userActive)
            throw new AiAssistantException("AI_USER_INACTIVE", 403, "User is not active.");

        var courseExists = await _db.Courses.AsNoTracking().AnyAsync(
            course => course.Id == courseId && course.Status != GeneralStatus.Deleted,
            cancellationToken);
        if (!courseExists)
            throw new AiAssistantException("AI_COURSE_NOT_FOUND", 404, "Course was not found.");

        var enrolled = await _db.Enrollments.AsNoTracking().AnyAsync(
            enrollment => enrollment.UserId == userId
                && enrollment.CourseId == courseId
                && enrollment.Status == GeneralStatus.Active,
            cancellationToken);
        if (!enrolled)
            throw new AiAssistantException("AI_ENROLLMENT_REQUIRED", 403, "Active enrollment is required.");
    }
}

public sealed class AiAssistantException : Exception
{
    public AiAssistantException(string code, int statusCode, string message)
        : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }

    public string Code { get; }
    public int StatusCode { get; }
}
