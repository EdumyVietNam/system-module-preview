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
                course => course.Status != GeneralStatus.Deleted && course.BusinessStatus == BusinessStatus.PendingReview,
                cancellationToken)
            + await _db.Exams.AsNoTracking().CountAsync(
                exam => exam.Status != GeneralStatus.Deleted && exam.BusinessStatus == BusinessStatus.Draft,
                cancellationToken);

        var newPendingActions = await _db.InstructorRequests.AsNoTracking().CountAsync(
                request => request.Status != GeneralStatus.Deleted && request.RequestStatus == 0
                    && request.CreatedAt >= last24HoursUtc
                    && request.CreatedAt < currentEndUtc,
                cancellationToken)
            + await _db.PaymentTransactions.AsNoTracking().CountAsync(
                transaction => transaction.Status != GeneralStatus.Deleted
                    && ReconciliationStatuses.Contains(transaction.ProcessStatus)
                    && transaction.CreatedAt >= last24HoursUtc
                    && transaction.CreatedAt < currentEndUtc,
                cancellationToken)
            + await _db.Courses.AsNoTracking().CountAsync(
                course => course.Status != GeneralStatus.Deleted
                    && course.BusinessStatus == BusinessStatus.PendingReview
                    && course.SubmittedAt >= last24HoursUtc
                    && course.SubmittedAt < currentEndUtc,
                cancellationToken)
            + await _db.Exams.AsNoTracking().CountAsync(
                exam => exam.Status != GeneralStatus.Deleted
                    && exam.BusinessStatus == BusinessStatus.Draft
                    && exam.CreatedAt >= last24HoursUtc
                    && exam.CreatedAt < currentEndUtc,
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

    public async Task<InstructorDashboardVM> GetInstructorOverviewAsync(
        string instructorId,
        SystemDashboardPeriod period,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instructorId);

        var nowUtc = _timeProvider.GetUtcNow();
        var range = BuildRange(period, nowUtc);
        var currentStartUtc = range.CurrentStart.ToUniversalTime().UtcDateTime;
        var currentEndUtc = range.CurrentEnd.ToUniversalTime().UtcDateTime;
        var comparisonStartUtc = range.ComparisonStart.ToUniversalTime().UtcDateTime;
        var comparisonEndUtc = range.ComparisonEnd.ToUniversalTime().UtcDateTime;

        var courses = await _db.Courses.AsNoTracking()
            .Where(course =>
                course.CreatorId == instructorId &&
                course.Status != GeneralStatus.Deleted)
            .Select(course => new InstructorContentRow
            {
                ContentType = "course",
                ContentId = course.Id,
                Title = course.Title,
                ThumbnailUrl = course.ThumbnailUrl,
                BusinessStatus = course.BusinessStatus
            })
            .ToListAsync(cancellationToken);
        var exams = await _db.Exams.AsNoTracking()
            .Where(exam =>
                exam.CreatorId == instructorId &&
                exam.Status != GeneralStatus.Deleted)
            .Select(exam => new InstructorContentRow
            {
                ContentType = "exam",
                ContentId = exam.Id,
                Title = exam.Title,
                ThumbnailUrl = exam.ThumbnailUrl,
                BusinessStatus = exam.BusinessStatus
            })
            .ToListAsync(cancellationToken);
        var content = courses.Concat(exams).ToList();

        var courseStudentIds = await (
            from enrollment in _db.Enrollments.AsNoTracking()
            join course in _db.Courses.AsNoTracking() on enrollment.CourseId equals course.Id
            where course.CreatorId == instructorId
                && course.Status != GeneralStatus.Deleted
                && enrollment.Status == GeneralStatus.Active
            select enrollment.UserId).Distinct().ToListAsync(cancellationToken);
        var examStudentIds = await (
            from enrollment in _db.ExamEnrollments.AsNoTracking()
            join exam in _db.Exams.AsNoTracking() on enrollment.ExamId equals exam.Id
            where exam.CreatorId == instructorId
                && exam.Status != GeneralStatus.Deleted
                && enrollment.Status == GeneralStatus.Active
            select enrollment.UserId).Distinct().ToListAsync(cancellationToken);
        var totalStudents = courseStudentIds.Concat(examStudentIds).Distinct().Count();

        var courseEnrollments = await (
            from enrollment in _db.Enrollments.AsNoTracking()
            join course in _db.Courses.AsNoTracking() on enrollment.CourseId equals course.Id
            join student in _db.Users.AsNoTracking() on enrollment.UserId equals student.Id
            where course.CreatorId == instructorId
                && course.Status != GeneralStatus.Deleted
                && enrollment.Status == GeneralStatus.Active
                && enrollment.EnrolledAt >= comparisonStartUtc
                && enrollment.EnrolledAt < currentEndUtc
            select new InstructorEnrollmentRow
            {
                ContentType = "course",
                ContentId = course.Id,
                ContentTitle = course.Title,
                StudentId = student.Id,
                StudentName = student.FullName,
                StudentAvatarUrl = student.AvatarUrl,
                EnrolledAt = enrollment.EnrolledAt,
                PaymentOrderId = enrollment.PaymentOrderId
            }).ToListAsync(cancellationToken);
        var examEnrollments = await (
            from enrollment in _db.ExamEnrollments.AsNoTracking()
            join exam in _db.Exams.AsNoTracking() on enrollment.ExamId equals exam.Id
            join student in _db.Users.AsNoTracking() on enrollment.UserId equals student.Id
            where exam.CreatorId == instructorId
                && exam.Status != GeneralStatus.Deleted
                && enrollment.Status == GeneralStatus.Active
                && enrollment.EnrolledAt >= comparisonStartUtc
                && enrollment.EnrolledAt < currentEndUtc
            select new InstructorEnrollmentRow
            {
                ContentType = "exam",
                ContentId = exam.Id,
                ContentTitle = exam.Title,
                StudentId = student.Id,
                StudentName = student.FullName,
                StudentAvatarUrl = student.AvatarUrl,
                EnrolledAt = enrollment.EnrolledAt,
                PaymentOrderId = enrollment.PaymentOrderId
            }).ToListAsync(cancellationToken);
        var enrollments = courseEnrollments.Concat(examEnrollments).ToList();

        var courseRevenue = await (
            from enrollment in _db.Enrollments.AsNoTracking()
            join course in _db.Courses.AsNoTracking() on enrollment.CourseId equals course.Id
            join order in _db.PaymentOrders.AsNoTracking()
                on enrollment.PaymentOrderId equals (int?)order.Id
            join snapshot in _db.PaymentOrderItems.AsNoTracking()
                on new { PaymentOrderId = order.Id, ItemType = OrderItemType.Course, ItemId = course.Id }
                equals new { snapshot.PaymentOrderId, snapshot.ItemType, snapshot.ItemId } into snapshots
            from snapshot in snapshots.DefaultIfEmpty()
            where course.CreatorId == instructorId
                && course.Status != GeneralStatus.Deleted
                && enrollment.Status == GeneralStatus.Active
                && order.Status != GeneralStatus.Deleted
                && order.OrderStatus == OrderStatus.Paid
                && order.PaidAt.HasValue
                && order.PaidAt >= comparisonStartUtc
                && order.PaidAt < currentEndUtc
            select new InstructorRevenueRow
            {
                PaidAt = order.PaidAt!.Value,
                Amount = snapshot != null && snapshot.UnitPrice.HasValue
                    ? snapshot.UnitPrice.Value : course.PromotionPrice ?? course.Price,
                ContentType = "course",
                ContentId = course.Id
            }).ToListAsync(cancellationToken);
        var examRevenue = await (
            from enrollment in _db.ExamEnrollments.AsNoTracking()
            join exam in _db.Exams.AsNoTracking() on enrollment.ExamId equals exam.Id
            join order in _db.PaymentOrders.AsNoTracking()
                on enrollment.PaymentOrderId equals (int?)order.Id
            join snapshot in _db.PaymentOrderItems.AsNoTracking()
                on new { PaymentOrderId = order.Id, ItemType = OrderItemType.Exam, ItemId = exam.Id }
                equals new { snapshot.PaymentOrderId, snapshot.ItemType, snapshot.ItemId } into snapshots
            from snapshot in snapshots.DefaultIfEmpty()
            where exam.CreatorId == instructorId
                && exam.Status != GeneralStatus.Deleted
                && enrollment.Status == GeneralStatus.Active
                && order.Status != GeneralStatus.Deleted
                && order.OrderStatus == OrderStatus.Paid
                && order.PaidAt.HasValue
                && order.PaidAt >= comparisonStartUtc
                && order.PaidAt < currentEndUtc
            select new InstructorRevenueRow
            {
                PaidAt = order.PaidAt!.Value,
                Amount = snapshot != null && snapshot.UnitPrice.HasValue
                    ? snapshot.UnitPrice.Value : exam.PromotionPrice ?? exam.Price,
                ContentType = "exam",
                ContentId = exam.Id
            }).ToListAsync(cancellationToken);
        var revenueRows = courseRevenue.Concat(examRevenue).ToList();

        var courseRatings = await (
            from comment in _db.CourseComments.AsNoTracking()
            join course in _db.Courses.AsNoTracking() on comment.CourseId equals course.Id
            where course.CreatorId == instructorId
                && course.Status != GeneralStatus.Deleted
                && comment.Status != GeneralStatus.Deleted
                && comment.ParentCommentId == null
                && comment.Rating.HasValue
                && comment.Rating >= 1
                && comment.Rating <= 5
            select new InstructorRatingRow
            {
                ContentType = "course",
                ContentId = course.Id,
                Rating = comment.Rating!.Value
            }).ToListAsync(cancellationToken);
        var examRatings = await (
            from comment in _db.ExamComments.AsNoTracking()
            join exam in _db.Exams.AsNoTracking() on comment.ExamId equals exam.Id
            where exam.CreatorId == instructorId
                && exam.Status != GeneralStatus.Deleted
                && comment.Status != GeneralStatus.Deleted
                && comment.ParentCommentId == null
                && comment.Rating.HasValue
                && comment.Rating >= 1
                && comment.Rating <= 5
            select new InstructorRatingRow
            {
                ContentType = "exam",
                ContentId = exam.Id,
                Rating = comment.Rating!.Value
            }).ToListAsync(cancellationToken);
        var ratings = courseRatings.Concat(examRatings).ToList();

        var recentCourseReviews = await (
            from comment in _db.CourseComments.AsNoTracking()
            join course in _db.Courses.AsNoTracking() on comment.CourseId equals course.Id
            join student in _db.Users.AsNoTracking() on comment.UserId equals student.Id
            where course.CreatorId == instructorId
                && course.Status != GeneralStatus.Deleted
                && comment.Status != GeneralStatus.Deleted
                && comment.ParentCommentId == null
                && comment.Rating.HasValue
                && comment.Rating >= 1
                && comment.Rating <= 5
                && comment.CreatedAt >= currentStartUtc
                && comment.CreatedAt < currentEndUtc
            orderby comment.CreatedAt descending
            select new InstructorDashboardReviewVM
            {
                Id = comment.Id,
                ContentType = "course",
                ContentId = course.Id,
                ContentTitle = course.Title,
                StudentName = student.FullName,
                StudentAvatarUrl = student.AvatarUrl,
                Rating = comment.Rating!.Value,
                Content = comment.Content,
                CreatedAtUtc = comment.CreatedAt
            }).Take(5).ToListAsync(cancellationToken);
        var recentExamReviews = await (
            from comment in _db.ExamComments.AsNoTracking()
            join exam in _db.Exams.AsNoTracking() on comment.ExamId equals exam.Id
            join student in _db.Users.AsNoTracking() on comment.UserId equals student.Id
            where exam.CreatorId == instructorId
                && exam.Status != GeneralStatus.Deleted
                && comment.Status != GeneralStatus.Deleted
                && comment.ParentCommentId == null
                && comment.Rating.HasValue
                && comment.Rating >= 1
                && comment.Rating <= 5
                && comment.CreatedAt >= currentStartUtc
                && comment.CreatedAt < currentEndUtc
            orderby comment.CreatedAt descending
            select new InstructorDashboardReviewVM
            {
                Id = comment.Id,
                ContentType = "exam",
                ContentId = exam.Id,
                ContentTitle = exam.Title,
                StudentName = student.FullName,
                StudentAvatarUrl = student.AvatarUrl,
                Rating = comment.Rating!.Value,
                Content = comment.Content,
                CreatedAtUtc = comment.CreatedAt
            }).Take(5).ToListAsync(cancellationToken);

        var unreadMessages = await (
            from message in _db.ChatMessages.AsNoTracking()
            join conversation in _db.Conversations.AsNoTracking()
                on message.ConversationId equals conversation.Id
            where conversation.InstructorId == instructorId
                && conversation.Status != GeneralStatus.Deleted
                && message.SenderId != instructorId
                && !message.IsRead
            select message.Id).CountAsync(cancellationToken);

        var currentRevenueRows = revenueRows
            .Where(row => row.PaidAt >= currentStartUtc && row.PaidAt < currentEndUtc)
            .ToList();
        var comparisonRevenueRows = revenueRows
            .Where(row => row.PaidAt >= comparisonStartUtc && row.PaidAt < comparisonEndUtc)
            .ToList();
        var currentEnrollments = enrollments
            .Where(row => row.EnrolledAt >= currentStartUtc && row.EnrolledAt < currentEndUtc)
            .ToList();
        var currentRevenue = currentRevenueRows.Sum(row => row.Amount);
        var comparisonRevenue = comparisonRevenueRows.Sum(row => row.Amount);
        var draftCourses = courses.Count(item => item.BusinessStatus == BusinessStatus.Draft);
        var draftExams = exams.Count(item => item.BusinessStatus == BusinessStatus.Draft);

        var enrollmentCounts = new Dictionary<(string ContentType, int ContentId), int>();
        foreach (var row in currentEnrollments)
        {
            var key = (row.ContentType, row.ContentId);
            enrollmentCounts.TryGetValue(key, out var count);
            enrollmentCounts[key] = count + 1;
        }

        var revenueTotals = new Dictionary<(string ContentType, int ContentId), decimal>();
        foreach (var row in currentRevenueRows)
        {
            var key = (row.ContentType, row.ContentId);
            revenueTotals.TryGetValue(key, out var amount);
            revenueTotals[key] = amount + row.Amount;
        }

        var ratingAggregates = new Dictionary<(string ContentType, int ContentId), (long Sum, int Count)>();
        foreach (var row in ratings)
        {
            var key = (row.ContentType, row.ContentId);
            ratingAggregates.TryGetValue(key, out var aggregate);
            ratingAggregates[key] = (aggregate.Sum + row.Rating, aggregate.Count + 1);
        }

        var topContent = content.Select(item =>
        {
            var key = (item.ContentType, item.ContentId);
            enrollmentCounts.TryGetValue(key, out var itemEnrollments);
            revenueTotals.TryGetValue(key, out var itemRevenue);
            ratingAggregates.TryGetValue(key, out var itemRating);

            return new InstructorDashboardContentVM
            {
                ContentType = item.ContentType,
                ContentId = item.ContentId,
                Title = item.Title,
                ThumbnailUrl = item.ThumbnailUrl,
                BusinessStatus = item.BusinessStatus,
                Enrollments = itemEnrollments,
                Revenue = itemRevenue,
                // Preserve int Average's double division before the decimal conversion and rounding.
                AverageRating = itemRating.Count == 0
                    ? null
                    : Math.Round((decimal)((double)itemRating.Sum / itemRating.Count), 1)
            };
        })
        .OrderByDescending(item => item.Revenue)
        .ThenByDescending(item => item.Enrollments)
        .ThenBy(item => item.Title)
        .Take(5)
        .ToList();

        var recentEnrollments = currentEnrollments
            .OrderByDescending(row => row.EnrolledAt)
            .Take(6)
            .Select(row => new InstructorDashboardEnrollmentVM
            {
                ContentType = row.ContentType,
                ContentId = row.ContentId,
                ContentTitle = row.ContentTitle,
                StudentId = row.StudentId,
                StudentName = row.StudentName,
                StudentAvatarUrl = row.StudentAvatarUrl,
                EnrolledAtUtc = row.EnrolledAt,
                PaymentOrderId = row.PaymentOrderId
            })
            .ToList();
        var recentReviews = recentCourseReviews.Concat(recentExamReviews)
            .OrderByDescending(review => review.CreatedAtUtc)
            .Take(5)
            .ToList();

        return new InstructorDashboardVM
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
            Kpis = new InstructorDashboardKpiVM
            {
                PublishedContent = content.Count(item =>
                    item.BusinessStatus == BusinessStatus.Published),
                DraftContent = draftCourses + draftExams,
                TotalStudents = totalStudents,
                NewEnrollments = currentEnrollments.Count,
                Revenue = currentRevenue,
                RevenueChangePercent = CalculateChangePercent(currentRevenue, comparisonRevenue),
                AverageRating = ratings.Count == 0
                    ? null
                    : Math.Round((decimal)ratings.Average(row => row.Rating), 1),
                UnreadMessages = unreadMessages
            },
            PerformanceTrend = new InstructorDashboardTrendVM
            {
                TotalRevenue = currentRevenue,
                ComparisonRevenue = comparisonRevenue,
                ChangePercent = CalculateChangePercent(currentRevenue, comparisonRevenue),
                Points = BuildInstructorTrendPoints(range, revenueRows, enrollments)
            },
            TopContent = topContent,
            RecentEnrollments = recentEnrollments,
            RecentReviews = recentReviews,
            WorkQueue = new InstructorDashboardQueueVM
            {
                DraftCourses = draftCourses,
                DraftExams = draftExams,
                UnreadMessages = unreadMessages
            }
        };
    }

    private static IReadOnlyList<InstructorDashboardTrendPointVM> BuildInstructorTrendPoints(
        DashboardRange range,
        IReadOnlyCollection<InstructorRevenueRow> revenueRows,
        IReadOnlyCollection<InstructorEnrollmentRow> enrollmentRows)
    {
        var points = new List<InstructorDashboardTrendPointVM>();
        var current = range.CurrentStart;
        var comparison = range.ComparisonStart;

        while (current < range.CurrentEnd)
        {
            var currentNext = range.Granularity == "month" ? current.AddMonths(1) : current.AddDays(1);
            var comparisonNext = range.Granularity == "month"
                ? comparison.AddMonths(1)
                : comparison.AddDays(1);
            var currentStartUtc = current.ToUniversalTime().UtcDateTime;
            var currentEndUtc = currentNext.ToUniversalTime().UtcDateTime;
            var comparisonStartUtc = comparison.ToUniversalTime().UtcDateTime;
            var comparisonEndUtc = comparisonNext.ToUniversalTime().UtcDateTime;

            points.Add(new InstructorDashboardTrendPointVM
            {
                BucketStartUtc = currentStartUtc,
                ComparisonBucketStartUtc = comparisonStartUtc,
                Revenue = revenueRows.Where(row =>
                        row.PaidAt >= currentStartUtc && row.PaidAt < currentEndUtc)
                    .Sum(row => row.Amount),
                ComparisonRevenue = revenueRows.Where(row =>
                        row.PaidAt >= comparisonStartUtc && row.PaidAt < comparisonEndUtc)
                    .Sum(row => row.Amount),
                Enrollments = enrollmentRows.Count(row =>
                    row.EnrolledAt >= currentStartUtc && row.EnrolledAt < currentEndUtc),
                ComparisonEnrollments = enrollmentRows.Count(row =>
                    row.EnrolledAt >= comparisonStartUtc && row.EnrolledAt < comparisonEndUtc)
            });
            current = currentNext;
            comparison = comparisonNext;
        }

        return points;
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

    private sealed class InstructorContentRow
    {
        public string ContentType { get; set; } = string.Empty;
        public int ContentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public BusinessStatus BusinessStatus { get; set; }
    }

    private sealed class InstructorEnrollmentRow
    {
        public int? PaymentOrderId { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public int ContentId { get; set; }
        public string ContentTitle { get; set; } = string.Empty;
        public string StudentId { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string? StudentAvatarUrl { get; set; }
        public DateTime EnrolledAt { get; set; }
    }

    private sealed class InstructorRevenueRow
    {
        public DateTime PaidAt { get; set; }
        public decimal Amount { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public int ContentId { get; set; }
    }

    private sealed class InstructorRatingRow
    {
        public string ContentType { get; set; } = string.Empty;
        public int ContentId { get; set; }
        public int Rating { get; set; }
    }

    private sealed record DashboardRange(
        DateTimeOffset CurrentStart,
        DateTimeOffset CurrentEnd,
        DateTimeOffset ComparisonStart,
        DateTimeOffset ComparisonEnd,
        string Granularity);
}
