using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.SubjectCategory;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Repository.Repositories;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

public class CatSubjectCategoryServiceTests
{
    private static ApplicationDbContext Context() => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static CAT_SubjectCategory Node(int id, int? parent = null, GeneralStatus status = GeneralStatus.Active) =>
        new() { Id = id, ParentId = parent, Code = $"C{id}", Name = $"Name{id}", Status = status };

    [Fact]
    public void Tree_FiltersStatusAndReturnsRootsWithNonCircularChildren()
    {
        using var db = Context();
        db.AddRange(Node(1), Node(2, 1), Node(3, 1, GeneralStatus.InActive),
            Node(4, null, GeneralStatus.InActive), Node(5, 4), Node(6, 1, GeneralStatus.Deleted),
            Node(7, 2), Node(8, 99));
        db.SaveChanges();
        var service = new CatSubjectCategoryService(new SubjectCategoryRepository(db));
        var publicTree = service.GetTree(true);
        Assert.Equal(1, Assert.Single(publicTree).Id);
        Assert.Equal(2, Assert.Single(publicTree[0].Children!).Id);
        Assert.Null(publicTree[0].Children![0].Parent);
        Assert.Null(publicTree[0].Children![0].Children);
        Assert.Contains("Children", JsonSerializer.Serialize(publicTree));
        Assert.Equal(2, service.GetTree().Count);
        Assert.Equal(2, service.GetDetail(1).Children!.Count);
        Assert.Throws<ArgumentException>(() => service.GetChildren(2));
        Assert.Throws<ArgumentException>(() => service.GetDetail(0));
        Assert.Throws<KeyNotFoundException>(() => service.GetDetail(6));
        Assert.Equal(5, Assert.Single(service.GetChildren(4)).Id);
    }

    [Fact]
    public void Page_MatchesChildAndKeepsSiblings_CountsRoots_NormalizesPage()
    {
        using var db = Context();
        var child = Node(2, 1); child.Name = "Toán học";
        db.AddRange(Node(1), child, Node(3, 1), Node(4)); db.SaveChanges();
        var service = new CatSubjectCategoryService(new SubjectCategoryRepository(db));
        var page = service.GetPage(new PagingRequest { Keyword = "toan", PageNumber = -1, PageSize = 1 });
        Assert.Equal(1, page.PageNumber);
        Assert.Equal(1, page.TotalRecords);
        Assert.Equal(2, Assert.Single(page.Records!).Children!.Count);
        Assert.Equal(2, service.GetPage(new PagingRequest()).TotalRecords);
        Assert.Empty(service.GetPage(new PagingRequest { PageNumber = int.MaxValue }).Records!);
        Assert.Throws<ArgumentException>(() => service.GetPage(new PagingRequest { SortBy = "unknown" }));
        Assert.Equal(1, service.GetPage(new PagingRequest { SortBy = "id" }).Records![0].Id);
        Assert.Equal(4, service.GetPage(new PagingRequest { SortBy = "id", IsDescending = true }).Records![0].Id);
    }

    [Theory]
    [InlineData(0)] [InlineData(-1)] [InlineData(2)] [InlineData(3)] [InlineData(99)]
    public async Task Create_RejectsInvalidParent(int parent)
    {
        using var db = Context();
        db.AddRange(Node(1), Node(2, 1), Node(3, null, GeneralStatus.Deleted)); db.SaveChanges();
        var service = new CatSubjectCategoryService(new SubjectCategoryRepository(db));
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateCategoryAsync(new()
            { Code = "new", Name = "new", Status = GeneralStatus.Active, ParentId = parent }));
        Assert.Equal(3, db.CAT_SubjectCategories.Count());
    }

    [Fact]
    public async Task Writes_ProtectAuditAndRejectDuplicateDeletedCodeAndInvalidMoves()
    {
        using var db = Context();
        var root = Node(1); root.CreatedBy = "original";
        var created = root.CreatedAt;
        db.AddRange(root, Node(2, 1), Node(3), Node(4, null, GeneralStatus.Deleted)); db.SaveChanges();
        var service = new CatSubjectCategoryService(new SubjectCategoryRepository(db));
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateCategoryAsync(new() { Code = "c4", Name = "new", Status = GeneralStatus.Active }));
        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateCategoryAsync(1, new() { Code = "C1", Name = "root", ParentId = 3 }));
        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateCategoryAsync(2, new() { Code = "C2", Name = "child", ParentId = 2 }));
        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateCategoryAsync(2, new() { Code = "C1", Name = "duplicate" }));
        await service.UpdateCategoryAsync(1, new() { Id = 123, Code = "C1", Name = "updated", CreatedBy = "spoof", CreatedAt = DateTime.MinValue });
        Assert.Equal(1, root.Id); Assert.Equal(created, root.CreatedAt); Assert.Equal("original", root.CreatedBy);
        await service.UpdateCategoryAsync(2, new() { Code = "C2", Name = "child", ParentId = 3 });
        Assert.Equal(3, db.CAT_SubjectCategories.Find(2)!.ParentId);
        await service.UpdateCategoryAsync(2, new() { Code = "C2", Name = "promoted" });
        Assert.Null(db.CAT_SubjectCategories.Find(2)!.ParentId);
        var result = await service.CreateCategoryAsync(new() { Id = 999, Code = "new", Name = "new", CreatedAt = DateTime.MinValue, Status = GeneralStatus.Active });
        Assert.NotEqual(999, result.Id); Assert.True(result.CreatedAt > DateTime.UtcNow.AddMinutes(-1));
    }

    [Theory]
    [InlineData(GeneralStatus.Active)] [InlineData(GeneralStatus.InActive)] [InlineData(GeneralStatus.Deleted)]
    public async Task Delete_OnlyBlocksLiveChildAndCourseReferences(GeneralStatus referenceStatus)
    {
        using var db = Context();
        db.AddRange(Node(1), Node(2, 1, referenceStatus), Node(3));
        db.Courses.Add(new Course { Id = 1, Code = "course", Name = "course", SubjectCategoryId = 3, Status = referenceStatus });
        db.SaveChanges();
        var service = new CatSubjectCategoryService(new SubjectCategoryRepository(db));
        foreach (var id in new[] { 1, 3 })
        {
            if (referenceStatus == GeneralStatus.Deleted)
            {
                await service.DeleteCategoryAsync(id);
                Assert.Equal(GeneralStatus.Deleted, db.CAT_SubjectCategories.Find(id)!.Status);
            }
            else
            {
                await Assert.ThrowsAsync<ArgumentException>(() => service.DeleteCategoryAsync(id));
                Assert.Equal(GeneralStatus.Active, db.CAT_SubjectCategories.Find(id)!.Status);
            }
        }
        Assert.Equal(3, db.CAT_SubjectCategories.Count());
    }


    [Fact]
    public void EmptyCollectionsAndLookups_HaveConsistentResults()
    {
        using var db = Context();
        var service = new CatSubjectCategoryService(new SubjectCategoryRepository(db));
        Assert.Empty(service.GetTree());
        Assert.Empty(service.GetParents());
        Assert.Empty(service.GetPage(new PagingRequest()).Records!);
        Assert.Throws<KeyNotFoundException>(() => service.GetChildren(99));
        Assert.Throws<ArgumentNullException>(() => service.GetPage(null!));
        db.Add(Node(1)); db.SaveChanges();
        Assert.Empty(service.GetChildren(1));
        Assert.Empty(service.GetDetail(1).Children!);
    }

    [Fact]
    public async Task MovingRootWithOnlyDeletedChildren_IsAllowed()
    {
        using var db = Context();
        db.AddRange(Node(1), Node(2, 1, GeneralStatus.Deleted), Node(3)); db.SaveChanges();
        var service = new CatSubjectCategoryService(new SubjectCategoryRepository(db));
        await service.UpdateCategoryAsync(1, new() { Code = "C1", Name = "moved", ParentId = 3 });
        Assert.Equal(3, service.GetDetail(1).ParentId);
        Assert.Equal(1, Assert.Single(service.GetTree()).Children![0].Id);
    }

    [Fact]
    public void ParentsAndChildren_RespectDisplayOrderAndKeywordOnParent()
    {
        using var db = Context();
        var root = Node(1); root.SortOrder = 2; root.Name = "Vật lý";
        var otherRoot = Node(2); otherRoot.SortOrder = 1;
        var child = Node(3, 1); child.SortOrder = 2;
        var otherChild = Node(4, 1); otherChild.SortOrder = 1;
        db.AddRange(root, otherRoot, child, otherChild); db.SaveChanges();
        var service = new CatSubjectCategoryService(new SubjectCategoryRepository(db));
        Assert.Equal(new[] { 2, 1 }, service.GetParents().Select(x => x.Id));
        Assert.Equal(new[] { 4, 3 }, service.GetChildren(1).Select(x => x.Id));
        var result = service.GetPage(new PagingRequest { Keyword = "vat ly" });
        Assert.Equal(1, result.TotalRecords);
        Assert.Equal(new[] { 4, 3 }, Assert.Single(result.Records!).Children!.Select(x => x.Id));
    }

    [Theory]
    [InlineData("", "name", GeneralStatus.Active)]
    [InlineData("code", " ", GeneralStatus.Active)]
    [InlineData("code", "name", GeneralStatus.Deleted)]
    [InlineData("code", "name", (GeneralStatus)9)]
    public async Task Create_RejectsInvalidFields(string code, string name, GeneralStatus status)
    {
        using var db = Context();
        var service = new CatSubjectCategoryService(new SubjectCategoryRepository(db));
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateCategoryAsync(new() { Code = code, Name = name, Status = status }));
        Assert.Empty(db.CAT_SubjectCategories);
    }
}
