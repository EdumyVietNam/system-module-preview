using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.SystemDashboard;
using Presentation.Models;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

public sealed partial class SystemDashboardServiceTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 9, 24, 3, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task GetOverviewAsync_AggregatesBusinessDataAndUsesHighestRole()
    {
        await using var db = CreateContext();
        await SeedAsync(db);
        var service = new SystemDashboardService(db, new FixedTimeProvider(Now));

        var result = await service.GetOverviewAsync(SystemDashboardPeriod.Last30Days);

        Assert.Equal(Now.UtcDateTime, result.GeneratedAtUtc);
        Assert.Equal(3, result.Kpis.TotalUsers);
        Assert.Equal(2, result.Kpis.ActiveContent);
        Assert.Equal(100m, result.Kpis.Revenue);
        Assert.Equal(100m, result.Kpis.RevenueChangePercent);
        Assert.Equal(3, result.Kpis.PendingActions);
        Assert.Equal(3, result.Kpis.NewPendingActionsLast24Hours);
        Assert.Equal(30, result.RevenueTrend.Points.Count);

        Assert.Equal(2, result.RecentTransactions.Count);
        Assert.Equal("txn-2", result.RecentTransactions[0].Code);
        Assert.Contains(result.RecentTransactions, transaction => transaction.Code == "PAY-CURRENT");
        Assert.Equal("Admin", result.RoleDistribution.Single(x => x.Role == "Admin").Role);
        Assert.Equal(1, result.RoleDistribution.Single(x => x.Role == "Admin").Count);
        Assert.Equal(1, result.RoleDistribution.Single(x => x.Role == "Instructor").Count);
        Assert.Equal(1, result.RoleDistribution.Single(x => x.Role == "User").Count);
        Assert.Equal(0, result.RoleDistribution.Single(x => x.Role == "Maintainer").Count);
    }

    [Theory]
    [InlineData(SystemDashboardPeriod.Last7Days, 7, "day")]
    [InlineData(SystemDashboardPeriod.Last30Days, 30, "day")]
    [InlineData(SystemDashboardPeriod.CurrentYear, 9, "month")]
    public async Task GetOverviewAsync_ReturnsExpectedPeriodBuckets(
        SystemDashboardPeriod period,
        int expectedPoints,
        string expectedGranularity)
    {
        await using var db = CreateContext();
        await SeedAsync(db);
        var service = new SystemDashboardService(db, new FixedTimeProvider(Now));

        var result = await service.GetOverviewAsync(period);

        Assert.Equal(expectedPoints, result.RevenueTrend.Points.Count);
        Assert.Equal(expectedGranularity, result.Range.Granularity);
    }

    [Fact]
    public async Task GetInstructorOverviewAsync_OnlyAggregatesOwnedContentAndItemRevenue()
    {
        await using var db = CreateContext();
        await SeedAsync(db);
        var service = new SystemDashboardService(db, new FixedTimeProvider(Now));

        var result = await service.GetInstructorOverviewAsync(
            "instructor",
            SystemDashboardPeriod.Last30Days);

        Assert.Equal(2, result.Kpis.PublishedContent);
        Assert.Equal(1, result.Kpis.DraftContent);
        Assert.Equal(1, result.Kpis.TotalStudents);
        Assert.Equal(1, result.Kpis.NewEnrollments);
        Assert.Equal(80m, result.Kpis.Revenue);
        Assert.Equal(5m, result.Kpis.AverageRating);
        Assert.Equal(1, result.Kpis.UnreadMessages);
        Assert.Equal(30, result.PerformanceTrend.Points.Count);
        Assert.Equal(80m, result.TopContent.First().Revenue);
        Assert.Single(result.RecentEnrollments);
        Assert.Single(result.RecentReviews);
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    private static async Task SeedAsync(ApplicationDbContext db)
    {
        var adminRole = new IdentityRole("Admin") { Id = "role-admin", NormalizedName = "ADMIN" };
        var maintainerRole = new IdentityRole("Maintainer") { Id = "role-maintainer", NormalizedName = "MAINTAINER" };
        var instructorRole = new IdentityRole("Instructor") { Id = "role-instructor", NormalizedName = "INSTRUCTOR" };
        var userRole = new IdentityRole("User") { Id = "role-user", NormalizedName = "USER" };
        db.Roles.AddRange(adminRole, maintainerRole, instructorRole, userRole);

        var admin = User("admin", GeneralStatus.Active, Now.AddDays(-4).UtcDateTime);
        var instructor = User("instructor", GeneralStatus.Active, Now.AddDays(-10).UtcDateTime);
        var student = User("student", GeneralStatus.InActive, Now.AddDays(-50).UtcDateTime);
        var deleted = User("deleted", GeneralStatus.Deleted, Now.AddDays(-2).UtcDateTime);
        db.Users.AddRange(admin, instructor, student, deleted);
        db.UserRoles.AddRange(
            new IdentityUserRole<string> { UserId = admin.Id, RoleId = adminRole.Id },
            new IdentityUserRole<string> { UserId = admin.Id, RoleId = userRole.Id },
            new IdentityUserRole<string> { UserId = instructor.Id, RoleId = instructorRole.Id },
            new IdentityUserRole<string> { UserId = instructor.Id, RoleId = userRole.Id },
            new IdentityUserRole<string> { UserId = student.Id, RoleId = userRole.Id },
            new IdentityUserRole<string> { UserId = deleted.Id, RoleId = userRole.Id });

        db.Courses.AddRange(
            new Course
            {
                Id = 1,
                Title = "Published course",
                CreatorId = instructor.Id,
                CourseTypeId = 1,
                Price = 80m,
                Status = GeneralStatus.Active,
                BusinessStatus = BusinessStatus.Published,
                CreatedAt = Now.AddDays(-2).UtcDateTime
            },
            new Course
            {
                Id = 2,
                Title = "Course under review",
                CreatorId = instructor.Id,
                CourseTypeId = 1,
                Status = GeneralStatus.Active,
                BusinessStatus = BusinessStatus.PendingReview,
                SubmittedAt = Now.AddHours(-3).UtcDateTime,
                CreatedAt = Now.AddHours(-3).UtcDateTime
            },
            new Course
            {
                Id = 3,
                Title = "Draft course",
                CreatorId = instructor.Id,
                CourseTypeId = 1,
                Status = GeneralStatus.Active,
                BusinessStatus = BusinessStatus.Draft,
                CreatedAt = Now.AddHours(-4).UtcDateTime
            });
        db.Exams.Add(new Exam
        {
            Id = 1,
            Title = "Published exam",
            CreatorId = instructor.Id,
            Price = 30m,
            Status = GeneralStatus.Active,
            BusinessStatus = BusinessStatus.Published,
            CreatedAt = Now.AddDays(-3).UtcDateTime
        });

        db.InstructorRequests.Add(new InstructorRequest
        {
            Id = 1,
            UserId = student.Id,
            RequestStatus = 0,
            Status = GeneralStatus.Active,
            CreatedAt = Now.AddHours(-2).UtcDateTime
        });

        db.PaymentOrders.AddRange(
            new PaymentOrder
            {
                Id = 1,
                Code = "PAY-CURRENT",
                UserId = student.Id,
                TotalAmount = 100m,
                OrderStatus = OrderStatus.Paid,
                PaidAt = Now.AddDays(-2).UtcDateTime,
                Status = GeneralStatus.Active
            },
            new PaymentOrder
            {
                Id = 2,
                Code = "PAY-PREVIOUS",
                UserId = student.Id,
                TotalAmount = 50m,
                OrderStatus = OrderStatus.Paid,
                PaidAt = Now.AddDays(-35).UtcDateTime,
                Status = GeneralStatus.Active
            },
            new PaymentOrder
            {
                Id = 3,
                Code = "PAY-FAILED",
                UserId = student.Id,
                TotalAmount = 999m,
                OrderStatus = OrderStatus.Failed,
                PaidAt = Now.AddDays(-1).UtcDateTime,
                Status = GeneralStatus.Active
            });

        db.PaymentTransactions.AddRange(
            new PaymentTransaction
            {
                Id = 1,
                PaymentOrderId = 1,
                PaymentCode = "PAY-CURRENT",
                GatewayTransactionId = "txn-1",
                Gateway = "VCB",
                TransferAmount = 100m,
                ProcessStatus = TransactionProcessStatus.Matched,
                TransactionDate = Now.AddHours(-1).UtcDateTime,
                CreatedAt = Now.AddHours(-1).UtcDateTime,
                Status = GeneralStatus.Active
            },
            new PaymentTransaction
            {
                Id = 2,
                GatewayTransactionId = "txn-2",
                TransferAmount = 75m,
                ProcessStatus = TransactionProcessStatus.Unmatched,
                TransactionDate = Now.AddMinutes(-30).UtcDateTime,
                CreatedAt = Now.AddMinutes(-30).UtcDateTime,
                Status = GeneralStatus.Active
            });

        db.Enrollments.Add(new Enrollment
        {
            UserId = student.Id,
            CourseId = 1,
            EnrolledAt = Now.AddDays(-2).UtcDateTime,
            Status = GeneralStatus.Active,
            PaymentOrderId = 1
        });
        db.ExamEnrollments.Add(new ExamEnrollment
        {
            UserId = student.Id,
            ExamId = 1,
            EnrolledAt = Now.AddDays(-35).UtcDateTime,
            Status = GeneralStatus.Active,
            PaymentOrderId = 2
        });
        db.CourseComments.Add(new CourseComment
        {
            Id = 1,
            CourseId = 1,
            UserId = student.Id,
            Content = "Great course",
            Rating = 5,
            Status = GeneralStatus.Active,
            CreatedAt = Now.AddDays(-1).UtcDateTime
        });
        db.Conversations.Add(new Conversation
        {
            Id = 1,
            CourseId = 1,
            StudentId = student.Id,
            InstructorId = instructor.Id,
            Status = GeneralStatus.Active
        });
        db.ChatMessages.Add(new ChatMessage
        {
            Id = 1,
            ClientMessageId = Guid.NewGuid(),
            ConversationId = 1,
            SenderId = student.Id,
            Content = "I need help",
            IsRead = false,
            CreatedAt = Now.AddHours(-1).UtcDateTime
        });

        await db.SaveChangesAsync();

        // ApplicationDbContext stamps audit columns on insert. Restore the
        // scenario timestamps so this fixed-clock test remains deterministic.
        db.InstructorRequests.Local.Single(request => request.Id == 1).CreatedAt =
            Now.AddHours(-2).UtcDateTime;
        db.PaymentTransactions.Local.Single(transaction => transaction.Id == 2).CreatedAt =
            Now.AddMinutes(-30).UtcDateTime;
        db.CourseComments.Local.Single(comment => comment.Id == 1).CreatedAt =
            Now.AddDays(-1).UtcDateTime;
        await db.SaveChangesAsync();
    }

    private static ApplicationUser User(string id, GeneralStatus status, DateTime createdAt)
        => new()
        {
            Id = id,
            UserName = $"{id}@edumy.test",
            NormalizedUserName = $"{id.ToUpperInvariant()}@EDUMY.TEST",
            Email = $"{id}@edumy.test",
            NormalizedEmail = $"{id.ToUpperInvariant()}@EDUMY.TEST",
            FullName = id,
            Status = status,
            CreatedAt = createdAt
        };

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
