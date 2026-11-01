using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using System.Globalization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Presentation.Common.Constants;
using Presentation.Configurations;
using Presentation.Context.CoreDBModelContext;
using Presentation.Extensions;
using Presentation.Models;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;
using Presentation.SystemManagement.API.Controllers;
using Xunit;

namespace Presentation.SystemManagement.API.Tests;

public sealed class ReportApiTests
{
    private const string Path = "/system-module/api/v2/Report";

    [Fact]
    public async Task AnonymousCreate_IsChallenged()
    {
        await using var test = await Fixture.Create();
        using var response = await test.Client.PostAsJsonAsync(Path, new { courseId = 1, content = "Issue" });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData(1, null, HttpStatusCode.Created)]
    [InlineData(null, 10, HttpStatusCode.Created)]
    [InlineData(null, 11, HttpStatusCode.Created)]
    [InlineData(null, 12, HttpStatusCode.Created)]
    [InlineData(2, null, HttpStatusCode.Forbidden)]
    [InlineData(null, 13, HttpStatusCode.Forbidden)]
    [InlineData(null, 14, HttpStatusCode.Forbidden)]
    [InlineData(99, null, HttpStatusCode.NotFound)]
    public async Task Create_UsesTargetEntitlement(int? courseId, int? examId, HttpStatusCode expected)
    {
        await using var test = await Fixture.Create();
        test.Authenticate("student");
        if (examId == 12)
            await test.WithDb(async db =>
            {
                var exam = await db.Exams.AsNoTracking().SingleAsync(e => e.Id == 12);
                var lesson = await db.Lessons.AsNoTracking().SingleAsync(l => l.Id == 1);
                var section = await db.CourseSections.AsNoTracking().SingleAsync(s => s.Id == 1);
                Assert.Null(exam.CourseId);
                Assert.Equal(1, exam.LessonId);
                Assert.Equal(1, lesson.SectionId);
                Assert.Equal(1, section.CourseId);
            });
        using var response = await test.Client.PostAsJsonAsync(Path,
            new { courseId, examId, content = "  Broken question  " });
        Assert.Equal(expected, response.StatusCode);
        if (expected != HttpStatusCode.Created) return;
        using var json = await Read(response);
        var report = json.RootElement.GetProperty("data");
        Assert.Equal("Broken question", report.GetProperty("content").GetString());
        Assert.Equal((int)ReportStatus.Pending, report.GetProperty("reportStatus").GetInt32());
        Assert.Equal("student", report.GetProperty("userId").GetString());
        Assert.False(string.IsNullOrWhiteSpace(report.GetProperty("targetTitle").GetString()));
        await test.WithDb(async db =>
        {
            var entity = await db.Reports.SingleAsync();
            Assert.Equal(GeneralStatus.Active, entity.Status);
            Assert.Equal("student", entity.CreatedBy);
            Assert.Null(entity.ResolvedBy);
        });
    }

    [Theory]
    [InlineData(null, null, "issue")]
    [InlineData(1, 10, "issue")]
    [InlineData(0, null, "issue")]
    [InlineData(1, null, "  ")]
    public async Task Create_RejectsInvalidBody(int? courseId, int? examId, string content)
    {
        await using var test = await Fixture.Create();
        test.Authenticate("student");
        using var response = await test.Client.PostAsJsonAsync(Path, new { courseId, examId, content });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await test.WithDb(async db => Assert.Empty(await db.Reports.ToListAsync()));
    }

    [Fact]
    public async Task RepeatedReportsAndMyPage_DoNotLeakAnotherUser()
    {
        await using var test = await Fixture.Create();
        test.Authenticate("student");
        var first = await test.CreateCourse();
        var second = await test.CreateCourse();
        Assert.NotEqual(first, second);
        test.Authenticate("other");
        using var otherPage = await test.Client.PostAsJsonAsync(Path + "/my/Pagination",
            new { pageNumber = 1, pageSize = 10 });
        Assert.Equal(HttpStatusCode.OK, otherPage.StatusCode);
        using var otherJson = await Read(otherPage);
        Assert.Equal(0, otherJson.RootElement.GetProperty("data").GetProperty("totalRecords").GetInt32());
        using var hidden = await test.Client.GetAsync(Path + "/" + first);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);

        test.Authenticate("student");
        using var ownPage = await test.Client.PostAsJsonAsync(Path + "/my/Pagination",
            new { pageNumber = 1, pageSize = 1, targetType = 0, reportStatus = 0 });
        using var ownJson = await Read(ownPage);
        var data = ownJson.RootElement.GetProperty("data");
        Assert.Equal(2, data.GetProperty("totalRecords").GetInt32());
        Assert.Equal(second, data.GetProperty("records")[0].GetProperty("id").GetInt32());
    }

    [Fact]
    public async Task AdminCanFilterReadResolve_OnlyOnce_WithoutChangingTargetStatus()
    {
        await using var test = await Fixture.Create();
        test.Authenticate("student");
        var id = await test.CreateCourse();
        using var blocked = await test.Client.PutAsJsonAsync(Path + $"/{id}/resolve",
            new { resolutionNote = "Fixed" });
        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);

        test.Authenticate("maintainer", "Maintainer");
        using var maintainerList = await test.Client.PostAsJsonAsync(Path + "/Pagination",
            new { pageNumber = 1, pageSize = 10 });
        Assert.Equal(HttpStatusCode.Forbidden, maintainerList.StatusCode);
        using var maintainerDetail = await test.Client.GetAsync(Path + "/" + id);
        Assert.Equal(HttpStatusCode.NotFound, maintainerDetail.StatusCode);

        test.Authenticate("admin", "Admin");
        using var list = await test.Client.PostAsJsonAsync(Path + "/Pagination",
            new { pageNumber = 1, pageSize = 10, reportStatus = 0, targetType = 0,
                targetId = 1, createdFromUtc = DateTime.UtcNow.AddDays(-1),
                createdToUtc = DateTime.UtcNow.AddDays(1) });
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        using var listJson = await Read(list);
        Assert.Equal(1, listJson.RootElement.GetProperty("data").GetProperty("totalRecords").GetInt32());
        using var detail = await test.Client.GetAsync(Path + "/" + id);
        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        using var resolved = await test.Client.PutAsJsonAsync(Path + $"/{id}/resolve",
            new { resolutionNote = "  Fixed  " });
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        using var json = await Read(resolved);
        var report = json.RootElement.GetProperty("data");
        Assert.Equal((int)ReportStatus.Resolved, report.GetProperty("reportStatus").GetInt32());
        Assert.Equal("Fixed", report.GetProperty("resolutionNote").GetString());
        Assert.Equal("admin", report.GetProperty("resolvedBy").GetString());
        Assert.Equal("Admin", report.GetProperty("resolverName").GetString());
        Assert.True(report.GetProperty("resolvedAt").GetDateTime() <= DateTime.UtcNow);
        using var again = await test.Client.PutAsJsonAsync(Path + $"/{id}/resolve",
            new { resolutionNote = "Second" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        await test.WithDb(async db =>
        {
            Assert.Equal(GeneralStatus.Active, (await db.Reports.SingleAsync()).Status);
            Assert.Equal(GeneralStatus.Active, (await db.Courses.SingleAsync(c => c.Id == 1)).Status);
        });
    }

    [Fact]
    public async Task SoftDeletedCourse_DoesNotEraseHistoricalReport()
    {
        await using var test = await Fixture.Create();
        test.Authenticate("student");
        var id = await test.CreateCourse();
        await test.WithDb(async db =>
        {
            (await db.Courses.SingleAsync(c => c.Id == 1)).Status = GeneralStatus.Deleted;
            await db.SaveChangesAsync();
        });
        using var history = await test.Client.GetAsync(Path + "/" + id);
        Assert.Equal(HttpStatusCode.OK, history.StatusCode);
        using var json = await Read(history);
        Assert.Equal("Course One", json.RootElement.GetProperty("data").GetProperty("targetTitle").GetString());
        using var newReport = await test.Client.PostAsJsonAsync(Path,
            new { courseId = 1, content = "New issue" });
        Assert.Equal(HttpStatusCode.NotFound, newReport.StatusCode);
    }

    [Theory]
    [InlineData("{\"pageNumber\":0,\"pageSize\":10}")]
    [InlineData("{\"pageNumber\":2147483647,\"pageSize\":20}")]
    [InlineData("{\"pageNumber\":1,\"pageSize\":10,\"reportStatus\":5}")]
    [InlineData("{\"pageNumber\":1,\"pageSize\":10,\"targetType\":4}")]
    [InlineData("{\"pageNumber\":1,\"pageSize\":10,\"sortBy\":\"content\"}")]
    [InlineData("{\"pageNumber\":1,\"pageSize\":10,\"targetId\":1}")]
    [InlineData("{\"pageNumber\":1,\"pageSize\":10,\"createdFromUtc\":\"2026-10-31T00:00:00Z\",\"createdToUtc\":\"2026-10-30T00:00:00Z\"}")]
    public async Task AdminPage_RejectsInvalidFilters(string body)
    {
        await using var test = await Fixture.Create();
        test.Authenticate("admin", "Admin");
        using var response = await test.Client.PostAsync(Path + "/Pagination",
            new StringContent(body, System.Text.Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ConcurrentResolve_AllowsOneWinner()
    {
        await using var test = await Fixture.Create();
        test.Authenticate("student");
        var id = await test.CreateCourse();
        test.Authenticate("admin", "Admin");
        var first = test.Client.PutAsJsonAsync(Path + $"/{id}/resolve", new { resolutionNote = "A" });
        var second = test.Client.PutAsJsonAsync(Path + $"/{id}/resolve", new { resolutionNote = "B" });
        using var a = await first;
        using var b = await second;
        Assert.Contains(HttpStatusCode.OK, new[] { a.StatusCode, b.StatusCode });
        Assert.Contains(HttpStatusCode.Conflict, new[] { a.StatusCode, b.StatusCode });
    }

    [Fact]
    public async Task Resolve_ValidatesNoteAndMissingReport()
    {
        await using var test = await Fixture.Create();
        test.Authenticate("student");
        var id = await test.CreateCourse();
        test.Authenticate("admin", "Admin");
        using var blank = await test.Client.PutAsJsonAsync(Path + $"/{id}/resolve",
            new { resolutionNote = "  " });
        Assert.Equal(HttpStatusCode.BadRequest, blank.StatusCode);
        using var longNote = await test.Client.PutAsJsonAsync(Path + $"/{id}/resolve",
            new { resolutionNote = new string('x', ReportController.MaxResolutionNoteLength + 1) });
        Assert.Equal(HttpStatusCode.BadRequest, longNote.StatusCode);
        using var missing = await test.Client.PutAsJsonAsync(Path + "/999/resolve",
            new { resolutionNote = "Fixed" });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        await test.WithDb(async db =>
            Assert.Equal(ReportStatus.Pending, (await db.Reports.SingleAsync()).ReportStatus));
    }

    [Fact]
    public async Task ContentLengthAndOwnResolvedDetail_AreEnforced()
    {
        await using var test = await Fixture.Create();
        test.Authenticate("student");
        using var tooLong = await test.Client.PostAsJsonAsync(Path,
            new { courseId = 1, content = new string('x', ReportController.MaxContentLength + 1) });
        Assert.Equal(HttpStatusCode.BadRequest, tooLong.StatusCode);
        var id = await test.CreateCourse();
        test.Authenticate("admin", "Admin");
        using var resolved = await test.Client.PutAsJsonAsync(Path + $"/{id}/resolve",
            new { resolutionNote = "Handled" });
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        test.Authenticate("student");
        using var detail = await test.Client.GetAsync(Path + "/" + id);
        using var json = await Read(detail);
        Assert.Equal(HttpStatusCode.OK, detail.StatusCode);
        Assert.Equal("Handled", json.RootElement.GetProperty("data")
            .GetProperty("resolutionNote").GetString());
    }

    [Fact]
    public async Task AdminPage_FiltersResolvedAndExamTargets()
    {
        await using var test = await Fixture.Create();
        test.Authenticate("student");
        await test.CreateCourse();
        using var examCreate = await test.Client.PostAsJsonAsync(Path,
            new { examId = 10, content = "Exam problem" });
        using var created = await Read(examCreate);
        var examReportId = created.RootElement.GetProperty("data").GetProperty("id").GetInt32();
        test.Authenticate("admin", "Admin");
        using var resolved = await test.Client.PutAsJsonAsync(Path + $"/{examReportId}/resolve",
            new { resolutionNote = "Done" });
        Assert.Equal(HttpStatusCode.OK, resolved.StatusCode);
        using var page = await test.Client.PostAsJsonAsync(Path + "/Pagination",
            new { pageNumber = 1, pageSize = 10, reportStatus = 1, targetType = 1,
                targetId = 10, sortBy = "reportStatus" });
        using var json = await Read(page);
        var data = json.RootElement.GetProperty("data");
        Assert.Equal(1, data.GetProperty("totalRecords").GetInt32());
        Assert.Equal(examReportId, data.GetProperty("records")[0].GetProperty("id").GetInt32());
        await test.WithDb(async db =>
        {
            var exam = await db.Exams.AsNoTracking().SingleAsync(e => e.Id == 10);
            Assert.Equal(GeneralStatus.Active, exam.Status);
            Assert.Equal(BusinessStatus.Published, exam.BusinessStatus);
        });
    }

    [Theory]
    [InlineData("en", "Provide exactly one positive courseId or examId.")]
    [InlineData("vi", "Chỉ truyền một courseId hoặc examId là số dương.")]
    public async Task ValidationError_UsesRequestedLanguageAndEnvelope(string language, string message)
    {
        await using var test = await Fixture.Create();
        test.Authenticate("student");
        using var request = new HttpRequestMessage(HttpMethod.Post, Path)
        {
            Content = JsonContent.Create(new { content = "Issue" })
        };
        request.Headers.AcceptLanguage.ParseAdd(language);
        using var response = await test.Client.SendAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = await Read(response);
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(message, json.RootElement.GetProperty("error").GetString());
    }

    private static Task<JsonDocument> Read(HttpResponseMessage response) =>
        JsonDocument.ParseAsync(response.Content.ReadAsStream());

    private sealed class Fixture(SqliteConnection keeper, TestServer server, SymmetricSecurityKey key)
        : IAsyncDisposable
    {
        public HttpClient Client { get; } = server.CreateClient();

        public static async Task<Fixture> Create()
        {
            var connectionString = $"Data Source=report-{Guid.NewGuid():N};Mode=Memory;Cache=Shared;Default Timeout=30";
            var keeper = new SqliteConnection(connectionString);
            await keeper.OpenAsync();
            var key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));
            var server = new TestServer(new WebHostBuilder()
                .ConfigureServices(services =>
                {
                    services.AddLogging();
                    services.AddLocalization(options => options.ResourcesPath = "Resources");
                    services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
                    services.AddScoped<IReportService, ReportService>();
                    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
                    {
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true,
                            ValidateIssuerSigningKey = true, ValidIssuer = "report-tests",
                            ValidAudience = "report-tests", IssuerSigningKey = key,
                            RoleClaimType = ClaimTypes.Role, NameClaimType = ClaimTypes.NameIdentifier
                        };
                    });
                    services.AddAuthorization(options =>
                    {
                        options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
                        options.AddPolicy(AuthorizePolicies.AdminOnly, policy => policy.RequireRole("Admin"));
                    });
                    services.AddControllers(options =>
                    {
                        options.Filters.Add(typeof(ReturnResponseAttribute));
                        options.Filters.Add(new AuthorizeFilter());
                        options.Conventions.Insert(0,
                            new RoutingConfiguration(new RouteAttribute("system-module/api/v2")));
                    }).AddApplicationPart(typeof(ReportController).Assembly);
                })
                .Configure(app =>
                {
                    app.UseRequestLocalization(new RequestLocalizationOptions
                    {
                        DefaultRequestCulture = new RequestCulture("en"),
                        SupportedCultures = [new CultureInfo("en"), new CultureInfo("vi")],
                        SupportedUICultures = [new CultureInfo("en"), new CultureInfo("vi")]
                    });
                    app.UseRouting();
                    app.UseAuthentication();
                    app.UseAuthorization();
                    app.UseEndpoints(endpoints => endpoints.MapControllers());
                }));
            var fixture = new Fixture(keeper, server, key);
            try
            {
                await fixture.WithDb(async db =>
                {
                    await db.Database.EnsureCreatedAsync();
                    db.Users.AddRange(
                        new ApplicationUser { Id = "student", FullName = "Student" },
                        new ApplicationUser { Id = "other", FullName = "Other" },
                        new ApplicationUser { Id = "admin", FullName = "Admin" },
                        new ApplicationUser { Id = "maintainer", FullName = "Maintainer" },
                        new ApplicationUser { Id = "author", FullName = "Author" });
                    db.CAT_CourseTypes.Add(new CAT_CourseType { Id = 1, Name = "Online" });
                    db.Courses.AddRange(
                        new Course { Id = 1, Title = "Course One", CreatorId = "author",
                            CourseTypeId = 1, BusinessStatus = BusinessStatus.Published },
                        new Course { Id = 2, Title = "Course Two", CreatorId = "author",
                            CourseTypeId = 1, BusinessStatus = BusinessStatus.Published });
                    db.CourseSections.Add(new CourseSection { Id = 1, CourseId = 1 });
                    db.Lessons.AddRange(new Lesson { Id = 1, SectionId = 1 },
                        new Lesson { Id = 2, SectionId = 1 });
                    db.Exams.AddRange(
                        NewExam(10), NewExam(11, courseId: 1), NewExam(12, lessonId: 1),
                        NewExam(13, courseId: 2, lessonId: 2), NewExam(14));
                    db.Enrollments.AddRange(
                        new Enrollment { UserId = "student", CourseId = 1, Status = GeneralStatus.Active },
                        new Enrollment { UserId = "student", CourseId = 2, Status = GeneralStatus.InActive });
                    db.ExamEnrollments.AddRange(
                        new ExamEnrollment { UserId = "student", ExamId = 10, Status = GeneralStatus.Active },
                        new ExamEnrollment { UserId = "student", ExamId = 14, Status = GeneralStatus.InActive });
                    await db.SaveChangesAsync();
                });
                return fixture;
            }
            catch
            {
                await fixture.DisposeAsync();
                throw;
            }
        }

        private static Exam NewExam(int id, int? courseId = null, int? lessonId = null) => new()
        {
            Id = id, Title = $"Exam {id}", CreatorId = "author", CourseId = courseId,
            LessonId = lessonId, BusinessStatus = BusinessStatus.Published
        };

        public void Authenticate(string userId, string role = "User")
        {
            var token = new JwtSecurityToken("report-tests", "report-tests",
                [new Claim(ClaimTypes.NameIdentifier, userId), new Claim(ClaimTypes.Role, role)],
                expires: DateTime.UtcNow.AddMinutes(5),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer",
                new JwtSecurityTokenHandler().WriteToken(token));
        }

        public async Task<int> CreateCourse()
        {
            using var response = await Client.PostAsJsonAsync(Path, new { courseId = 1, content = "Issue" });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            using var json = await Read(response);
            Assert.True(json.RootElement.GetProperty("success").GetBoolean());
            return json.RootElement.GetProperty("data").GetProperty("id").GetInt32();
        }

        public async Task WithDb(Func<ApplicationDbContext, Task> action)
        {
            using var scope = server.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await action(db);
        }

        public async ValueTask DisposeAsync()
        {
            Client.Dispose();
            server.Dispose();
            await keeper.DisposeAsync();
        }
    }
}
