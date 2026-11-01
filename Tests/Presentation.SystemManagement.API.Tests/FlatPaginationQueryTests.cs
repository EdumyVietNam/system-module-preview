using System.Data.Common;
using System.Linq.Expressions;
using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services;
using Presentation.Services.Interfaces;
using Presentation.SystemManagement.API.Controllers;
using Xunit;

namespace Presentation.SystemManagement.API.Tests;

public sealed class FlatPaginationQueryTests
{
    [Fact]
    public void ProposeAllowsAuthenticatedUsersWithoutOpeningManagementActions()
    {
        var controller = typeof(CourseController);
        var authorize = Assert.Single(controller.GetCustomAttributes(typeof(Microsoft.AspNetCore.Authorization.AuthorizeAttribute), true)
            .Cast<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>());
        Assert.Null(authorize.Policy);
        foreach (var action in new[] { "GetActive", "Pagination", "GetById", "Delete" })
            Assert.Equal(AuthorizePolicies.AdminOrMaintainer, Assert.Single(controller.GetMethod(action)!
                .GetCustomAttributes(typeof(Microsoft.AspNetCore.Authorization.AuthorizeAttribute), true)
                .Cast<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>()).Policy);
    }

    [Theory]
    [InlineData(9100)]
    [InlineData(9101)]
    public async Task ProposeIncludesSiblingCategoryAndExcludesPurchasedAndCart(int categoryId)
    {
        await using var test = await Fixture.Create();
        test.Db.CAT_SubjectCategories.AddRange(
            new CAT_SubjectCategory { Id = 9100, Code = "it", Name = "IT" },
            new CAT_SubjectCategory { Id = 9101, Code = "ai", Name = "AI", ParentId = 9100 },
            new CAT_SubjectCategory { Id = 9102, Code = "web", Name = "Web", ParentId = 9100 });
        foreach (var course in test.Db.Courses)
        {
            course.SubjectCategoryId = course.Id == 9003 ? 9102 : 9101;
            course.BusinessStatus = BusinessStatus.Published;
        }
        test.Db.Enrollments.AddRange(
            new Enrollment { CourseId = 9001, UserId = "query-owner", Status = GeneralStatus.Active },
            new Enrollment { CourseId = 9002, UserId = "query-owner", Status = GeneralStatus.InActive });
        await test.Db.SaveChangesAsync();
        test.Db.ChangeTracker.Clear();
        test.Commands.Sql.Clear();
        test.Commands.CaptureAsync = true;
        var repository = new Presentation.Repository.Repositories.CourseRepository(test.Db);
        var result = await repository.GetProposedAsync(categoryId, "query-owner");
        Assert.Equal(9003, Assert.Single(result).Id);
        Assert.Contains(test.Commands.Sql, sql => sql.Contains("LIMIT") && sql.Contains("random", StringComparison.OrdinalIgnoreCase));
        Assert.Empty(test.Db.ChangeTracker.Entries<Course>());
    }

    [Fact]
    public async Task ProposeLimitsToSevenUniqueCourses()
    {
        await using var test = await Fixture.Create();
        test.Db.CAT_SubjectCategories.Add(new CAT_SubjectCategory { Id = 9100, Code = "it", Name = "IT" });
        for (var id = 9200; id < 9212; id++)
            test.Db.Courses.Add(new Course { Id = id, Title = "Course", CourseTypeId = 9001,
                CreatorId = "query-owner", SubjectCategoryId = 9100, BusinessStatus = BusinessStatus.Published });
        await test.Db.SaveChangesAsync();
        var result = await new Presentation.Repository.Repositories.CourseRepository(test.Db)
            .GetProposedAsync(9100, "query-owner");
        Assert.Equal(7, result.Count);
        Assert.Equal(7, result.Select(x => x.Id).Distinct().Count());
    }

    [Theory]
    [InlineData(null, 3, 9003)]
    [InlineData(" LAP   TRINH ", 2, 9002)]
    [InlineData("không tồn tại", 0, 0)]
    public async Task CoursePagination_PagesInSqlOrUsesNormalizedSnapshot(string? keyword, int count, int expectedId)
    {
        await using var test = await Fixture.Create();
        var mapper = new Mock<IMapper>();
        mapper.Setup(x => x.Map<List<CourseVM>>(It.IsAny<object>()))
            .Returns((object source) => ((IEnumerable<Course>)source)
                .Select(x => new CourseVM { Id = x.Id, Title = x.Title }).ToList());
        var controller = new CourseController(NullLogger<CourseController>.Instance, mapper.Object, Localizers(),
            Read<ICourseService, Course>(test.Db.Courses), Read<IExamService, Exam>(test.Db.Exams),
            Mock.Of<IReferenceChecker>(), Read<IEnrollmentService, Enrollment>(test.Db.Enrollments),
            Read<ICourseSectionService, CourseSection>(test.Db.CourseSections),
            Read<ILessonService, Lesson>(test.Db.Lessons), Read<IResourceService, Resource>(test.Db.Resources), Mock.Of<IChatService>());

        var response = Assert.IsType<OkObjectResult>(controller.Pagination(new PagingRequest
            { PageNumber = 1, PageSize = 1, Keyword = keyword }));
        var page = Assert.IsType<PagingResponse<CourseVM>>(response.Value);
        Assert.Equal(count, page.TotalRecords);
        if (expectedId == 0) Assert.Empty(page.Records!);
        else Assert.Equal(expectedId, Assert.Single(page.Records!).Id);
        if (keyword == null)
        {
            Assert.Contains("COUNT(*)", test.Commands.Sql[0], StringComparison.OrdinalIgnoreCase);
            Assert.Contains("LIMIT", test.Commands.Sql[1]);
            Assert.Contains("OFFSET", test.Commands.Sql[1]);
        }
        else Assert.DoesNotContain("LIMIT", test.Commands.Sql[0]);
        Assert.Empty(test.Db.ChangeTracker.Entries<Course>());
    }

    [Theory]
    [InlineData(null, 3)]
    [InlineData("dAng   ky", 2)]
    public async Task NotificationPagination_CountsAfterNormalizedSearch(string? keyword, int count)
    {
        await using var test = await Fixture.Create();
        var mapper = new Mock<IMapper>();
        mapper.Setup(x => x.Map<List<CatNotificationTypeVM>>(It.IsAny<object>()))
            .Returns((object source) => ((IEnumerable<CAT_NotificationType>)source)
                .Select(x => new CatNotificationTypeVM { Id = x.Id, Name = x.Name! }).ToList());
        var controller = new CatNotificationTypeController(NullLogger<CatNotificationTypeController>.Instance,
            mapper.Object, Read<ICatNotificationTypeService, CAT_NotificationType>(test.Db.CAT_NotificationTypes),
            Mock.Of<IReferenceChecker>(), Localizers(), test.Db);
        var response = Assert.IsType<OkObjectResult>(await controller.Pagination(new PagingRequest
            { PageNumber = 2, PageSize = 1, Keyword = keyword }));
        var page = Assert.IsType<PagingResponse<CatNotificationTypeVM>>(response.Value);
        Assert.Equal(count, page.TotalRecords);
        Assert.Equal(9002 - (keyword == null ? 0 : 1), Assert.Single(page.Records!).Id);
        if (keyword == null) Assert.Contains("LIMIT", test.Commands.Sql[1]);
        else Assert.Single(test.Commands.Sql);
    }

    private static IStringLocalizerFactory Localizers()
    {
        var localizer = new Mock<IStringLocalizer>();
        localizer.Setup(x => x[It.IsAny<string>()]).Returns((string key) => new LocalizedString(key, key));
        var factory = new Mock<IStringLocalizerFactory>();
        factory.Setup(x => x.Create(It.IsAny<string>(), It.IsAny<string>())).Returns(localizer.Object);
        return factory.Object;
    }

    private static TService Read<TService, TEntity>(IQueryable<TEntity> query)
        where TService : class, IEntityServices<TEntity> where TEntity : class
    {
        var mock = new Mock<TService>();
        mock.Setup(x => x.GetMany(It.IsAny<Expression<Func<TEntity, bool>>>(),
                It.IsAny<Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>>()))
            .Returns((Expression<Func<TEntity, bool>> filter, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? order) =>
                order == null ? query.Where(filter) : order(query.Where(filter)));
        return mock.Object;
    }

    private sealed class Commands : DbCommandInterceptor
    {
        public List<string> Sql { get; } = [];
        public bool CaptureAsync { get; set; }
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            if (CaptureAsync) Sql.Add(command.CommandText);
            return ValueTask.FromResult(result);
        }
        public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData,
            InterceptionResult<DbDataReader> result) { Sql.Add(command.CommandText); return result; }
    }

    private sealed class Fixture(SqliteConnection connection, ApplicationDbContext db, Commands commands) : IAsyncDisposable
    {
        public ApplicationDbContext Db { get; } = db;
        public Commands Commands { get; } = commands;
        public static async Task<Fixture> Create()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var commands = new Commands();
            var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection).AddInterceptors(commands).Options);
            await db.Database.EnsureCreatedAsync();
            db.Users.Add(new ApplicationUser { Id = "query-owner", FullName = "Teacher" });
            db.CAT_CourseTypes.Add(new CAT_CourseType { Id = 9001, Name = "Type" });
            for (var index = 1; index <= 4; index++)
            {
                var created = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                db.Courses.Add(new Course { Id = 9000 + index, CourseTypeId = 9001, CreatorId = "query-owner",
                    Title = index == 3 ? "Ngoại ngữ" : "Lập trình", CreatedAt = created,
                    Status = index == 4 ? GeneralStatus.Deleted : GeneralStatus.Active });
                db.CAT_NotificationTypes.Add(new CAT_NotificationType { Id = 9000 + index,
                    Code = $"query-{index}", Name = index == 3 ? "Thanh toán" : "ĐĂNG KÝ", CreatedAt = created,
                    Status = index == 4 ? GeneralStatus.Deleted : GeneralStatus.Active });
            }
            await db.SaveChangesAsync();
            db.ChangeTracker.Clear();
            commands.Sql.Clear();
            return new Fixture(connection, db, commands);
        }
        public async ValueTask DisposeAsync() { await Db.DisposeAsync(); await connection.DisposeAsync(); }
    }
}
