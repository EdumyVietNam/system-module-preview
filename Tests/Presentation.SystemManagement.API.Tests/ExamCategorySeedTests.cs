using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Models;
using Xunit;
using SeedTest = Presentation.SystemManagement.API.Tests.CatalogSeedControllerTests.SeedTest;

namespace Presentation.SystemManagement.API.Tests;

public class ExamCategorySeedTests
{
    [Fact]
    public async Task Seed_CopiesSourceTaxonomyAndCreatesCorrectParentLinks()
    {
        await using var test = await SeedTest.Create();
        Assert.IsType<OkObjectResult>(await test.Seed("exam"));
        var items = await test.Db.CAT_ExamCategories.ToListAsync();
        Assert.Equal(24, items.Count(x => x.ParentId == null));
        Assert.Equal(144, items.Count(x => x.ParentId != null));
        var source = JsonDocument.Parse(await File.ReadAllTextAsync(test.FilePath("subject")));
        using (source)
        {
            foreach (var root in source.RootElement.EnumerateArray())
            {
                var code = root.GetProperty("code").GetString()!.Replace("SC", "EC");
                var savedRoot = Assert.Single(items, x => x.Code == code);
                Assert.Null(savedRoot.ParentId);
                Assert.Equal(root.GetProperty("name").GetString(), savedRoot.Name);
                foreach (var child in root.GetProperty("children").EnumerateArray())
                {
                    var childCode = child.GetProperty("code").GetString()!.Replace("SC", "EC");
                    var savedChild = Assert.Single(items, x => x.Code == childCode);
                    Assert.Equal(savedRoot.Id, savedChild.ParentId);
                    Assert.Equal(child.GetProperty("name").GetString(), savedChild.Name);
                }
            }
        }
        Assert.Equal(0, await test.Db.CAT_SubjectCategories.CountAsync());
    }

    [Theory]
    [InlineData(GeneralStatus.Active, false)]
    [InlineData(GeneralStatus.InActive, false)]
    [InlineData(GeneralStatus.Deleted, true)]
    public async Task Seed_BlocksThirdLevelWithExternalLiveChildren(GeneralStatus status, bool allowed)
    {
        await using var test = await SeedTest.Create();
        var item = new CAT_ExamCategory { Code = "EC01_01", Name = "original" };
        test.Db.Add(item); await test.Db.SaveChangesAsync();
        test.Db.Add(new CAT_ExamCategory { Code = "EXTERNAL", Name = "external", ParentId = item.Id, Status = status });
        await test.Db.SaveChangesAsync();
        var result = await test.Seed("exam");
        if (allowed) Assert.IsType<OkObjectResult>(result);
        else
        {
            Assert.IsType<BadRequestObjectResult>(result);
            test.Db.ChangeTracker.Clear();
            Assert.Equal(2, await test.Count("exam"));
            Assert.Equal("original", (await test.Db.CAT_ExamCategories.FindAsync(item.Id))!.Name);
        }
    }

    [Fact]
    public async Task Seed_RestoresDeletedRecordAndKeepsItsIdentity()
    {
        await using var test = await SeedTest.Create();
        var item = new CAT_ExamCategory { Code = "EC01_01", Name = "old", Status = GeneralStatus.Deleted, CreatedBy = "original" };
        test.Db.Add(item); await test.Db.SaveChangesAsync();
        var id = item.Id; var createdAt = item.CreatedAt;
        Assert.IsType<OkObjectResult>(await test.Seed("exam"));
        test.Db.ChangeTracker.Clear();
        var saved = (await test.Db.CAT_ExamCategories.FindAsync(id))!;
        Assert.Equal(GeneralStatus.Active, saved.Status);
        Assert.Equal("Kỹ thuật phần mềm", saved.Name);
        Assert.Equal("original", saved.CreatedBy);
        Assert.Equal(createdAt, saved.CreatedAt);
        Assert.Equal((await test.Db.CAT_ExamCategories.SingleAsync(x => x.Code == "EC01")).Id, saved.ParentId);
    }

    [Fact]
    public async Task Seed_RollsBackParentInsertsWhenChildSaveFails()
    {
        await using var test = await SeedTest.Create();
        await test.Db.Database.ExecuteSqlRawAsync("""
            CREATE TRIGGER reject_exam_child BEFORE INSERT ON CAT_ExamCategories
            WHEN NEW.ParentId IS NOT NULL BEGIN SELECT RAISE(ABORT, 'simulated failure'); END;
            """);
        Assert.Equal(500, Assert.IsType<ObjectResult>(await test.Seed("exam")).StatusCode);
        test.Db.ChangeTracker.Clear();
        Assert.Equal(0, await test.Count("exam"));
    }

    [Fact]
    public async Task Seed_RejectsThirdLevelInFileBeforeWriting()
    {
        await using var test = await SeedTest.Create();
        await File.WriteAllTextAsync(test.FilePath("exam"), """
            [{"code":"R","name":"Root","status":1,"isDefault":false,"sortOrder":10,
              "children":[{"code":"C","name":"Child","status":1,"isDefault":false,"sortOrder":10,"children":[]}]}]
            """);
        Assert.IsType<BadRequestObjectResult>(await test.Seed("exam"));
        Assert.Equal(0, await test.Count("exam"));
    }
}
