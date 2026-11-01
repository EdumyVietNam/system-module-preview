using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.Report;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public sealed class ReportService(ApplicationDbContext db) : IReportService
{
    private static readonly Expression<Func<Report, ReportVM>> ToViewModel = report => new ReportVM
    {
        Id = report.Id,
        UserId = report.UserId,
        ReporterName = report.User != null ? report.User.FullName : string.Empty,
        CourseId = report.CourseId,
        ExamId = report.ExamId,
        TargetType = report.CourseId.HasValue ? ReportTargetType.Course : ReportTargetType.Exam,
        TargetTitle = report.CourseId.HasValue
            ? (report.Course != null ? report.Course.Title : string.Empty)
            : (report.Exam != null ? report.Exam.Title : string.Empty),
        Content = report.Content,
        ReportStatus = report.ReportStatus,
        CreatedAt = report.CreatedAt,
        ResolutionNote = report.ResolutionNote,
        ResolvedBy = report.ResolvedBy,
        ResolverName = report.Resolver != null ? report.Resolver.FullName : null,
        ResolvedAt = report.ResolvedAt
    };

    public async Task<(ReportVM? Report, ReportCreateFailure Failure)> CreateAsync(
        string userId, CreateReportRequest request, CancellationToken cancellationToken)
    {
        var access = request.CourseId.HasValue
            ? await CheckCourseAccessAsync(userId, request.CourseId.Value, cancellationToken)
            : await CheckExamAccessAsync(userId, request.ExamId!.Value, cancellationToken);
        if (access != ReportCreateFailure.None) return (null, access);

        var now = DateTime.UtcNow;
        var report = new Report
        {
            UserId = userId,
            CourseId = request.CourseId,
            ExamId = request.ExamId,
            Content = request.Content!.Trim(),
            ReportStatus = ReportStatus.Pending,
            Status = GeneralStatus.Active,
            CreatedAt = now,
            CreatedBy = userId,
            UpdatedAt = now
        };
        db.Reports.Add(report);
        await db.SaveChangesAsync(cancellationToken);
        return (await db.Reports.AsNoTracking().Where(x => x.Id == report.Id)
            .Select(ToViewModel).SingleAsync(cancellationToken), ReportCreateFailure.None);
    }

    private async Task<ReportCreateFailure> CheckCourseAccessAsync(
        string userId, int courseId, CancellationToken cancellationToken)
    {
        var exists = await db.Courses.AsNoTracking().AnyAsync(c => c.Id == courseId
            && c.Status == GeneralStatus.Active && c.BusinessStatus != BusinessStatus.Archived,
            cancellationToken);
        if (!exists) return ReportCreateFailure.TargetNotFound;
        var enrolled = await db.Enrollments.AsNoTracking().AnyAsync(e => e.UserId == userId
            && e.CourseId == courseId && e.Status == GeneralStatus.Active, cancellationToken);
        return enrolled ? ReportCreateFailure.None : ReportCreateFailure.AccessDenied;
    }

    private async Task<ReportCreateFailure> CheckExamAccessAsync(
        string userId, int examId, CancellationToken cancellationToken)
    {
        var exam = await db.Exams.AsNoTracking().Where(e => e.Id == examId)
            .Select(e => new { e.CourseId, e.LessonId, e.Status, e.BusinessStatus })
            .SingleOrDefaultAsync(cancellationToken);
        if (exam == null || exam.Status != GeneralStatus.Active
            || exam.BusinessStatus != BusinessStatus.Published)
            return ReportCreateFailure.TargetNotFound;

        if (!exam.CourseId.HasValue && !exam.LessonId.HasValue)
        {
            var enrolled = await db.ExamEnrollments.AsNoTracking().AnyAsync(e => e.UserId == userId
                && e.ExamId == examId && e.Status == GeneralStatus.Active, cancellationToken);
            return enrolled ? ReportCreateFailure.None : ReportCreateFailure.AccessDenied;
        }

        int? courseId = exam.CourseId;
        if (exam.LessonId.HasValue)
        {
            var lessonCourseId = await db.Lessons.AsNoTracking()
                .Where(l => l.Id == exam.LessonId.Value && l.Status != GeneralStatus.Deleted)
                .Join(db.CourseSections.AsNoTracking().Where(s => s.Status != GeneralStatus.Deleted),
                    l => l.SectionId, s => s.Id, (l, s) => (int?)s.CourseId)
                .SingleOrDefaultAsync(cancellationToken);
            if (!lessonCourseId.HasValue || (courseId.HasValue && courseId != lessonCourseId))
                return ReportCreateFailure.AccessDenied;
            courseId = lessonCourseId;
        }

        return courseId.HasValue
            ? await CheckCourseAccessAsync(userId, courseId.Value, cancellationToken)
            : ReportCreateFailure.AccessDenied;
    }

    public Task<PagingResponse<ReportVM>> GetMyPageAsync(
        string userId, MyReportPagingRequest request, CancellationToken cancellationToken) =>
        GetPageAsync(db.Reports.AsNoTracking().Where(r => r.Status != GeneralStatus.Deleted
            && r.UserId == userId), request, request.ReportStatus, request.TargetType,
            null, null, null, cancellationToken);

    public Task<PagingResponse<ReportVM>> GetAdminPageAsync(
        ReportPagingRequest request, CancellationToken cancellationToken) =>
        GetPageAsync(db.Reports.AsNoTracking().Where(r => r.Status != GeneralStatus.Deleted),
            request, request.ReportStatus, request.TargetType, request.TargetId,
            request.CreatedFromUtc, request.CreatedToUtc, cancellationToken);

    private static async Task<PagingResponse<ReportVM>> GetPageAsync(
        IQueryable<Report> query, PagingRequest request, ReportStatus? status,
        ReportTargetType? targetType, int? targetId, DateTime? fromUtc, DateTime? toUtc,
        CancellationToken cancellationToken)
    {
        if (status.HasValue) query = query.Where(r => r.ReportStatus == status.Value);
        if (targetType == ReportTargetType.Course) query = query.Where(r => r.CourseId != null);
        if (targetType == ReportTargetType.Exam) query = query.Where(r => r.ExamId != null);
        if (targetId.HasValue)
            query = targetType == ReportTargetType.Course
                ? query.Where(r => r.CourseId == targetId.Value)
                : query.Where(r => r.ExamId == targetId.Value);
        if (fromUtc.HasValue) query = query.Where(r => r.CreatedAt >= fromUtc.Value);
        if (toUtc.HasValue) query = query.Where(r => r.CreatedAt <= toUtc.Value);

        var count = await query.CountAsync(cancellationToken);
        query = request.SortBy?.Trim().ToLowerInvariant() switch
        {
            "id" => request.IsDescending == false
                ? query.OrderBy(r => r.Id) : query.OrderByDescending(r => r.Id),
            "reportstatus" => request.IsDescending == false
                ? query.OrderBy(r => r.ReportStatus).ThenByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
                : query.OrderByDescending(r => r.ReportStatus).ThenByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id),
            _ => request.IsDescending == false && !string.IsNullOrWhiteSpace(request.SortBy)
                ? query.OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
                : query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
        };
        var records = await query.Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize).Select(ToViewModel).ToListAsync(cancellationToken);
        return new PagingResponse<ReportVM>
        {
            PageNumber = request.PageNumber,
            TotalRecords = count,
            Records = records
        };
    }

    public Task<ReportVM?> GetByIdAsync(int id, string userId, bool isAdmin,
        CancellationToken cancellationToken) =>
        db.Reports.AsNoTracking().Where(r => r.Id == id && r.Status != GeneralStatus.Deleted
            && (isAdmin || r.UserId == userId)).Select(ToViewModel)
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<(ReportVM? Report, ReportResolveFailure Failure)> ResolveAsync(
        int id, string adminId, string note, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var affected = await db.Reports.Where(r => r.Id == id && r.Status != GeneralStatus.Deleted
            && r.ReportStatus == ReportStatus.Pending)
            .ExecuteUpdateAsync(update => update
                .SetProperty(r => r.ReportStatus, ReportStatus.Resolved)
                .SetProperty(r => r.ResolutionNote, note)
                .SetProperty(r => r.ResolvedBy, adminId)
                .SetProperty(r => r.ResolvedAt, now)
                .SetProperty(r => r.UpdatedAt, now), cancellationToken);
        if (affected == 0)
        {
            var exists = await db.Reports.AsNoTracking().AnyAsync(r => r.Id == id
                && r.Status != GeneralStatus.Deleted, cancellationToken);
            return (null, exists ? ReportResolveFailure.AlreadyResolved : ReportResolveFailure.NotFound);
        }

        var report = await db.Reports.AsNoTracking().Where(r => r.Id == id)
            .Select(ToViewModel).SingleAsync(cancellationToken);
        return (report, ReportResolveFailure.None);
    }
}
