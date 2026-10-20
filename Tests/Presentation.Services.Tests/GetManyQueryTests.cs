using Pgvector.EntityFrameworkCore;
using System.Data.Common;
using System.Linq.Expressions;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Repository;
using Presentation.Repository.Repositories;
using Presentation.Services.Interfaces;
using Presentation.Services.interfaces;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

public sealed class GetManyQueryTests
{
    [Fact]
    public async Task GetMany_DefersExecutionAndPagesInSql()
    {
        await using var test = await Fixture.Create();
        var service = new EntityServices<CAT_Tag>(new Repository<CAT_Tag>(test.Db));
        var query = service.GetMany(x => x.Id >= 9000, q => q.OrderByDescending(x => x.Id));
        Assert.Empty(test.Commands.Sql);

        var page = query.Skip(2).Take(3).ToList();
        Assert.Equal(new[] { 9010, 9009, 9008 }, page.Select(x => x.Id));
        Assert.Contains("LIMIT", Assert.Single(test.Commands.Sql));
        Assert.Contains("OFFSET", test.Commands.Sql[0]);
        Assert.Equal(3, test.Db.ChangeTracker.Entries<CAT_Tag>().Count());
    }

    [Fact]
    public async Task GetMany_ProjectsCountsAndChecksExistenceWithoutTrackingEntities()
    {
        await using var test = await Fixture.Create();
        var repository = new Repository<CAT_Tag>(test.Db);
        var names = repository.GetMany(x => x.Id >= 9000, x => x.Name, q => q.OrderBy(x => x.Id));
        Assert.Empty(test.Commands.Sql);
        Assert.Equal(2, names.Take(2).ToList().Count);
        Assert.DoesNotContain("\"Description\"", test.Commands.Sql[0]);
        Assert.Equal(12, repository.GetMany(x => x.Id >= 9000).Count());
        Assert.True(repository.GetMany(x => x.Id == 9001).Any());
        Assert.Contains("COUNT(*)", test.Commands.Sql[1], StringComparison.OrdinalIgnoreCase);
        Assert.Contains("EXISTS", test.Commands.Sql[2], StringComparison.OrdinalIgnoreCase);
        Assert.Empty(test.Db.ChangeTracker.Entries());
    }

    [Fact]
    public async Task GetMany_KeepsTrackingForUpdates()
    {
        await using var test = await Fixture.Create();
        var repository = new Repository<CAT_Tag>(test.Db);
        var entities = repository.GetMany(x => x.Id >= 9000).ToList();
        foreach (var entity in entities) entity.Status = GeneralStatus.InActive;
        repository.SaveChanges();
        test.Db.ChangeTracker.Clear();
        Assert.Equal(12, repository.GetMany(x => x.Id >= 9000 && x.Status == GeneralStatus.InActive).Count());
    }

    [Fact]
    public async Task EnrollmentExistence_ExecutesAsyncExists()
    {
        await using var test = await Fixture.Create();
        var service = new EnrollmentService(new EnrollmentRepository(test.Db));
        Assert.True(await service.HasActiveStudentsAsync(9001));
        Assert.False(await service.HasActiveStudentsAsync(9002));
        Assert.All(test.Commands.Sql, sql => Assert.Contains("EXISTS", sql));
        Assert.Empty(test.Db.ChangeTracker.Entries());
    }

    [Theory]
    [InlineData(null, 12)]
    [InlineData(" LAP   TRINH ", 6)]
    public async Task ExamPagination_LimitsDetailsAndCountsQuestionsInSql(string? keyword, int total)
    {
        await using var test = await Fixture.Create();
        var mapper = new Mock<IMapper>();
        mapper.Setup(x => x.Map<List<ExamVM>>(It.IsAny<object>()))
            .Returns((object source) => ((IEnumerable<Exam>)source)
                .Select(x => new ExamVM { Id = x.Id, Title = x.Title }).ToList());
        var service = new ExamService(new ExamRepository(test.Db), mapper.Object);
        var result = service.GetPaginationCustom(new PagingRequest { PageNumber = 1, PageSize = 2, Keyword = keyword });
        Assert.Equal(total, result.TotalRecords);
        Assert.Equal(new[] { 9012, keyword == null ? 9011 : 9010 }, result.Records!.Select(x => x.Id));
        Assert.Equal(1, result.Records![0].TotalQuestions);
        Assert.Equal("Course", result.Records[0].CourseName);
        var pageSql = test.Commands.Sql.Last();
        Assert.Contains("LIMIT", pageSql);
        Assert.Contains("COUNT(*)", pageSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("JOIN \"ExamQuestions\"", pageSql);
        Assert.Empty(test.Db.ChangeTracker.Entries());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Overview_AggregatesDistinctLearnersAndRatingsInSql(bool empty)
    {
        await using var test = await Fixture.Create();
        if (empty)
        {
            foreach (var course in test.Db.Courses) course.BusinessStatus = BusinessStatus.Draft;
            foreach (var exam in test.Db.Exams) exam.BusinessStatus = BusinessStatus.Draft;
            await test.Db.SaveChangesAsync();
            test.Db.ChangeTracker.Clear();
            test.Commands.Sql.Clear();
        }
        var manager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(test.Db),
            Options.Create(new IdentityOptions()), new PasswordHasher<ApplicationUser>(), [], [],
            new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(), null!, NullLogger<UserManager<ApplicationUser>>.Instance);
        var service = new InstructorOverviewService(
            Read<IUserService, ApplicationUser>(test.Db.Users),
            Read<ICourseService, Course>(test.Db.Courses),
            Read<IExamService, Exam>(test.Db.Exams),
            Read<IEnrollmentService, Enrollment>(test.Db.Enrollments),
            Read<IExamEnrollmentService, ExamEnrollment>(test.Db.ExamEnrollments),
            Read<ICourseCommentService, CourseComment>(test.Db.CourseComments),
            Read<IExamCommentService, ExamComment>(test.Db.ExamComments),
            Read<ICatOccupationService, CAT_Occupation>(test.Db.CAT_Occupations),
            Read<ICatLevelService, CAT_Level>(test.Db.CAT_Levels), manager);

        var result = await service.GetAsync("query-owner");
        Assert.NotNull(result);
        Assert.Equal(empty ? 0 : 1, result.CourseCount);
        Assert.Equal(empty ? 0 : 11, result.ExamCount);
        Assert.Equal(empty ? 0 : 1, result.TotalStudents);
        Assert.Equal(empty ? 0 : 2, result.TotalReviews);
        Assert.Equal(empty ? 0.0 : 4.5, result.AverageRating);
        Assert.Contains(test.Commands.Sql, sql => sql.Contains("UNION ALL") && sql.Contains("DISTINCT"));
        Assert.Equal(2, test.Commands.Sql.Count(sql => sql.Contains("sum(", StringComparison.OrdinalIgnoreCase)));
        Assert.DoesNotContain(test.Commands.Sql, sql => sql.Contains("\"Content\""));
        Assert.Empty(test.Db.ChangeTracker.Entries<ApplicationUser>());
        Assert.Empty(test.Db.ChangeTracker.Entries<CourseComment>());
        Assert.Empty(test.Db.ChangeTracker.Entries<ExamComment>());
    }

    [Fact]
    public async Task InstructorPagination_LoadsOnlyPageAndItsUsersWithoutKeyword()
    {
        await using var test = await Fixture.Create();
        var service = new InstructorRequestService(new InstructorRequestRepository(test.Db),
            new ApplicationUserRepository(test.Db), Read<IUserDocumentService, UserDocument>(test.Db.UserDocuments),
            Read<IProvinceService, CAT_Province>(test.Db.CAT_Provinces),
            Read<ICatOccupationService, CAT_Occupation>(test.Db.CAT_Occupations),
            Read<ICatLevelService, CAT_Level>(test.Db.CAT_Levels),
            Read<ICatInstructorApplicationRequirementService, CAT_InstructorApplicationRequirement>(test.Db.CAT_InstructorApplicationRequirements));
        var result = service.GetPagination(new PagingRequest { PageNumber = 2, PageSize = 2 });
        Assert.Equal(12, result.TotalRecords);
        Assert.Equal(new[] { 9010, 9009 }, result.Records!.Select(x => x.Id));
        Assert.Contains("LIMIT", test.Commands.Sql[1]);
        Assert.DoesNotContain("\"PasswordHash\"", test.Commands.Sql[0]);
        Assert.Empty(test.Db.ChangeTracker.Entries<InstructorRequest>());
    }

    [Fact]
    public void Npgsql_TranslatesPagingProjectionAndCombinedAggregates()
    {
        using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=localhost;Database=query_translation;Username=unused;Password=unused", postgres => postgres.UseVector()).Options);
        var repository = new Repository<Exam>(db);
        var pageSql = repository.GetMany(x => x.Status == GeneralStatus.Active)
            .OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id).Skip(20).Take(20)
            .Select(x => new { x.Id, TotalQuestions = x.ExamQuestions.Count(), CourseName = x.Course!.Title }).ToQueryString();
        Assert.Contains("LIMIT", pageSql);
        Assert.Contains("OFFSET", pageSql);
        Assert.Contains("count(*)", pageSql);
        var courseIds = new Repository<Course>(db).GetMany(x => x.CreatorId == "owner").Select(x => x.Id);
        var examIds = repository.GetMany(x => x.CreatorId == "owner").Select(x => x.Id);
        var learners = db.Enrollments.Where(x => courseIds.Contains(x.CourseId)).Select(x => x.UserId)
            .Concat(db.ExamEnrollments.Where(x => examIds.Contains(x.ExamId)).Select(x => x.UserId)).Distinct();
        var learnerSql = learners.GroupBy(x => 1).Select(g => g.Count()).ToQueryString();
        Assert.Contains("UNION ALL", learnerSql);
        Assert.Contains("count(", learnerSql);
        var ratingSql = db.CourseComments.Where(x => courseIds.Contains(x.CourseId) && x.Rating.HasValue)
            .GroupBy(x => 1).Select(g => new { Count = g.Count(), Sum = g.Sum(x => x.Rating!.Value) }).ToQueryString();
        Assert.Contains("sum(", ratingSql);
        Assert.Contains("count(*)", ratingSql);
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
        public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData,
            InterceptionResult<DbDataReader> result) { Sql.Add(command.CommandText); return result; }
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
            CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        { Sql.Add(command.CommandText); return ValueTask.FromResult(result); }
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
            db.Users.AddRange(new ApplicationUser { Id = "query-owner", FullName = "Teacher" },
                new ApplicationUser { Id = "query-student", FullName = "Student" });
            var role = await db.Roles.SingleAsync(x => x.NormalizedName == "INSTRUCTOR");
            db.UserRoles.Add(new IdentityUserRole<string> { UserId = "query-owner", RoleId = role.Id });
            db.CAT_CourseTypes.Add(new CAT_CourseType { Id = 9001, Name = "Type" });
            db.Courses.Add(new Course { Id = 9001, Title = "Course", CourseTypeId = 9001, CreatorId = "query-owner", BusinessStatus = BusinessStatus.Published });
            db.Questions.Add(new Question { Id = 9001, CreatorId = "query-owner" });
            for (var index = 1; index <= 12; index++)
            {
                db.CAT_Tags.Add(new CAT_Tag { Id = 9000 + index, Code = $"query-{index}", Name = $"Tag {index}" });
                db.Exams.Add(new Exam { Id = 9000 + index, Title = index % 2 == 0 ? "Lập trình" : "Ngoại ngữ",
                    CreatorId = "query-owner", BusinessStatus = BusinessStatus.Published,
                    CourseId = index == 12 ? 9001 : null, CreatedAt = new DateTime(2026, 1, index, 0, 0, 0, DateTimeKind.Utc) });
                db.InstructorRequests.Add(new InstructorRequest { Id = 9000 + index, UserId = "query-student",
                    CreatedAt = new DateTime(2026, 1, index, 0, 0, 0, DateTimeKind.Utc) });
            }
            db.ExamQuestions.Add(new ExamQuestion { ExamId = 9012, QuestionId = 9001 });
            db.Enrollments.Add(new Enrollment { CourseId = 9001, UserId = "query-student" });
            db.ExamEnrollments.Add(new ExamEnrollment { ExamId = 9001, UserId = "query-student" });
            db.CourseComments.Add(new CourseComment { Id = 9001, CourseId = 9001, UserId = "query-student", Content = "Good", Rating = 5 });
            db.ExamComments.Add(new ExamComment { Id = 9001, ExamId = 9001, UserId = "query-student", Content = "Good", Rating = 4 });
            await db.SaveChangesAsync();
            db.ChangeTracker.Clear();
            commands.Sql.Clear();
            return new Fixture(connection, db, commands);
        }
        public async ValueTask DisposeAsync() { await Db.DisposeAsync(); await connection.DisposeAsync(); }
    }
}
