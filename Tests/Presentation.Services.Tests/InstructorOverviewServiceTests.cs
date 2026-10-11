using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using System.Linq.Expressions;
using Presentation.Services;
using Presentation.Services.Interfaces;
using Presentation.Services.interfaces;
using Presentation.Services.Services;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Xunit;

namespace Presentation.Services.Tests;

public sealed class InstructorOverviewServiceTests
{
    [Theory]
    [InlineData("missing", GeneralStatus.Active, true)]
    [InlineData("owner", GeneralStatus.InActive, true)]
    [InlineData("owner", GeneralStatus.Deleted, true)]
    [InlineData("owner", GeneralStatus.Active, false)]
    public async Task GetAsync_RejectsUnavailableOrNonInstructorUsers(string id, GeneralStatus status, bool instructor)
    {
        await using var db = CreateDb();
        await SeedUser(db, status, instructor);
        Assert.Null(await CreateService(db).GetAsync(id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Teacher biography")]
    public async Task GetAsync_ReturnsPublicIdentityAndZeroCounts(string? description)
    {
        await using var db = CreateDb();
        await SeedUser(db);
        db.Users.Single().Description = description;
        await db.SaveChangesAsync();
        var result = await CreateService(db).GetAsync("owner");
        Assert.NotNull(result);
        Assert.Equal("owner", result.Id);
        Assert.Equal("Teacher", result.FullName);
        Assert.Equal("/avatar.png", result.AvatarUrl);
        Assert.Equal(description, result.Description);
        Assert.Equal(0, result.CourseCount);
        Assert.Equal(0, result.ExamCount);
    }

    [Fact]
    public async Task GetAsync_CountsOnlyOwnedPublicContentRegardlessOfPriceRegistrationsOrPurchases()
    {
        await using var db = CreateDb();
        await SeedUser(db);
        var id = 1;
        foreach (var status in Enum.GetValues<GeneralStatus>())
        foreach (var business in Enum.GetValues<BusinessStatus>())
        {
            db.Courses.Add(new Course { Id = id, CreatorId = "owner", Status = status, BusinessStatus = business });
            db.Exams.Add(new Exam { Id = id++, CreatorId = "owner", Status = status, BusinessStatus = business });
        }
        db.Courses.AddRange(
            new Course { Id = 100, CreatorId = "owner", Status = GeneralStatus.Active, BusinessStatus = BusinessStatus.Published, Price = 100 },
            new Course { Id = 101, CreatorId = "other", Status = GeneralStatus.Active, BusinessStatus = BusinessStatus.Published });
        db.Exams.AddRange(
            new Exam { Id = 100, CreatorId = "owner", Status = GeneralStatus.Active, BusinessStatus = BusinessStatus.Published, Price = 100 },
            new Exam { Id = 101, CreatorId = "other", Status = GeneralStatus.Active, BusinessStatus = BusinessStatus.Published },
            new Exam { Id = 102, CreatorId = "owner", Status = GeneralStatus.Active, BusinessStatus = BusinessStatus.Published, CourseId = 100 },
            new Exam { Id = 103, CreatorId = "owner", Status = GeneralStatus.Active, BusinessStatus = BusinessStatus.Published, LessonId = 1 },
            new Exam { Id = 104, CreatorId = "owner", Status = GeneralStatus.Active, BusinessStatus = BusinessStatus.Published, CourseId = 100, LessonId = 1 });
        await db.SaveChangesAsync();
        var service = CreateService(db);
        var before = await service.GetAsync("owner");
        Assert.Equal(2, before!.CourseCount);
        Assert.Equal(2, before.ExamCount);

        db.PaymentOrders.Add(new PaymentOrder { Id = 1, UserId = "student", OrderStatus = OrderStatus.Paid, TotalAmount = 200 });
        db.Enrollments.Add(new Enrollment { CourseId = 100, UserId = "student", PaymentOrderId = 1, Status = GeneralStatus.Active });
        db.ExamEnrollments.Add(new ExamEnrollment { ExamId = 100, UserId = "student", PaymentOrderId = 1, Status = GeneralStatus.Active });
        await db.SaveChangesAsync();
        var after = await service.GetAsync("owner");
        Assert.Equal(before.CourseCount, after!.CourseCount);
        Assert.Equal(before.ExamCount, after.ExamCount);
    }

    [Fact]
    public async Task GetAsync_HonorsCancellation()
    {
        await using var db = CreateDb();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            CreateService(db).GetAsync("owner", new CancellationToken(true)));
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(10, 20)]
    [InlineData(99, 99)]
    public async Task GetAsync_MapsOccupationAndLevelNamesWithoutLoadedNavigation(int? occupationId, int? levelId)
    {
        await using var db = CreateDb();
        await SeedUser(db);
        db.CAT_Occupations.Add(new CAT_Occupation { Id = 10, Name = "Teacher" });
        db.CAT_Levels.Add(new CAT_Level { Id = 20, Name = "Master" });
        var instructor = db.Users.Single();
        instructor.OccupationId = occupationId;
        instructor.LevelId = levelId;
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var result = await CreateService(db).GetAsync("owner");
        Assert.NotNull(result);
        Assert.Equal(occupationId == 10 ? "Teacher" : null, result.Job);
        Assert.Equal(levelId == 20 ? "Master" : null, result.level);
    }

    private static InstructorOverviewService CreateService(ApplicationDbContext db)
    {
        var users = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db),
            Options.Create(new IdentityOptions()), new PasswordHasher<ApplicationUser>(), [], [],
            new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(), null!, NullLogger<UserManager<ApplicationUser>>.Instance);
        return new InstructorOverviewService(
            ReadService<IUserService, ApplicationUser>(db.Users),
            ReadService<ICourseService, Course>(db.Courses),
            ReadService<IExamService, Exam>(db.Exams),
            ReadService<ICatOccupationService, CAT_Occupation>(db.CAT_Occupations),
            ReadService<ICatLevelService, CAT_Level>(db.CAT_Levels), users);
    }

    private static TService ReadService<TService, TEntity>(IQueryable<TEntity> query)
        where TService : class, IEntityServices<TEntity> where TEntity : class
    {
        var service = new Mock<TService>(MockBehavior.Strict);
        service.Setup(item => item.GetMany(It.IsAny<Expression<Func<TEntity, bool>>>(),
                It.IsAny<Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>>()))
            .Returns((Expression<Func<TEntity, bool>> filter,
                Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy) => query.Where(filter).ToList());
        return service.Object;
    }

    private static ApplicationDbContext CreateDb() => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static async Task SeedUser(ApplicationDbContext db, GeneralStatus status = GeneralStatus.Active, bool instructor = true)
    {
        db.Users.Add(new ApplicationUser { Id = "owner", FullName = "Teacher", AvatarUrl = "/avatar.png", Status = status });
        db.Roles.AddRange(new IdentityRole("Instructor") { Id = "instructor", NormalizedName = "INSTRUCTOR" }, new IdentityRole("Admin") { Id = "admin" });
        db.UserRoles.Add(new IdentityUserRole<string> { UserId = "owner", RoleId = "admin" });
        if (instructor) db.UserRoles.Add(new IdentityUserRole<string> { UserId = "owner", RoleId = "instructor" });
        await db.SaveChangesAsync();
    }
}
