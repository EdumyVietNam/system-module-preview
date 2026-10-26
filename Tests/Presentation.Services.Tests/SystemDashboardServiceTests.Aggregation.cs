using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.SystemDashboard;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

public sealed partial class SystemDashboardServiceTests
{
    [Fact]
    public async Task InstructorAggregation_EmptyDataset()
    {
        await using var db = CreateContext();
        var result = await Overview(db);
        Assert.Empty(result.TopContent);
        Assert.Empty(result.RecentEnrollments);
        Assert.Empty(result.RecentReviews);
        Assert.Equal(0, result.Kpis.NewEnrollments);
        Assert.Equal(0m, result.Kpis.Revenue);
        Assert.Null(result.Kpis.AverageRating);
        Assert.Null(result.Kpis.RevenueChangePercent);
        Assert.All(result.PerformanceTrend.Points, point =>
        {
            Assert.Equal(0m, point.Revenue);
            Assert.Equal(0, point.Enrollments);
        });
        AssertTopContentBaseline(db, result);
    }

    [Fact]
    public async Task InstructorAggregation_ContentWithoutRowsKeepsDefaultsAndStatuses()
    {
        await using var db = CreateContext();
        AddContent(db, "course", 1, "A", GeneralStatus.InActive, BusinessStatus.Archived);
        AddContent(db, "exam", 1, "B", business: BusinessStatus.Draft);
        // An attached exam remains eligible in the existing instructor dashboard.
        db.Exams.Local.Single().CourseId = 1;
        db.SaveChanges();
        var result = await Overview(db);
        Assert.Equal(new[] { "course", "exam" }, result.TopContent.Select(x => x.ContentType));
        Assert.All(result.TopContent, item =>
        {
            Assert.Equal(0, item.Enrollments);
            Assert.Equal(0m, item.Revenue);
            Assert.Null(item.AverageRating);
        });
        Assert.Equal(BusinessStatus.Archived, result.TopContent[0].BusinessStatus);
        Assert.Equal(1, result.Kpis.DraftContent);
        AssertTopContentBaseline(db, result);
    }

    [Fact]
    public async Task InstructorAggregation_CollidingKeysKeepAllEnrollmentAndRevenueRows()
    {
        await using var db = CreateContext();
        AddContent(db, "course", 1, "Course");
        AddContent(db, "exam", 1, "Exam");
        AddPurchase(db, "course", 1, "a", 1, Now.AddDays(-1).UtcDateTime, 12.25m);
        AddPurchase(db, "course", 1, "b", 2, Now.AddDays(-1).UtcDateTime, 12.25m);
        AddPurchase(db, "exam", 1, "a", 3, Now.AddDays(-1).UtcDateTime, 7.10m);
        db.CourseComments.Add(new CourseComment { Id = 1, CourseId = 1, Rating = 5 });
        db.ExamComments.Add(new ExamComment { Id = 1, ExamId = 1, Rating = 2 });
        db.SaveChanges();
        var result = await Overview(db);
        Assert.Collection(result.TopContent,
            item => AssertContent(item, "course", 1, 2, 24.50m, 5m),
            item => AssertContent(item, "exam", 1, 1, 7.10m, 2m));
        Assert.Equal(2, result.Kpis.TotalStudents);
        Assert.Equal(3, result.Kpis.NewEnrollments);
        AssertTopContentBaseline(db, result);
    }

    [Theory]
    [InlineData("course", true, 0, true, 0)]
    [InlineData("exam", true, 0, true, 0)]
    [InlineData("course", true, 19, true, 19)]
    [InlineData("exam", true, 19, true, 19)]
    [InlineData("course", true, null, true, 70)]
    [InlineData("exam", true, null, true, 70)]
    [InlineData("course", false, null, true, 70)]
    [InlineData("exam", false, null, true, 70)]
    [InlineData("course", false, null, false, 100)]
    [InlineData("exam", true, null, false, 100)]
    public async Task InstructorAggregation_PreservesSnapshotAndFallback(
        string type, bool snapshot, int? unitPrice, bool promotion, int expected)
    {
        await using var db = CreateContext();
        AddContent(db, type, 1, "Content", promotion: promotion ? 70m : null);
        AddPurchase(db, type, 1, "student", 1, Now.AddDays(-1).UtcDateTime,
            unitPrice, snapshot: snapshot);
        db.SaveChanges();
        var result = await Overview(db);
        AssertContent(Assert.Single(result.TopContent), type, 1, 1, expected, null);
        Assert.Equal((decimal)expected, result.Kpis.Revenue);
        AssertTopContentBaseline(db, result);
    }

    [Fact]
    public async Task InstructorAggregation_OldEnrollmentCanHaveCurrentRevenue()
    {
        await using var db = CreateContext();
        AddContent(db, "course", 1, "Old enrollment");
        AddPurchase(db, "course", 1, "student", 1, Now.AddDays(-1).UtcDateTime,
            31.25m, enrolledAt: Now.AddDays(-100).UtcDateTime);
        db.SaveChanges();
        var result = await Overview(db);
        AssertContent(Assert.Single(result.TopContent), "course", 1, 0, 31.25m, null);
        Assert.Equal(1, result.Kpis.TotalStudents);
        Assert.Empty(result.RecentEnrollments);
        AssertTopContentBaseline(db, result);
    }

    [Fact]
    public async Task InstructorAggregation_RatingFiltersAndWeightedKpiRemainUnchanged()
    {
        await using var db = CreateContext();
        AddContent(db, "course", 1, "Course");
        AddContent(db, "exam", 1, "Exam");
        var old = Now.AddYears(-2).UtcDateTime;
        foreach (var (id, rating, status, parent) in new (int, int?, GeneralStatus, int?)[]
        {
            (1, 1, GeneralStatus.Active, null),
            (2, 1, GeneralStatus.InActive, null),
            (3, 1, GeneralStatus.Active, null),
            (4, null, GeneralStatus.Active, null),
            (5, 0, GeneralStatus.Active, null),
            (6, 6, GeneralStatus.Active, null),
            (7, 5, GeneralStatus.Deleted, null),
            (8, 5, GeneralStatus.Active, 1)
        })
            db.CourseComments.Add(new CourseComment
            {
                Id = id, CourseId = 1, UserId = $"rating-{id}", Rating = rating,
                Status = status, ParentCommentId = parent, CreatedAt = old
            });
        db.ExamComments.Add(new ExamComment { Id = 1, ExamId = 1, Rating = 5, CreatedAt = old });
        db.SaveChanges();
        var result = await Overview(db);
        Assert.Equal(1m, result.TopContent.Single(x => x.ContentType == "course").AverageRating);
        Assert.Equal(5m, result.TopContent.Single(x => x.ContentType == "exam").AverageRating);
        Assert.Equal(2m, result.Kpis.AverageRating); // (1 + 1 + 1 + 5) / 4, not (1 + 5) / 2.
        Assert.Empty(result.RecentReviews);
        AssertTopContentBaseline(db, result);
    }

    [Theory]
    [InlineData(20, 21, "1.0")]
    [InlineData(20, 23, "1.2")]
    [InlineData(20, 29, "1.4")]
    [InlineData(20, 31, "1.6")]
    [InlineData(20, 99, "5.0")]
    [InlineData(1001, 1051, "1.0")]
    [InlineData(1001, 1052, "1.1")]
    [InlineData(999, 1048, "1.0")]
    [InlineData(999, 1049, "1.1")]
    public async Task InstructorAggregation_RatingArithmeticMatchesIntAverage(
        int count, int sum, string expected)
    {
        await using var db = CreateContext();
        AddContent(db, "course", 1, "Rating");
        var remaining = sum - count;
        for (var index = 0; index < count; index++)
        {
            var increment = Math.Min(remaining, 4);
            remaining -= increment;
            db.CourseComments.Add(new CourseComment
            {
                Id = index + 1, CourseId = 1, UserId = $"r-{index}", Rating = 1 + increment,
                CreatedAt = Now.AddYears(-1).UtcDateTime
            });
        }
        db.SaveChanges();
        var result = await Overview(db);
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture),
            Assert.Single(result.TopContent).AverageRating);
        AssertTopContentBaseline(db, result);
    }

    [Theory]
    [InlineData(SystemDashboardPeriod.Last7Days)]
    [InlineData(SystemDashboardPeriod.Last30Days)]
    [InlineData(SystemDashboardPeriod.CurrentYear)]
    public async Task InstructorAggregation_PreservesStatusAndDateBoundaries(SystemDashboardPeriod period)
    {
        await using var db = CreateContext();
        AddContent(db, "course", 1, "Eligible", GeneralStatus.InActive, BusinessStatus.PendingReview);
        AddContent(db, "course", 2, "Deleted", GeneralStatus.Deleted);
        AddContent(db, "exam", 2, "Other instructor", owner: "other");
        var range = (await Overview(db, period)).Range;
        var dates = new[] { range.ComparisonStartUtc.AddTicks(-1), range.ComparisonStartUtc,
            range.StartUtc.AddTicks(-1), range.StartUtc, range.EndUtc.AddTicks(-1), range.EndUtc };
        for (var i = 0; i < dates.Length; i++)
            AddPurchase(db, "course", 1, $"date-{i}", i + 1, dates[i], 10m, enrolledAt: dates[i]);
        AddPurchase(db, "course", 1, "inactive", 20, range.StartUtc, 999m,
            enrollmentStatus: GeneralStatus.InActive);
        AddPurchase(db, "course", 1, "deleted", 21, range.StartUtc, 999m,
            enrollmentStatus: GeneralStatus.Deleted);
        AddPurchase(db, "course", 1, "failed", 22, range.StartUtc, 999m, orderStatus: OrderStatus.Failed);
        AddPurchase(db, "course", 1, "order-deleted", 23, range.StartUtc, 999m,
            orderGeneralStatus: GeneralStatus.Deleted);
        AddPurchase(db, "course", 1, "unpaid", 24, null, 999m);
        AddPurchase(db, "course", 2, "hidden", 25, range.StartUtc, 999m);
        AddPurchase(db, "exam", 2, "other", 26, range.StartUtc, 999m);
        // A deleted student is still included by the existing inner join (no status filter).
        db.Users.Local.Single(x => x.Id == "date-3").Status = GeneralStatus.Deleted;
        db.SaveChanges();
        var result = await Overview(db, period);
        AssertContent(Assert.Single(result.TopContent), "course", 1, 5, 20m, null);
        Assert.Equal(20m, result.Kpis.Revenue);
        Assert.Equal(5, result.Kpis.NewEnrollments);
        AssertTopContentBaseline(db, result);
    }

    [Fact]
    public async Task InstructorAggregation_TopFivePreservesAllSortKeysAndStableTies()
    {
        await using var db = CreateContext();
        AddContent(db, "course", 90, "Same"); // Deliberately not ID order.
        AddContent(db, "course", 1, "Same");
        AddContent(db, "course", 2, "Alpha");
        AddContent(db, "course", 3, "Revenue");
        AddContent(db, "exam", 90, "Same");
        AddContent(db, "exam", 1, "Same");
        AddContent(db, "exam", 2, "Enrollments");
        AddContent(db, "exam", 3, "Empty");
        AddPurchase(db, "course", 3, "a", 1, Now.AddDays(-1).UtcDateTime, 10m);
        AddPurchase(db, "exam", 2, "a", 2, Now.AddDays(-1).UtcDateTime, 0m);
        AddPurchase(db, "exam", 2, "b", 3, Now.AddDays(-1).UtcDateTime, 0m);
        db.SaveChanges();
        var result = await Overview(db);
        Assert.Equal(new[] { ("course", 3), ("exam", 2), ("course", 2), ("exam", 3), ("course", 90) },
            result.TopContent.Select(x => (x.ContentType, x.ContentId)));
        AssertTopContentBaseline(db, result);
    }

    [Theory]
    // SHA-256 of the complete serialized VM captured from unmodified service HEAD
    // 696e8be456293b5ae1ea35ceb9b80b591a8a2b48 with this fixed fixture/clock.
    [InlineData(SystemDashboardPeriod.Last7Days, "EF4D885927E5FCD8B3EAB19EA6C2410493AB9939131B591E6A1DED94311637D8")]
    [InlineData(SystemDashboardPeriod.Last30Days, "389C2A9C98FC9E3021302982E0F61007990BC4BB04AA3ECCE76A193EAC2E8D48")]
    [InlineData(SystemDashboardPeriod.CurrentYear, "0256F1E281EBA612CF4DEEC8E6D521C8553C2943DE9449EE857B67701C4F20AF")]
    public async Task InstructorAggregation_EntireVmMatchesPreOptimizationSnapshot(
        SystemDashboardPeriod period, string expectedHash)
    {
        await using var db = CreateContext();
        SeedAggregationScenario(db);
        var result = await Overview(db, period);
        AssertTopContentBaseline(db, result);
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(result))));
        Assert.Equal(expectedHash, hash);
    }

    private static Task<InstructorDashboardVM> Overview(ApplicationDbContext db,
        SystemDashboardPeriod period = SystemDashboardPeriod.Last30Days)
        => new SystemDashboardService(db, new FixedTimeProvider(Now)).GetInstructorOverviewAsync("instructor", period);

    private static void AddContent(ApplicationDbContext db, string type, int id, string title,
        GeneralStatus status = GeneralStatus.Active, BusinessStatus business = BusinessStatus.Published,
        string owner = "instructor", decimal? promotion = null)
    {
        if (type == "course") db.Courses.Add(new Course
        {
            Id = id, Title = title, CreatorId = owner, CourseTypeId = 1, Price = 100m,
            PromotionPrice = promotion, Status = status, BusinessStatus = business, ThumbnailUrl = $"/{type}-{id}.png"
        });
        else db.Exams.Add(new Exam
        {
            Id = id, Title = title, CreatorId = owner, Price = 100m, PromotionPrice = promotion,
            Status = status, BusinessStatus = business, ThumbnailUrl = $"/{type}-{id}.png"
        });
    }

    private static void AddPurchase(ApplicationDbContext db, string type, int contentId, string student,
        int orderId, DateTime? paidAt, decimal? amount, bool snapshot = true, DateTime? enrolledAt = null,
        GeneralStatus enrollmentStatus = GeneralStatus.Active, OrderStatus orderStatus = OrderStatus.Paid,
        GeneralStatus orderGeneralStatus = GeneralStatus.Active)
    {
        if (!db.Users.Local.Any(x => x.Id == student)) db.Users.Add(User(student, GeneralStatus.InActive, Now.UtcDateTime));
        db.PaymentOrders.Add(new PaymentOrder
        {
            Id = orderId, Code = $"order-{orderId}", UserId = student, PaidAt = paidAt,
            TotalAmount = 9999m, OrderStatus = orderStatus, Status = orderGeneralStatus
        });
        if (snapshot) db.PaymentOrderItems.Add(new PaymentOrderItem
        {
            PaymentOrderId = orderId, ItemType = type == "course" ? OrderItemType.Course : OrderItemType.Exam,
            ItemId = contentId, UnitPrice = amount
        });
        if (type == "course") db.Enrollments.Add(new Enrollment
        {
            CourseId = contentId, UserId = student, PaymentOrderId = orderId,
            EnrolledAt = enrolledAt ?? paidAt ?? Now.AddDays(-1).UtcDateTime, Status = enrollmentStatus
        });
        else db.ExamEnrollments.Add(new ExamEnrollment
        {
            ExamId = contentId, UserId = student, PaymentOrderId = orderId,
            EnrolledAt = enrolledAt ?? paidAt ?? Now.AddDays(-1).UtcDateTime, Status = enrollmentStatus
        });
    }

    private static void SeedAggregationScenario(ApplicationDbContext db)
    {
        var random = new Random(505);
        var orderId = 0;
        foreach (var type in new[] { "course", "exam" })
        for (var id = 1; id <= 50; id++)
        {
            AddContent(db, type, id, $"Content {id:D3}",
                id == 49 ? GeneralStatus.Deleted : id % 3 == 0 ? GeneralStatus.InActive : GeneralStatus.Active,
                (BusinessStatus)(id % 4), id == 50 ? "other" : "instructor", id % 2 == 0 ? 70m : null);
            // Keep some content completely empty; colliding IDs and uneven rating counts are intentional.
            if (id % 7 == 0) continue;
            for (var student = 0; student < 5; student++)
            {
                var date = Now.AddDays(-random.Next(1, 90)).UtcDateTime;
                AddPurchase(db, type, id, $"student-{student}", ++orderId, date,
                    student == 0 ? 0m : student == 1 ? null : random.Next(1, 10000) / 100m,
                    snapshot: student != 2, enrolledAt: student == 3 ? date.AddDays(-90) : date,
                    enrollmentStatus: student == 4 ? GeneralStatus.InActive : GeneralStatus.Active);
            }
            for (var rating = 0; rating < id % 9; rating++)
            {
                var date = Now.AddDays(-rating * 60 - 1).UtcDateTime;
                if (type == "course") db.CourseComments.Add(new CourseComment
                {
                    Id = id * 10 + rating, CourseId = id, UserId = $"student-{rating % 5}", Rating = rating % 5 + 1,
                    Content = $"Review {id}-{rating}", CreatedAt = date,
                    Status = rating == 6 ? GeneralStatus.Deleted : GeneralStatus.Active,
                    ParentCommentId = rating == 7 ? id * 10 : null
                });
                else db.ExamComments.Add(new ExamComment
                {
                    Id = id * 10 + rating, ExamId = id, UserId = $"student-{rating % 5}", Rating = rating % 5 + 1,
                    Content = $"Review {id}-{rating}", CreatedAt = date
                });
            }
        }
        db.Conversations.Add(new Conversation { Id = 1, InstructorId = "instructor", StudentId = "student-0", CourseId = 1 });
        db.ChatMessages.Add(new ChatMessage
        {
            Id = 1, ConversationId = 1, SenderId = "student-0", Content = "Unread", IsRead = false,
            ClientMessageId = Guid.Parse("00000000-0000-0000-0000-000000000505"), CreatedAt = Now.AddHours(-1).UtcDateTime
        });
        // Sync SaveChanges intentionally avoids the async override's wall-clock audit stamping.
        db.SaveChanges();
        db.ChangeTracker.Clear();
    }

    private static void AssertContent(InstructorDashboardContentVM item, string type, int id,
        int enrollments, decimal revenue, decimal? average)
    {
        Assert.Equal(type, item.ContentType);
        Assert.Equal(id, item.ContentId);
        Assert.Equal(enrollments, item.Enrollments);
        Assert.Equal(revenue, item.Revenue);
        Assert.Equal(average, item.AverageRating);
    }

    // Independent reference: the pre-SYS-P05 row scans and int Average, not dictionary aggregation.
    // Materialize only this fixture's InMemory tables; never read application configuration.
    private static void AssertTopContentBaseline(ApplicationDbContext db, InstructorDashboardVM actual)
    {
        var courses = db.Courses.AsNoTracking().ToList();
        var exams = db.Exams.AsNoTracking().ToList();
        var users = db.Users.AsNoTracking().Select(x => x.Id).ToHashSet();
        var orders = db.PaymentOrders.AsNoTracking().ToList();
        var snapshots = db.PaymentOrderItems.AsNoTracking().ToList();
        var enrollmentRows = new List<(string ContentType, int ContentId)>();
        var revenueRows = new List<(string ContentType, int ContentId, decimal Amount)>();
        var ratings = new List<(string ContentType, int ContentId, int Rating)>();
        var contents = courses.Where(x => x.CreatorId == "instructor" && x.Status != GeneralStatus.Deleted)
            .Select(x => new InstructorDashboardContentVM { ContentType = "course", ContentId = x.Id,
                Title = x.Title, ThumbnailUrl = x.ThumbnailUrl, BusinessStatus = x.BusinessStatus })
            .Concat(exams.Where(x => x.CreatorId == "instructor" && x.Status != GeneralStatus.Deleted)
                .Select(x => new InstructorDashboardContentVM { ContentType = "exam", ContentId = x.Id,
                    Title = x.Title, ThumbnailUrl = x.ThumbnailUrl, BusinessStatus = x.BusinessStatus })).ToList();

        foreach (var item in contents)
        {
            var enrollments = item.ContentType == "course"
                ? db.Enrollments.AsNoTracking().Where(x => x.CourseId == item.ContentId).ToList()
                    .Select(x => (x.UserId, x.Status, x.EnrolledAt, x.PaymentOrderId))
                : db.ExamEnrollments.AsNoTracking().Where(x => x.ExamId == item.ContentId).ToList()
                    .Select(x => (x.UserId, x.Status, x.EnrolledAt, x.PaymentOrderId));
            foreach (var row in enrollments.Where(x => x.Status == GeneralStatus.Active))
            {
                if (users.Contains(row.UserId) && row.EnrolledAt >= actual.Range.StartUtc && row.EnrolledAt < actual.Range.EndUtc)
                    enrollmentRows.Add((item.ContentType, item.ContentId));
                var order = orders.SingleOrDefault(x => x.Id == row.PaymentOrderId);
                if (order is null || order.Status == GeneralStatus.Deleted || order.OrderStatus != OrderStatus.Paid
                    || !order.PaidAt.HasValue || order.PaidAt < actual.Range.StartUtc || order.PaidAt >= actual.Range.EndUtc) continue;
                var type = item.ContentType == "course" ? OrderItemType.Course : OrderItemType.Exam;
                var price = snapshots.SingleOrDefault(x => x.PaymentOrderId == order.Id && x.ItemType == type && x.ItemId == item.ContentId)?.UnitPrice;
                price ??= item.ContentType == "course"
                    ? courses.Single(x => x.Id == item.ContentId).PromotionPrice ?? courses.Single(x => x.Id == item.ContentId).Price
                    : exams.Single(x => x.Id == item.ContentId).PromotionPrice ?? exams.Single(x => x.Id == item.ContentId).Price;
                revenueRows.Add((item.ContentType, item.ContentId, price.Value));
            }
            var comments = item.ContentType == "course"
                ? db.CourseComments.AsNoTracking().Where(x => x.CourseId == item.ContentId).ToList()
                    .Select(x => (x.Status, x.ParentCommentId, x.Rating))
                : db.ExamComments.AsNoTracking().Where(x => x.ExamId == item.ContentId).ToList()
                    .Select(x => (x.Status, x.ParentCommentId, x.Rating));
            ratings.AddRange(comments.Where(x => x.Status != GeneralStatus.Deleted && x.ParentCommentId == null
                    && x.Rating.HasValue && x.Rating >= 1 && x.Rating <= 5)
                .Select(x => (item.ContentType, item.ContentId, x.Rating!.Value)));
        }

        var expected = contents.Select(item =>
        {
            var itemRatings = ratings.Where(x => x.ContentType == item.ContentType && x.ContentId == item.ContentId)
                .Select(x => x.Rating).ToList();
            return new InstructorDashboardContentVM
            {
                ContentType = item.ContentType, ContentId = item.ContentId, Title = item.Title,
                ThumbnailUrl = item.ThumbnailUrl, BusinessStatus = item.BusinessStatus,
                Enrollments = enrollmentRows.Count(x => x.ContentType == item.ContentType && x.ContentId == item.ContentId),
                Revenue = revenueRows.Where(x => x.ContentType == item.ContentType && x.ContentId == item.ContentId).Sum(x => x.Amount),
                AverageRating = itemRatings.Count == 0 ? null : Math.Round((decimal)itemRatings.Average(), 1)
            };
        }).OrderByDescending(x => x.Revenue).ThenByDescending(x => x.Enrollments).ThenBy(x => x.Title).Take(5).ToList();
        Assert.Equal(JsonSerializer.Serialize(expected), JsonSerializer.Serialize(actual.TopContent));
    }
}
