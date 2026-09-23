using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.SystemDashboard;
using Presentation.Context.ViewModels;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public sealed class SystemDashboardService : ISystemDashboardService
{
    private static readonly TimeSpan VietnamOffset = TimeSpan.FromHours(7);
    private static readonly TransactionProcessStatus[] ReconciliationStatuses =
    {
        TransactionProcessStatus.Pending,
        TransactionProcessStatus.Unmatched,
        TransactionProcessStatus.AmountMismatch
    };

    private readonly ApplicationDbContext _db;
    private readonly TimeProvider _timeProvider;

    public SystemDashboardService(ApplicationDbContext db, TimeProvider timeProvider)
    {
        _db = db;
        _timeProvider = timeProvider;
    }

    public async Task<SystemDashboardVM> GetOverviewAsync(
        SystemDashboardPeriod period,
        CancellationToken cancellationToken = default)
    {
        var nowUtc = _timeProvider.GetUtcNow();
        var range = BuildRange(period, nowUtc);
        var currentStartUtc = range.CurrentStart.ToUniversalTime().UtcDateTime;
        var currentEndUtc = range.CurrentEnd.ToUniversalTime().UtcDateTime;
        var comparisonStartUtc = range.ComparisonStart.ToUniversalTime().UtcDateTime;
        var comparisonEndUtc = range.ComparisonEnd.ToUniversalTime().UtcDateTime;
        var last24HoursUtc = nowUtc.AddHours(-24).UtcDateTime;

        var users = _db.Users.AsNoTracking()
            .Where(user => user.Status != GeneralStatus.Deleted);

        var totalUsers = await users.CountAsync(cancellationToken);
        var newUsers = await users.CountAsync(
            user => user.CreatedAt >= currentStartUtc && user.CreatedAt < currentEndUtc,
            cancellationToken);
        var comparisonNewUsers = await users.CountAsync(
            user => user.CreatedAt >= comparisonStartUtc && user.CreatedAt < comparisonEndUtc,
            cancellationToken);

        var activeCourses = _db.Courses.AsNoTracking().Where(course =>
            course.Status == GeneralStatus.Active &&
            course.BusinessStatus == BusinessStatus.Published);
        var activeExams = _db.Exams.AsNoTracking().Where(exam =>
            exam.Status == GeneralStatus.Active &&
            exam.BusinessStatus == BusinessStatus.Published);

        var activeContent = await activeCourses.CountAsync(cancellationToken)
            + await activeExams.CountAsync(cancellationToken);
        var newContent = await activeCourses.CountAsync(
                course => course.CreatedAt >= currentStartUtc && course.CreatedAt < currentEndUtc,
                cancellationToken)
            + await activeExams.CountAsync(
                exam => exam.CreatedAt >= currentStartUtc && exam.CreatedAt < currentEndUtc,
                cancellationToken);

        var revenueRows = await _db.PaymentOrders.AsNoTracking()
            .Where(order =>
                order.Status != GeneralStatus.Deleted &&
                order.OrderStatus == OrderStatus.Paid &&
                order.PaidAt.HasValue &&
                order.PaidAt >= comparisonStartUtc &&
                order.PaidAt < currentEndUtc)
            .Select(order => new RevenueRow(order.PaidAt!.Value, order.TotalAmount))
            .ToListAsync(cancellationToken);

        var currentRevenue = revenueRows
            .Where(row => row.PaidAt >= currentStartUtc && row.PaidAt < currentEndUtc)
            .Sum(row => row.Amount);
        var comparisonRevenue = revenueRows
            .Where(row => row.PaidAt >= comparisonStartUtc && row.PaidAt < comparisonEndUtc)
            .Sum(row => row.Amount);

        var pendingInstructorRequests = await _db.InstructorRequests.AsNoTracking().CountAsync(
            request => request.Status != GeneralStatus.Deleted && request.RequestStatus == 0,
            cancellationToken);
        var unreconciledTransactions = await _db.PaymentTransactions.AsNoTracking().CountAsync(
            transaction =>
                transaction.Status != GeneralStatus.Deleted &&
                ReconciliationStatuses.Contains(transaction.ProcessStatus),
            cancellationToken);
        var draftContent = await _db.Courses.AsNoTracking().CountAsync(
                course => course.Status != GeneralStatus.Deleted && course.BusinessStatus == BusinessStatus.Draft,
                cancellationToken)
            + await _db.Exams.AsNoTracking().CountAsync(
                exam => exam.Status != GeneralStatus.Deleted && exam.BusinessStatus == BusinessStatus.Draft,
                cancellationToken);

        var newPendingActions = await _db.InstructorRequests.AsNoTracking().CountAsync(
                request => request.Status != GeneralStatus.Deleted && request.RequestStatus == 0
                    && request.CreatedAt >= last24HoursUtc,
                cancellationToken)
            + await _db.PaymentTransactions.AsNoTracking().CountAsync(
                transaction => transaction.Status != GeneralStatus.Deleted
                    && ReconciliationStatuses.Contains(transaction.ProcessStatus)
                    && transaction.CreatedAt >= last24HoursUtc,
                cancellationToken)
            + await _db.Courses.AsNoTracking().CountAsync(
                course => course.Status != GeneralStatus.Deleted
                    && course.BusinessStatus == BusinessStatus.Draft
                    && course.CreatedAt >= last24HoursUtc,
                cancellationToken)
            + await _db.Exams.AsNoTracking().CountAsync(
                exam => exam.Status != GeneralStatus.Deleted
                    && exam.BusinessStatus == BusinessStatus.Draft
                    && exam.CreatedAt >= last24HoursUtc,
                cancellationToken);

        var recentTransactions = await GetRecentTransactionsAsync(
            currentStartUtc,
            currentEndUtc,
            cancellationToken);
        var roleDistribution = await GetRoleDistributionAsync(totalUsers, cancellationToken);
        var revenuePoints = BuildRevenuePoints(range, revenueRows);

        return new SystemDashboardVM
        {
            GeneratedAtUtc = nowUtc.UtcDateTime,
            Range = new SystemDashboardRangeVM
            {
                StartUtc = currentStartUtc,
                EndUtc = currentEndUtc,
                ComparisonStartUtc = comparisonStartUtc,
                ComparisonEndUtc = comparisonEndUtc,
                Granularity = range.Granularity
            },
            Kpis = new SystemDashboardKpiVM
            {
                TotalUsers = totalUsers,
                NewUsers = newUsers,
                NewUsersChangePercent = CalculateChangePercent(newUsers, comparisonNewUsers),
                ActiveContent = activeContent,
                NewContent = newContent,
                Revenue = currentRevenue,
                RevenueChangePercent = CalculateChangePercent(currentRevenue, comparisonRevenue),
                PendingActions = pendingInstructorRequests + unreconciledTransactions + draftContent,
                NewPendingActionsLast24Hours = newPendingActions
            },
            RevenueTrend = new SystemDashboardRevenueTrendVM
            {
                TotalRevenue = currentRevenue,
                ComparisonRevenue = comparisonRevenue,
                ChangePercent = CalculateChangePercent(currentRevenue, comparisonRevenue),
                Points = revenuePoints
            },
            RecentTransactions = recentTransactions,
            ProcessingQueue = new SystemDashboardQueueVM
            {
                PendingInstructorRequests = pendingInstructorRequests,
                UnreconciledTransactions = unreconciledTransactions,
                DraftContent = draftContent
            },
            RoleDistribution = roleDistribution
        };
    }

    private async Task<IReadOnlyList<SystemDashboardTransactionVM>> GetRecentTransactionsAsync(
        DateTime startUtc,
        DateTime endUtc,
        CancellationToken cancellationToken)
    {
        var query =
            from transaction in _db.PaymentTransactions.AsNoTracking()
            join order in _db.PaymentOrders.AsNoTracking()
                on transaction.PaymentOrderId equals order.Id into orderGroup
            from order in orderGroup.DefaultIfEmpty()
            join user in _db.Users.AsNoTracking()
                on order.UserId equals user.Id into userGroup
            from user in userGroup.DefaultIfEmpty()
            let occurredAt = transaction.TransactionDate ?? transaction.CreatedAt
            where transaction.Status != GeneralStatus.Deleted
                && occurredAt >= startUtc
                && occurredAt < endUtc
            orderby occurredAt descending, transaction.Id descending
            select new SystemDashboardTransactionVM
            {
                Id = transaction.Id,
                PaymentOrderId = transaction.PaymentOrderId,
                Code = transaction.PaymentCode ?? order.Code ?? transaction.GatewayTransactionId,
                Gateway = transaction.Gateway ?? order.BankName,
                UserFullName = user.FullName,
                UserEmail = user.Email,
                OccurredAtUtc = occurredAt,
                Amount = transaction.TransferAmount,
                ProcessStatus = transaction.ProcessStatus
            };

        return await query.Take(5).ToListAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<SystemDashboardRoleVM>> GetRoleDistributionAsync(
        int totalUsers,
        CancellationToken cancellationToken)
    {
        var roleRows = await (
            from user in _db.Users.AsNoTracking()
            where user.Status != GeneralStatus.Deleted
            join userRole in _db.UserRoles.AsNoTracking()
                on user.Id equals userRole.UserId into userRoleGroup
            from userRole in userRoleGroup.DefaultIfEmpty()
            join role in _db.Roles.AsNoTracking()
                on userRole.RoleId equals role.Id into roleGroup
            from role in roleGroup.DefaultIfEmpty()
            select new { user.Id, RoleName = role.Name })
            .ToListAsync(cancellationToken);

        var priority = new[]
        {
            SystemRole.Admin.ToRoleName(),
            SystemRole.Maintainer.ToRoleName(),
            SystemRole.Instructor.ToRoleName(),
            SystemRole.User.ToRoleName()
        };
        var counts = priority.ToDictionary(role => role, _ => 0);

        foreach (var userRoles in roleRows.GroupBy(row => row.Id))
        {
            var names = userRoles
                .Select(row => row.RoleName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var assignedRole = priority.FirstOrDefault(names.Contains) ?? SystemRole.User.ToRoleName();
            counts[assignedRole]++;
        }

        return priority.Select(role => new SystemDashboardRoleVM
        {
            Role = role,
            Count = counts[role],
            Percentage = totalUsers == 0
                ? 0
                : Math.Round(counts[role] * 100m / totalUsers, 1)
        }).ToList();
    }

    private static IReadOnlyList<SystemDashboardRevenuePointVM> BuildRevenuePoints(
        DashboardRange range,
        IReadOnlyCollection<RevenueRow> rows)
    {
        var points = new List<SystemDashboardRevenuePointVM>();
        if (range.Granularity == "month")
        {
            var current = range.CurrentStart;
            var comparison = range.ComparisonStart;
            while (current < range.CurrentEnd)
            {
                var currentNext = current.AddMonths(1);
                var comparisonNext = comparison.AddMonths(1);
                points.Add(CreateRevenuePoint(current, currentNext, comparison, comparisonNext, rows));
                current = currentNext;
                comparison = comparisonNext;
            }
            return points;
        }

        var currentDay = range.CurrentStart;
        var comparisonDay = range.ComparisonStart;
        while (currentDay < range.CurrentEnd)
        {
            var currentNext = currentDay.AddDays(1);
            var comparisonNext = comparisonDay.AddDays(1);
            points.Add(CreateRevenuePoint(currentDay, currentNext, comparisonDay, comparisonNext, rows));
            currentDay = currentNext;
            comparisonDay = comparisonNext;
        }
        return points;
    }

    private static SystemDashboardRevenuePointVM CreateRevenuePoint(
        DateTimeOffset currentStart,
        DateTimeOffset currentEnd,
        DateTimeOffset comparisonStart,
        DateTimeOffset comparisonEnd,
        IReadOnlyCollection<RevenueRow> rows)
    {
        var currentStartUtc = currentStart.ToUniversalTime().UtcDateTime;
        var currentEndUtc = currentEnd.ToUniversalTime().UtcDateTime;
        var comparisonStartUtc = comparisonStart.ToUniversalTime().UtcDateTime;
        var comparisonEndUtc = comparisonEnd.ToUniversalTime().UtcDateTime;

        return new SystemDashboardRevenuePointVM
        {
            BucketStartUtc = currentStartUtc,
            ComparisonBucketStartUtc = comparisonStartUtc,
            Revenue = rows.Where(row => row.PaidAt >= currentStartUtc && row.PaidAt < currentEndUtc)
                .Sum(row => row.Amount),
            ComparisonRevenue = rows.Where(row => row.PaidAt >= comparisonStartUtc && row.PaidAt < comparisonEndUtc)
                .Sum(row => row.Amount)
        };
    }

    private static DashboardRange BuildRange(SystemDashboardPeriod period, DateTimeOffset nowUtc)
    {
        var localNow = nowUtc.ToOffset(VietnamOffset);
        var today = new DateTimeOffset(localNow.Year, localNow.Month, localNow.Day, 0, 0, 0, VietnamOffset);

        return period switch
        {
            SystemDashboardPeriod.Last7Days => new DashboardRange(
                today.AddDays(-6), localNow, today.AddDays(-13), today.AddDays(-6), "day"),
            SystemDashboardPeriod.CurrentYear => new DashboardRange(
                new DateTimeOffset(localNow.Year, 1, 1, 0, 0, 0, VietnamOffset),
                localNow,
                new DateTimeOffset(localNow.Year - 1, 1, 1, 0, 0, 0, VietnamOffset),
                localNow.AddYears(-1),
                "month"),
            _ => new DashboardRange(
                today.AddDays(-29), localNow, today.AddDays(-59), today.AddDays(-29), "day")
        };
    }

    private static decimal? CalculateChangePercent(decimal current, decimal comparison)
        => comparison == 0
            ? null
            : Math.Round((current - comparison) * 100m / comparison, 1);

    private sealed record RevenueRow(DateTime PaidAt, decimal Amount);

    private sealed record DashboardRange(
        DateTimeOffset CurrentStart,
        DateTimeOffset CurrentEnd,
        DateTimeOffset ComparisonStart,
        DateTimeOffset ComparisonEnd,
        string Granularity);
}
