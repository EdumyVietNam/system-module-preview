using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.AI;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

/// <summary>Enqueue backfill reindex; CourseManagement worker sẽ gọi AIModule.</summary>
public sealed class AiReindexBackfillService : IAiReindexBackfillService
{
    private const int MaxCourseIds = 1000;
    private readonly ApplicationDbContext _db;

    public AiReindexBackfillService(ApplicationDbContext db) => _db = db;

    public async Task<AiReindexBackfillResponse> EnqueueAsync(
        AiReindexBackfillRequest request,
        string requestId,
        CancellationToken cancellationToken = default)
    {
        var requestedIds = request.CourseIds?
            .Distinct()
            .ToArray();

        if (requestedIds is { Length: > MaxCourseIds })
            throw new AiReindexBackfillException("AI_INVALID_REQUEST", 400, "A maximum of 1000 course ids is allowed.");

        if (requestedIds is not null && requestedIds.Any(id => id <= 0))
            throw new AiReindexBackfillException("AI_INVALID_REQUEST", 400, "Course ids must be positive.");

        var coursesQuery = _db.Courses.AsNoTracking()
            .Where(course => course.Status == GeneralStatus.Active
                && course.BusinessStatus == BusinessStatus.Published);

        if (requestedIds is not null && requestedIds.Length > 0)
            coursesQuery = coursesQuery.Where(course => requestedIds.Contains(course.Id));

        var eligibleIds = await coursesQuery
            .Select(course => course.Id)
            .OrderBy(id => id)
            .ToListAsync(cancellationToken);

        var eligibleSet = eligibleIds.ToHashSet();
        var invalidCount = requestedIds is null
            ? 0
            : requestedIds.Count(id => !eligibleSet.Contains(id));

        if (eligibleIds.Count == 0)
        {
            return new AiReindexBackfillResponse
            {
                RequestId = requestId,
                SkippedInvalid = invalidCount
            };
        }

        // The course worker uses the same transaction advisory lock before inserting
        // an outbox row. Locking in sorted order makes two concurrent backfill calls
        // serialize per course and prevents duplicate pending rows.
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        foreach (var courseId in eligibleIds)
        {
            await _db.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock(214748364, {courseId})",
                cancellationToken);
        }

        var readyIds = await _db.AiCourseIndexes.AsNoTracking()
            .Where(index => eligibleIds.Contains(index.CourseId)
                && index.IsActive
                && index.Status == AiIndexStatus.Ready)
            .Select(index => index.CourseId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var inProgressIds = await _db.AiReindexOutboxes.AsNoTracking()
            .Where(item => eligibleIds.Contains(item.CourseId)
                && (item.Status == "pending" || item.Status == "processing"))
            .Select(item => item.CourseId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var readySet = readyIds.ToHashSet();
        var inProgressSet = inProgressIds.ToHashSet();
        var queueIds = eligibleIds
            .Where(id => !inProgressSet.Contains(id) && (request.Force || !readySet.Contains(id)))
            .Distinct()
            .ToArray();

        if (queueIds.Length > 0)
        {
            var now = DateTime.UtcNow;
            _db.AiReindexOutboxes.AddRange(queueIds.Select(courseId => new AiReindexOutbox
            {
                CourseId = courseId,
                Reason = "manual_backfill",
                Status = "pending",
                AttemptCount = 0,
                NextAttemptAt = now,
                CreatedAt = now
            }));
            await _db.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);

        return new AiReindexBackfillResponse
        {
            RequestId = requestId,
            TotalEligible = eligibleIds.Count,
            Queued = queueIds.Length,
            // A course that already has an active ready index and a pending/processing
            // outbox entry is reported as in progress. Keep the counters disjoint.
            SkippedReady = request.Force ? 0 : readySet.Except(inProgressSet).Count(),
            SkippedInProgress = inProgressSet.Count,
            SkippedInvalid = invalidCount
        };
    }
}

public sealed class AiReindexBackfillException : Exception
{
    public AiReindexBackfillException(string code, int statusCode, string message)
        : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }

    public string Code { get; }
    public int StatusCode { get; }
}
