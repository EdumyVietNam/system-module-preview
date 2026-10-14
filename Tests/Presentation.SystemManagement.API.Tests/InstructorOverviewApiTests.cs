using System.Net;
using System.Linq.Expressions;
using AutoMapper;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Presentation.Services;
using Presentation.Repository.Repositories;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Autofac;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Presentation.Common.Constants;
using Presentation.Configurations;
using Presentation.Context.CoreDBModelContext;
using Presentation.Extensions;
using Presentation.Extensions.AutofacDependencies;
using Presentation.Models;
using Presentation.Services.Interfaces;
using Presentation.Services.interfaces;
using Presentation.Services.Services;
using Presentation.SystemManagement.API.Controllers;
using Xunit;

namespace Presentation.SystemManagement.API.Tests;

public sealed class InstructorOverviewApiTests
{
    private const string Route = "/system-module/api/v2/SystemDashboard/instructors/owner/overview";

    [Theory]
    [InlineData(null)]
    [InlineData("buyer")]
    [InlineData("visitor")]
    public async Task Overview_IsPublicAndReturnsOnlyApprovedFieldsWithViewerIndependentCounts(string? viewer)
    {
        using var server = await CreateServer();
        using var client = server.CreateClient();
        if (viewer != null) client.DefaultRequestHeaders.Add("X-Test-User", viewer);
        var response = await client.GetAsync(Route);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        var data = json.RootElement.GetProperty("data");
        Assert.Equal(new[] { "avatarUrl", "averageRating", "courseCount", "description", "examCount", "fullName", "id", "job", "level", "totalReviews", "totalStudents" },
            data.EnumerateObject().Select(p => p.Name).OrderBy(name => name));
        Assert.Equal("owner", data.GetProperty("id").GetString());
        Assert.Equal("Teacher", data.GetProperty("fullName").GetString());
        Assert.Equal("/avatar.png", data.GetProperty("avatarUrl").GetString());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("description").ValueKind);
        Assert.Equal("Teacher", data.GetProperty("job").GetString());
        Assert.Equal("Master", data.GetProperty("level").GetString());
        Assert.Equal(1, data.GetProperty("courseCount").GetInt32());
        Assert.Equal(1, data.GetProperty("examCount").GetInt32());
        Assert.Equal(1, data.GetProperty("totalStudents").GetInt32());
        Assert.Equal(0, data.GetProperty("totalReviews").GetInt32());
        Assert.Equal(0.0, data.GetProperty("averageRating").GetDouble());
        Assert.DoesNotContain("private@example.test", json.RootElement.GetRawText());
        Assert.DoesNotContain("private-phone", json.RootElement.GetRawText());
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("inactive")]
    [InlineData("deleted")]
    [InlineData("student")]
    public async Task Overview_UnavailableInstructorReturns404(string instructor)
    {
        using var server = await CreateServer();
        using var client = server.CreateClient();
        var response = await client.GetAsync(Route.Replace("/owner/", $"/{instructor}/"));
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Overview_InstructorWithoutContentReturns200AndZeroCounts()
    {
        using var server = await CreateServer();
        using var client = server.CreateClient();
        var response = await client.GetAsync(Route.Replace("/owner/", "/empty/"));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var data = json.RootElement.GetProperty("data");
        Assert.Equal(JsonValueKind.Null, data.GetProperty("job").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("level").ValueKind);
        Assert.Equal(0, data.GetProperty("courseCount").GetInt32());
        Assert.Equal(0, data.GetProperty("examCount").GetInt32());
    }

    [Theory]
    [InlineData("/system-module/api/v2/SystemDashboard")]
    [InlineData("/system-module/api/v2/SystemDashboard/instructor")]
    public async Task InternalDashboards_StillRequireAuthentication(string route)
    {
        using var server = await CreateServer();
        using var client = server.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(route)).StatusCode);
        client.DefaultRequestHeaders.Add("X-Test-User", "visitor");
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(route)).StatusCode);
    }

    [Fact]
    public void OverviewService_IsResolvedByProductionAutofacConvention()
    {
        using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var builder = new ContainerBuilder();
        builder.RegisterModule<ServicesModule>();
        builder.RegisterInstance(ReadService<IUserService, ApplicationUser>(db.Users));
        builder.RegisterInstance(ReadService<IEnrollmentService, Enrollment>(db.Enrollments));
        builder.RegisterInstance(ReadService<IExamEnrollmentService, ExamEnrollment>(db.ExamEnrollments));
        builder.RegisterInstance(ReadService<ICourseCommentService, CourseComment>(db.CourseComments));
        builder.RegisterInstance(ReadService<IExamCommentService, ExamComment>(db.ExamComments));
        builder.RegisterInstance<ICourseService>(new CourseService(new CourseRepository(db)));
        builder.RegisterInstance<IExamService>(new ExamService(new ExamRepository(db), Mock.Of<IMapper>()));
        builder.RegisterInstance<ICatOccupationService>(new CatOccupationService(new OccupationRepository(db)));
        builder.RegisterInstance<ICatLevelService>(new CatLevelService(new LevelRepository(db)));
        builder.RegisterInstance(new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db),
            Options.Create(new IdentityOptions()), new PasswordHasher<ApplicationUser>(), [], [],
            new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(), null!, NullLogger<UserManager<ApplicationUser>>.Instance));
        using var container = builder.Build();
        using var scope = container.BeginLifetimeScope();
        Assert.IsType<InstructorOverviewService>(scope.Resolve<IInstructorOverviewService>());
    }

    private static async Task<TestServer> CreateServer()
    {
        var database = Guid.NewGuid().ToString();
        var server = new TestServer(new WebHostBuilder()
            .ConfigureServices(services =>
            {
                services.AddLogging();
                services.AddLocalization(options => options.ResourcesPath = "Resources");
                services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(database));
                services.AddIdentityCore<ApplicationUser>().AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
                services.AddScoped(provider => ReadService<IUserService, ApplicationUser>(provider.GetRequiredService<ApplicationDbContext>().Users));
                services.AddScoped(provider => ReadService<IEnrollmentService, Enrollment>(provider.GetRequiredService<ApplicationDbContext>().Enrollments));
                services.AddScoped(provider => ReadService<IExamEnrollmentService, ExamEnrollment>(provider.GetRequiredService<ApplicationDbContext>().ExamEnrollments));
                services.AddScoped(provider => ReadService<ICourseCommentService, CourseComment>(provider.GetRequiredService<ApplicationDbContext>().CourseComments));
                services.AddScoped(provider => ReadService<IExamCommentService, ExamComment>(provider.GetRequiredService<ApplicationDbContext>().ExamComments));
                services.AddScoped<ICourseService>(provider => new CourseService(new CourseRepository(provider.GetRequiredService<ApplicationDbContext>())));
                services.AddScoped<IExamService>(provider => new ExamService(new ExamRepository(provider.GetRequiredService<ApplicationDbContext>()), Mock.Of<IMapper>()));
                services.AddScoped<ICatOccupationService>(provider => new CatOccupationService(new OccupationRepository(provider.GetRequiredService<ApplicationDbContext>())));
                services.AddScoped<ICatLevelService>(provider => new CatLevelService(new LevelRepository(provider.GetRequiredService<ApplicationDbContext>())));
                services.AddSingleton(TimeProvider.System);
                services.AddScoped<IInstructorOverviewService, InstructorOverviewService>();
                services.AddScoped<ISystemDashboardService, SystemDashboardService>();
                services.AddAuthentication("test").AddScheme<AuthenticationSchemeOptions, ViewerAuthentication>("test", _ => { });
                services.AddAuthorization(options =>
                {
                    options.AddPolicy(AuthorizePolicies.AdminOrMaintainer, policy => policy.RequireRole("Admin", "Maintainer"));
                    options.AddPolicy(AuthorizePolicies.InstructorOnly, policy => policy.RequireRole("Instructor"));
                });
                services.AddControllers(options =>
                {
                    options.Filters.Add(typeof(ReturnResponseAttribute));
                    options.Filters.Add(new AuthorizeFilter());
                    options.Conventions.Insert(0, new RoutingConfiguration(new RouteAttribute("system-module/api/v2")));
                }).AddApplicationPart(typeof(SystemDashboardController).Assembly);
            })
            .Configure(app =>
            {
                app.UseRouting();
                app.UseAuthentication();
                app.UseAuthorization();
                app.UseEndpoints(endpoints => endpoints.MapControllers());
            }));
        try
        {
            using var scope = server.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Roles.Add(new IdentityRole("Instructor") { Id = "role-instructor", NormalizedName = "INSTRUCTOR" });
            foreach (var id in new[] { "owner", "empty", "inactive", "deleted", "student" })
            {
                db.Users.Add(new ApplicationUser
                {
                    Id = id, FullName = "Teacher", AvatarUrl = "/avatar.png", Email = "private@example.test", PhoneNumber = "private-phone",
                    Status = id == "inactive" ? GeneralStatus.InActive : id == "deleted" ? GeneralStatus.Deleted : GeneralStatus.Active
                });
                if (id != "student") db.UserRoles.Add(new IdentityUserRole<string> { UserId = id, RoleId = "role-instructor" });
            }
            db.CAT_Occupations.Add(new CAT_Occupation { Id = 10, Name = "Teacher" });
            db.CAT_Levels.Add(new CAT_Level { Id = 20, Name = "Master" });
            db.Users.Local.Single(user => user.Id == "owner").OccupationId = 10;
            db.Users.Local.Single(user => user.Id == "owner").LevelId = 20;
            db.Courses.Add(new Course { Id = 1, CreatorId = "owner", Status = GeneralStatus.Active, BusinessStatus = BusinessStatus.Published });
            db.Exams.Add(new Exam { Id = 1, CreatorId = "owner", Status = GeneralStatus.Active, BusinessStatus = BusinessStatus.Published });
            db.PaymentOrders.Add(new PaymentOrder { Id = 1, UserId = "buyer", OrderStatus = OrderStatus.Paid });
            db.Enrollments.Add(new Enrollment { UserId = "buyer", CourseId = 1, PaymentOrderId = 1, Status = GeneralStatus.Active });
            db.ExamEnrollments.Add(new ExamEnrollment { UserId = "buyer", ExamId = 1, PaymentOrderId = 1, Status = GeneralStatus.Active });
            await db.SaveChangesAsync();
            return server;
        }
        catch
        {
            server.Dispose();
            throw;
        }
    }

    private static TService ReadService<TService, TEntity>(IQueryable<TEntity> query)
        where TService : class, IEntityServices<TEntity> where TEntity : class
    {
        var service = new Mock<TService>(MockBehavior.Strict);
        service.Setup(item => item.GetMany(It.IsAny<Expression<Func<TEntity, bool>>>(),
                It.IsAny<Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>>()))
            .Returns((Expression<Func<TEntity, bool>> filter,
                Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy) => orderBy is null ? query.Where(filter) : orderBy(query.Where(filter)));
        return service.Object;
    }

    private sealed class ViewerAuthentication(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("X-Test-User", out var viewer))
                return Task.FromResult(AuthenticateResult.NoResult());
            var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, viewer.ToString()) }, Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
        }
    }
}
