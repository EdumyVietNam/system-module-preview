using System.Text.Json;
using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Services.interfaces;
using Presentation.Services.Interfaces;
using Presentation.SystemManagement.API.Controllers;
using Xunit;

namespace Presentation.SystemManagement.API.Tests;

public sealed class CatalogSeedControllerTests
{
    [Theory]
    [InlineData("level", 7)]
    [InlineData("occupation", 1157)]
    [InlineData("subject", 168)]
    [InlineData("exam", 168)]
    public async Task Seed_ImportsRealFilesAndSecondRunIsUnchanged(string catalog, int expected)
    {
        await using var test = await SeedTest.Create();
        var first = Assert.IsType<OkObjectResult>(await test.Seed(catalog));
        Assert.Equal(expected, Counts(first).Sum(x => x.Inserted));
        Assert.Equal(expected, await test.Count(catalog));
        var before = catalog switch
        {
            "level" => await test.Db.CAT_Levels.Select(x => x.UpdatedAt).ToListAsync(),
            "occupation" => await test.Db.CAT_Occupations.Select(x => x.UpdatedAt).ToListAsync(),
            "exam" => await test.Db.CAT_ExamCategories.Select(x => x.UpdatedAt).ToListAsync(),
            _ => await test.Db.CAT_SubjectCategories.Select(x => x.UpdatedAt).ToListAsync()
        };
        test.Db.ChangeTracker.Clear();
        var second = Assert.IsType<OkObjectResult>(await test.Seed(catalog));
        Assert.Equal(expected, Counts(second).Sum(x => x.Unchanged));
        Assert.All(Counts(second), x => { Assert.Equal(0, x.Inserted); Assert.Equal(0, x.Updated); });
        var after = catalog switch
        {
            "level" => await test.Db.CAT_Levels.Select(x => x.UpdatedAt).ToListAsync(),
            "occupation" => await test.Db.CAT_Occupations.Select(x => x.UpdatedAt).ToListAsync(),
            "exam" => await test.Db.CAT_ExamCategories.Select(x => x.UpdatedAt).ToListAsync(),
            _ => await test.Db.CAT_SubjectCategories.Select(x => x.UpdatedAt).ToListAsync()
        };
        Assert.Equal(before, after);
        if (catalog == "subject")
        {
            var roots = await test.Db.CAT_SubjectCategories.Where(x => x.ParentId == null).ToListAsync();
            Assert.Equal(24, roots.Count);
            var children = await test.Db.CAT_SubjectCategories.Where(x => x.ParentId != null).ToListAsync();
            Assert.Equal(144, children.Count);
            Assert.All(children, x => Assert.Contains(roots, p => p.Id == x.ParentId));
            Assert.All(roots, x => Assert.Equal(6, children.Count(c => c.ParentId == x.Id)));
        }
        if (catalog == "occupation")
        {
            Assert.All(await test.Db.CAT_Occupations.ToListAsync(), x => Assert.Null(x.ParentId));
            Assert.Equal("Kế toán", (await test.Db.CAT_Occupations.SingleAsync(x => x.Code == "Accountant")).Name);
        }
    }

    [Fact]
    public async Task Level_UpdatesDeletedExactMatch_PreservesAuditDescriptionAndUnrelatedRows()
    {
        await using var test = await SeedTest.Create();
        var entity = new CAT_Level { Code = "MASTER", Name = "old", Status = GeneralStatus.Deleted,
            CreatedBy = "original", Description = "custom", IsDefault = true, SortOrder = 999 };
        var unrelated = new CAT_Level { Code = "CUSTOM", Name = "untouched", Status = GeneralStatus.InActive };
        test.Db.AddRange(entity, unrelated); await test.Db.SaveChangesAsync();
        var id = entity.Id; var createdAt = entity.CreatedAt;
        var result = Assert.IsType<OkObjectResult>(await test.Seed("level"));
        var counts = Assert.Single(Counts(result));
        Assert.Equal(6, counts.Inserted); Assert.Equal(1, counts.Updated);
        test.Db.ChangeTracker.Clear();
        var saved = await test.Db.CAT_Levels.SingleAsync(x => x.Id == id);
        Assert.Equal("MASTER", saved.Code); Assert.Equal("Thạc sĩ", saved.Name);
        Assert.Equal(GeneralStatus.Active, saved.Status); Assert.False(saved.IsDefault);
        Assert.Equal(40, saved.SortOrder); Assert.Equal("custom", saved.Description);
        Assert.Equal(createdAt, saved.CreatedAt); Assert.Equal("original", saved.CreatedBy);
        Assert.Equal(GeneralStatus.InActive, (await test.Db.CAT_Levels.SingleAsync(x => x.Code == "CUSTOM")).Status);
    }

    [Fact]
    public async Task Occupation_ResetsSeededParentAndRestoresDeletedItem()
    {
        await using var test = await SeedTest.Create();
        var parent = new CAT_Occupation { Code = "CUSTOM", Name = "custom" };
        test.Db.Add(parent); await test.Db.SaveChangesAsync();
        var entity = new CAT_Occupation { Code = "Accountant", Name = "old", ParentId = parent.Id, Status = GeneralStatus.Deleted };
        test.Db.Add(entity); await test.Db.SaveChangesAsync();
        Assert.IsType<OkObjectResult>(await test.Seed("occupation"));
        test.Db.ChangeTracker.Clear();
        var saved = await test.Db.CAT_Occupations.SingleAsync(x => x.Id == entity.Id);
        Assert.Null(saved.ParentId); Assert.Equal(GeneralStatus.Active, saved.Status);
        Assert.Equal("Kế toán", saved.Name); Assert.Equal(1158, await test.Count("occupation"));
    }

    [Fact]
    public async Task Subject_RepairsSeededRelationshipsButKeepsUnrelatedRows()
    {
        await using var test = await SeedTest.Create();
        var root = new CAT_SubjectCategory { Code = "SC02", Name = "old" };
        test.Db.Add(root); await test.Db.SaveChangesAsync();
        var child = new CAT_SubjectCategory { Code = "SC01_01", Name = "old", ParentId = root.Id, Status = GeneralStatus.Deleted };
        var movedRoot = new CAT_SubjectCategory { Code = "SC01", Name = "old", ParentId = root.Id };
        var unrelated = new CAT_SubjectCategory { Code = "CUSTOM", Name = "custom", ParentId = root.Id };
        test.Db.AddRange(child, movedRoot, unrelated); await test.Db.SaveChangesAsync();
        var result = Assert.IsType<OkObjectResult>(await test.Seed("subject"));
        Assert.Equal(3, Counts(result).Sum(x => x.Updated));
        test.Db.ChangeTracker.Clear();
        var savedRoot = await test.Db.CAT_SubjectCategories.SingleAsync(x => x.Code == "SC01");
        Assert.Null(savedRoot.ParentId); Assert.Equal(movedRoot.Id, savedRoot.Id);
        var savedChild = await test.Db.CAT_SubjectCategories.SingleAsync(x => x.Code == "SC01_01");
        Assert.Equal(savedRoot.Id, savedChild.ParentId); Assert.Equal(child.Id, savedChild.Id);
        Assert.Equal(GeneralStatus.Active, savedChild.Status);
        Assert.Equal(root.Id, (await test.Db.CAT_SubjectCategories.SingleAsync(x => x.Code == "CUSTOM")).ParentId);
    }

    [Theory]
    [InlineData(GeneralStatus.Active, false)]
    [InlineData(GeneralStatus.InActive, false)]
    [InlineData(GeneralStatus.Deleted, true)]
    public async Task Subject_RejectsThirdLevelWithLiveExternalChild(GeneralStatus status, bool succeeds)
    {
        await using var test = await SeedTest.Create();
        var seededChild = new CAT_SubjectCategory { Code = "SC01_01", Name = "original" };
        test.Db.Add(seededChild); await test.Db.SaveChangesAsync();
        test.Db.Add(new CAT_SubjectCategory { Code = "EXTERNAL", Name = "external", ParentId = seededChild.Id, Status = status });
        await test.Db.SaveChangesAsync();
        var result = await test.Seed("subject");
        if (succeeds) Assert.IsType<OkObjectResult>(result);
        else
        {
            Assert.IsType<BadRequestObjectResult>(result);
            test.Db.ChangeTracker.Clear();
            Assert.Equal(2, await test.Count("subject"));
            Assert.Equal("original", (await test.Db.CAT_SubjectCategories.SingleAsync(x => x.Id == seededChild.Id)).Name);
        }
    }

    [Fact]
    public async Task Subject_CanMoveSeededDescendantAwayFromFutureChild()
    {
        await using var test = await SeedTest.Create();
        var parent = new CAT_SubjectCategory { Code = "SC01_01", Name = "old" };
        test.Db.Add(parent); await test.Db.SaveChangesAsync();
        test.Db.Add(new CAT_SubjectCategory { Code = "SC01_02", Name = "old", ParentId = parent.Id });
        await test.Db.SaveChangesAsync();
        Assert.IsType<OkObjectResult>(await test.Seed("subject"));
        test.Db.ChangeTracker.Clear();
        var seededRoot = await test.Db.CAT_SubjectCategories.SingleAsync(x => x.Code == "SC01");
        Assert.All(await test.Db.CAT_SubjectCategories.Where(x => x.Code == "SC01_01" || x.Code == "SC01_02").ToListAsync(),
            x => Assert.Equal(seededRoot.Id, x.ParentId));
    }

    [Fact]
    public async Task Subject_DatabaseFailureAfterParentSaveRollsBackEverything()
    {
        await using var test = await SeedTest.Create();
        await test.Db.Database.ExecuteSqlRawAsync("""
            CREATE TRIGGER reject_seed_child BEFORE INSERT ON CAT_SubjectCategories
            WHEN NEW.ParentId IS NOT NULL BEGIN SELECT RAISE(ABORT, 'simulated failure'); END;
            """);
        var result = Assert.IsType<ObjectResult>(await test.Seed("subject"));
        Assert.Equal(500, result.StatusCode);
        test.Db.ChangeTracker.Clear();
        Assert.Equal(0, await test.Count("subject"));
    }

    [Fact]
    public async Task Subject_CancellationAfterParentSaveRollsBackEverything()
    {
        using var cancellation = new CancellationTokenSource();
        await using var test = await SeedTest.Create(new CancelSecondSave(cancellation));
        Assert.Equal(500, Assert.IsType<ObjectResult>(await test.Seed("subject", cancellation.Token)).StatusCode);
        test.Db.ChangeTracker.Clear();
        Assert.Equal(0, await test.Count("subject"));
    }

    [Theory]
    [InlineData("level")] [InlineData("occupation")] [InlineData("subject")] [InlineData("exam")]
    public async Task MissingFile_Returns500AndDoesNotWrite(string catalog)
    {
        await using var test = await SeedTest.Create();
        File.Delete(test.FilePath(catalog));
        Assert.Equal(500, Assert.IsType<ObjectResult>(await test.Seed(catalog)).StatusCode);
        Assert.Equal(0, await test.Count(catalog));
    }

    [Theory]
    [InlineData("level", "[")]
    [InlineData("level", "[]")]
    [InlineData("level", "[null]")]
    [InlineData("level", "[{\"code\":\"X\",\"name\":\"X\"}]")]
    [InlineData("level", "[{\"code\":\"X\",\"name\":\"X\",\"status\":-1,\"isDefault\":false,\"sortOrder\":10}]")]
    [InlineData("occupation", "{\"A\":\"Name\",\"A\":\"Other\"}")]
    [InlineData("occupation", "{\"A\":null}")]
    [InlineData("subject", "[{\"code\":\"R\",\"name\":\"Root\",\"status\":1,\"isDefault\":false,\"sortOrder\":10,\"children\":[{\"code\":\"C\",\"name\":\"Child\",\"status\":1,\"isDefault\":false,\"sortOrder\":10,\"children\":[]}]}]")]
    public async Task InvalidSeed_Returns400BeforeWriting(string catalog, string json)
    {
        await using var test = await SeedTest.Create();
        await File.WriteAllTextAsync(test.FilePath(catalog), json);
        Assert.IsType<BadRequestObjectResult>(await test.Seed(catalog));
        Assert.Equal(0, await test.Count(catalog));
    }

    [Fact]
    public async Task DistinctDatabaseCodes_AreMatchedByOrdinalWithoutNormalization()
    {
        await using var test = await SeedTest.Create();
        test.Db.AddRange(new CAT_Level { Code = "MASTER", Name = "first" }, new CAT_Level { Code = " master ", Name = "second" });
        await test.Db.SaveChangesAsync();
        var result = Assert.IsType<OkObjectResult>(await test.Seed("level"));
        Assert.Equal(6, Assert.Single(Counts(result)).Inserted);
        Assert.Equal(1, Assert.Single(Counts(result)).Updated);
        Assert.Equal(8, await test.Count("level"));
        test.Db.ChangeTracker.Clear();
        Assert.Equal("Thạc sĩ", (await test.Db.CAT_Levels.SingleAsync(x => x.Code == "MASTER")).Name);
        Assert.Equal("second", (await test.Db.CAT_Levels.SingleAsync(x => x.Code == " master ")).Name);
    }

    [Theory]
    [InlineData("level")] [InlineData("occupation")] [InlineData("subject")] [InlineData("exam")]
    public async Task Cancellation_Returns500WithoutWritingLikeProvince(string catalog)
    {
        await using var test = await SeedTest.Create();
        using var cancellation = new CancellationTokenSource(); cancellation.Cancel();
        Assert.Equal(500, Assert.IsType<ObjectResult>(await test.Seed(catalog, cancellation.Token)).StatusCode);
        Assert.Equal(0, await test.Count(catalog));
    }

    [Theory]
    [InlineData(typeof(CatLevelController))]
    [InlineData(typeof(OccupationController))]
    [InlineData(typeof(SubjectCategoryController))]
    [InlineData(typeof(CatExamCategoryController))]
    public void Seed_IsPostAndInheritsAdminOrMaintainerAuthorization(Type type)
    {
        Assert.Contains(type.GetCustomAttributes(typeof(AuthorizeAttribute), true).Cast<AuthorizeAttribute>(),
            x => x.Policy == AuthorizePolicies.AdminOrMaintainer);
        var action = type.GetMethod("Seed")!;
        Assert.Empty(action.GetCustomAttributes(typeof(AllowAnonymousAttribute), true));
        Assert.Equal(AuthorizePolicies.AdminOrMaintainer,
            Assert.Single(action.GetCustomAttributes(typeof(AuthorizeAttribute), true).Cast<AuthorizeAttribute>()).Policy);
        Assert.Equal("[action]", Assert.Single(action.GetCustomAttributes(typeof(HttpPostAttribute), true).Cast<HttpPostAttribute>()).Template);
    }


    [Fact]
    public async Task Level_RejectsExactDuplicateCodesBeforeWriting()
    {
        await using var test = await SeedTest.Create();
        var item = new { code = "DUPLICATE", name = "Name", status = 1, isDefault = false, sortOrder = 10 };
        await File.WriteAllTextAsync(test.FilePath("level"), JsonSerializer.Serialize(new[] { item, item }));
        Assert.IsType<BadRequestObjectResult>(await test.Seed("level"));
        Assert.Equal(0, await test.Count("level"));
    }

    [Fact]
    public async Task Occupation_KeepsCaseAndWhitespaceDistinctAndNamesUntrimmed()
    {
        await using var test = await SeedTest.Create();
        await File.WriteAllTextAsync(test.FilePath("occupation"),
            JsonSerializer.Serialize(new Dictionary<string, string> { ["A"] = " Name ", [" a "] = "Other", ["a"] = "Third" }));
        Assert.IsType<OkObjectResult>(await test.Seed("occupation"));
        Assert.Equal(3, await test.Count("occupation"));
        Assert.Equal(" Name ", (await test.Db.CAT_Occupations.SingleAsync(x => x.Code == "A")).Name);
        Assert.Equal("Other", (await test.Db.CAT_Occupations.SingleAsync(x => x.Code == " a ")).Name);
    }

    private sealed class SeedCounts
    {
        public int Inserted { get; set; }
        public int Updated { get; set; }
        public int Unchanged { get; set; }
        public int Total { get; set; }
    }

    private static SeedCounts[] Counts(OkObjectResult result)
    {
        var json = JsonSerializer.SerializeToElement(result.Value);
        if (!json.TryGetProperty("Parents", out var parents)) return new[] { json.Deserialize<SeedCounts>()! };
        return new[] { parents.Deserialize<SeedCounts>()!, json.GetProperty("Children").Deserialize<SeedCounts>()! };
    }

    private sealed class CancelSecondSave(CancellationTokenSource cancellation) : SaveChangesInterceptor
    {
        private int _saveCount;
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
            InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (++_saveCount == 2) cancellation.Cancel();
            cancellationToken.ThrowIfCancellationRequested();
            return ValueTask.FromResult(result);
        }
    }

    internal sealed class SeedTest : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly string _root;
        public ApplicationDbContext Db { get; }
        private SeedTest(SqliteConnection connection, ApplicationDbContext db, string root)
        { _connection = connection; Db = db; _root = root; }

        public static async Task<SeedTest> Create(IInterceptor? interceptor = null)
        {
            var root = Path.Combine(Path.GetTempPath(), "edumy-seed-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(root, "Data", "Seeds"));
            foreach (var name in new[] { "cat_level.json", "occupation.json", "subjectCategory.json", "examCategory.json" })
                File.Copy(Path.Combine(AppContext.BaseDirectory, "Data", "Seeds", name), Path.Combine(root, "Data", "Seeds", name));
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection);
            if (interceptor != null) options.AddInterceptors(interceptor);
            var db = new ApplicationDbContext(options.Options);
            // Only create the production catalog tables required by these endpoints.
            foreach (var table in new[] { "CAT_Levels", "CAT_Occupations", "CAT_SubjectCategories", "CAT_ExamCategories" })
            {
                var relation = table == "CAT_Levels" ? "" : $", ParentId INTEGER NULL REFERENCES {table}(Id)";
                // Identifiers come exclusively from the fixed table list above.
                var createTableSql = $"""
                    CREATE TABLE {table} (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT, Code TEXT UNIQUE, Name TEXT,
                        Description TEXT, IsDefault INTEGER, SortOrder INTEGER, CreatedAt TEXT NOT NULL,
                        CreatedBy TEXT, UpdatedAt TEXT, Status INTEGER NOT NULL {relation}
                    )
                    """;
                await db.Database.ExecuteSqlRawAsync(createTableSql);
            }
            return new SeedTest(connection, db, root);
        }

        public string FilePath(string catalog) => Path.Combine(_root, "Data", "Seeds", catalog switch
        { "level" => "cat_level.json", "occupation" => "occupation.json", "exam" => "examCategory.json", _ => "subjectCategory.json" });

        public async Task<int> Count(string catalog) => catalog switch
        {
            "level" => await Db.CAT_Levels.CountAsync(),
            "occupation" => await Db.CAT_Occupations.CountAsync(),
            "exam" => await Db.CAT_ExamCategories.CountAsync(),
            _ => await Db.CAT_SubjectCategories.CountAsync()
        };

        public Task<IActionResult> Seed(string catalog, CancellationToken cancellationToken = default)
        {
            var environment = new Mock<IWebHostEnvironment>(); environment.SetupGet(x => x.ContentRootPath).Returns(_root);
            var localizer = new Mock<IStringLocalizer>();
            localizer.Setup(x => x[It.IsAny<string>()]).Returns((string key) => new LocalizedString(key, key));
            var factory = new Mock<IStringLocalizerFactory>();
            factory.Setup(x => x.Create(It.IsAny<string>(), It.IsAny<string>())).Returns(localizer.Object);
            return catalog switch
            {
                "level" => new CatLevelController(NullLogger<CatLevelController>.Instance, Mock.Of<IMapper>(),
                    Mock.Of<ICatLevelService>(), Mock.Of<IReferenceChecker>(), factory.Object, Db, environment.Object).Seed(cancellationToken),
                "occupation" => new OccupationController(NullLogger<OccupationController>.Instance, Mock.Of<IMapper>(),
                    Mock.Of<ICatOccupationService>(), Mock.Of<IReferenceChecker>(), factory.Object, Db, environment.Object).Seed(cancellationToken),
                "exam" => new CatExamCategoryController(NullLogger<CatExamCategoryController>.Instance,
                    Mock.Of<ICatExamCategoryService>(), factory.Object, Db, environment.Object).Seed(cancellationToken),
                _ => new SubjectCategoryController(NullLogger<SubjectCategoryController>.Instance,
                    Mock.Of<ICatSubjectCategoryService>(), factory.Object, Db, environment.Object).Seed(cancellationToken)
            };
        }

        public async ValueTask DisposeAsync()
        {
            await Db.DisposeAsync(); await _connection.DisposeAsync(); Directory.Delete(_root, true);
        }
    }
}
