using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.AI;
using Presentation.Context.DTOs.Pagination;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

/// <summary>Đọc tổng quan và trạng thái vận hành index AI theo từng course.</summary>
public sealed class AiIndexStatusService : IAiIndexStatusService
{
    private static readonly HashSet<string> AllowedOverallStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "ready", "pending", "processing", "building", "failed", "interrupted", "never_indexed"
    };

    private static readonly HashSet<string> AllowedOutboxStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "pending", "processing", "succeeded", "failed"
    };

    private readonly ApplicationDbContext _db;

    public AiIndexStatusService(ApplicationDbContext db) => _db = db;

    public async Task<AiIndexStatusSummaryResponse> GetSummaryAsync(
        string? scope,
        CancellationToken cancellationToken = default)
    {
        var normalizedScope = NormalizeScope(scope);
        var snapshots = await BuildSnapshotsAsync(
            CreateCourseQuery(normalizedScope), cancellationToken);
        var statuses = snapshots.Select(x => x.Status).ToList();
        var updateTimes = snapshots
            .Select(x => x.IndexUpdatedAt ?? x.LatestOutbox?.CreatedAt ?? x.LatestJob?.CreatedAt)
            .Where(x => x.HasValue)
            .Select(x => x!.Value)
            .ToList();

        return new AiIndexStatusSummaryResponse
        {
            Scope = normalizedScope,
            TotalCourses = statuses.Count,
            Ready = statuses.Count(x => x == "ready"),
            Pending = statuses.Count(x => x == "pending"),
            Processing = statuses.Count(x => x == "processing"),
            Building = statuses.Count(x => x == "building"),
            Failed = statuses.Count(x => x == "failed"),
            Interrupted = statuses.Count(x => x == "interrupted"),
            NeverIndexed = statuses.Count(x => x == "never_indexed"),
            LastUpdatedAt = updateTimes.Count == 0 ? null : updateTimes.Max()
        };
    }

    public async Task<PagingResponse<AiIndexCourseStatusItem>> GetPageAsync(
        AiIndexStatusQuery query,
        CancellationToken cancellationToken = default)
    {
        var normalizedScope = NormalizeScope(query.Scope);
        ValidateFilters(query);

        var snapshots = await BuildSnapshotsAsync(
            CreateCourseQuery(normalizedScope, query.CourseId, query.Keyword), cancellationToken);

        var filtered = snapshots.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(query.Status))
            filtered = filtered.Where(x => string.Equals(x.Status, query.Status.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(query.OutboxStatus))
            filtered = filtered.Where(x => string.Equals(
                x.LatestOutbox?.Status, query.OutboxStatus.Trim(), StringComparison.OrdinalIgnoreCase));

        var page = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);
        var ordered = filtered
            .OrderByDescending(x => x.IndexUpdatedAt ?? x.LatestOutbox?.CreatedAt ?? x.LatestJob?.CreatedAt)
            .ThenBy(x => x.CourseTitle)
            .ThenBy(x => x.CourseId)
            .ToList();

        return new PagingResponse<AiIndexCourseStatusItem>
        {
            PageNumber = page,
            TotalRecords = ordered.Count,
            Records = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList()
        };
    }

    public async Task<AiIndexCourseStatusItem?> GetCourseAsync(
        int courseId,
        CancellationToken cancellationToken = default)
    {
        if (courseId <= 0)
            throw new AiIndexStatusException("AI_INVALID_REQUEST", 400, "Course id must be positive.");

        var snapshots = await BuildSnapshotsAsync(
            CreateCourseQuery("all", courseId), cancellationToken);
        return snapshots.SingleOrDefault();
    }

    private IQueryable<Course> CreateCourseQuery(
        string scope,
        int? courseId = null,
        string? keyword = null)
    {
        var query = _db.Courses.AsNoTracking()
            .Where(course => course.Status != GeneralStatus.Deleted);

        if (scope.Equals("active-published", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(course => course.Status == GeneralStatus.Active
                && course.BusinessStatus == BusinessStatus.Published);
        }

        if (courseId.HasValue)
            query = query.Where(course => course.Id == courseId.Value);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var normalizedKeyword = keyword.Trim();
            query = query.Where(course => EF.Functions.ILike(course.Title, $"%{normalizedKeyword}%"));
        }

        return query;
    }

    private async Task<List<AiIndexCourseStatusItem>> BuildSnapshotsAsync(
        IQueryable<Course> courseQuery,
        CancellationToken cancellationToken)
    {
        var courses = await courseQuery
            .Select(course => new CourseSnapshot(course.Id, course.Title, course.Status, course.BusinessStatus))
            .ToListAsync(cancellationToken);
        if (courses.Count == 0)
            return new List<AiIndexCourseStatusItem>();

        var courseIds = courses.Select(x => x.CourseId).ToArray();
        var indexes = await _db.AiCourseIndexes.AsNoTracking()
            .Where(index => courseIds.Contains(index.CourseId) && index.IsActive)
            .Select(index => new IndexSnapshot(
                index.CourseId, index.GenerationId, index.Status, index.IsActive, index.UpdatedAt))
            .ToListAsync(cancellationToken);

        var outboxes = await _db.AiReindexOutboxes.AsNoTracking()
            .Where(item => courseIds.Contains(item.CourseId))
            .OrderByDescending(item => item.Id)
            .Select(item => new OutboxSnapshot(
                item.Id, item.CourseId, item.Status, item.Reason, item.AttemptCount,
                item.NextAttemptAt, item.LeaseUntil, item.RemoteJobId, item.RemoteGenerationId,
                item.LastError, item.CreatedAt, item.CompletedAt))
            .ToListAsync(cancellationToken);

        var jobs = await _db.AiReindexJobs.AsNoTracking()
            .Where(job => courseIds.Contains(job.CourseId))
            .OrderByDescending(job => job.CreatedAt)
            .Select(job => new JobSnapshot(
                job.Id, job.CourseId, job.Status, job.SourceCount, job.ChunkCount,
                job.CreatedAt, job.StartedAt, job.FinishedAt, job.ErrorCode))
            .ToListAsync(cancellationToken);

        var activeGenerationIds = indexes
            .Select(x => new { x.CourseId, x.GenerationId })
            .ToList();
        var chunkCounts = activeGenerationIds.Count == 0
            ? new Dictionary<(int CourseId, Guid GenerationId), int>()
            : (await _db.AiChunks.AsNoTracking()
                .Where(chunk => courseIds.Contains(chunk.CourseId))
                .GroupBy(chunk => new { chunk.CourseId, chunk.GenerationId })
                .Select(group => new
                {
                    group.Key.CourseId,
                    group.Key.GenerationId,
                    Count = group.Count()
                })
                .ToListAsync(cancellationToken))
                .ToDictionary(x => (x.CourseId, x.GenerationId), x => x.Count);

        return courses.Select(course =>
        {
            var index = indexes.FirstOrDefault(x => x.CourseId == course.CourseId);
            var outbox = outboxes.FirstOrDefault(x => x.CourseId == course.CourseId);
            var job = jobs.FirstOrDefault(x => x.CourseId == course.CourseId);
            var chunkCount = index is null
                ? 0
                : chunkCounts.GetValueOrDefault((index.CourseId, index.GenerationId));

            return new AiIndexCourseStatusItem
            {
                CourseId = course.CourseId,
                CourseTitle = course.CourseTitle,
                CourseStatus = (int)course.CourseStatus,
                BusinessStatus = (int)course.BusinessStatus,
                Status = ResolveOverallStatus(index, outbox),
                GenerationId = index?.GenerationId,
                IsActive = index?.IsActive ?? false,
                IndexStatus = index?.Status.ToString().ToLowerInvariant(),
                IndexUpdatedAt = index?.UpdatedAt,
                ChunkCount = chunkCount,
                LatestJob = job is null ? null : new AiIndexLatestJob
                {
                    Id = job.Id,
                    Status = job.Status.ToString().ToLowerInvariant(),
                    SourceCount = job.SourceCount,
                    ChunkCount = job.ChunkCount,
                    CreatedAt = job.CreatedAt,
                    StartedAt = job.StartedAt,
                    FinishedAt = job.FinishedAt,
                    ErrorCode = job.ErrorCode
                },
                LatestOutbox = outbox is null ? null : new AiIndexLatestOutbox
                {
                    Id = outbox.Id,
                    Status = outbox.Status,
                    Reason = outbox.Reason,
                    AttemptCount = outbox.AttemptCount,
                    NextAttemptAt = outbox.NextAttemptAt,
                    LeaseUntil = outbox.LeaseUntil,
                    RemoteJobId = outbox.RemoteJobId,
                    RemoteGenerationId = outbox.RemoteGenerationId,
                    LastError = outbox.LastError,
                    CreatedAt = outbox.CreatedAt,
                    CompletedAt = outbox.CompletedAt
                }
            };
        }).ToList();
    }

    private static string ResolveOverallStatus(IndexSnapshot? index, OutboxSnapshot? outbox)
    {
        if (string.Equals(outbox?.Status, "pending", StringComparison.OrdinalIgnoreCase)) return "pending";
        if (string.Equals(outbox?.Status, "processing", StringComparison.OrdinalIgnoreCase)) return "processing";
        if (index is not null) return index.Status.ToString().ToLowerInvariant();
        if (string.Equals(outbox?.Status, "failed", StringComparison.OrdinalIgnoreCase)) return "failed";
        return "never_indexed";
    }

    private static string NormalizeScope(string? scope)
    {
        var normalized = string.IsNullOrWhiteSpace(scope) ? "active-published" : scope.Trim().ToLowerInvariant();
        if (normalized is not ("active-published" or "all"))
            throw new AiIndexStatusException("AI_INVALID_REQUEST", 400, "Scope must be active-published or all.");
        return normalized;
    }

    private static void ValidateFilters(AiIndexStatusQuery query)
    {
        if (query.CourseId is <= 0)
            throw new AiIndexStatusException("AI_INVALID_REQUEST", 400, "Course id must be positive.");
        if (!string.IsNullOrWhiteSpace(query.Status) && !AllowedOverallStatuses.Contains(query.Status.Trim()))
            throw new AiIndexStatusException("AI_INVALID_REQUEST", 400, "Unsupported AI index status.");
        if (!string.IsNullOrWhiteSpace(query.OutboxStatus) && !AllowedOutboxStatuses.Contains(query.OutboxStatus.Trim()))
            throw new AiIndexStatusException("AI_INVALID_REQUEST", 400, "Unsupported outbox status.");
    }

    private sealed record CourseSnapshot(int CourseId, string CourseTitle, GeneralStatus CourseStatus, BusinessStatus BusinessStatus);
    private sealed record IndexSnapshot(int CourseId, Guid GenerationId, AiIndexStatus Status, bool IsActive, DateTime UpdatedAt);
    private sealed record OutboxSnapshot(long Id, int CourseId, string Status, string Reason, int AttemptCount,
        DateTime NextAttemptAt, DateTime? LeaseUntil, Guid? RemoteJobId, Guid? RemoteGenerationId,
        string? LastError, DateTime CreatedAt, DateTime? CompletedAt);
    private sealed record JobSnapshot(Guid Id, int CourseId, AiReindexJobStatus Status, int SourceCount,
        int ChunkCount, DateTime CreatedAt, DateTime? StartedAt, DateTime? FinishedAt, string? ErrorCode);
}

public sealed class AiIndexStatusException : Exception
{
    public AiIndexStatusException(string code, int statusCode, string message) : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }

    public string Code { get; }
    public int StatusCode { get; }
}
