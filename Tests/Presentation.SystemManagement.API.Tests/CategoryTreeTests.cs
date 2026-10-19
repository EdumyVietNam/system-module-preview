using System.Collections;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Presentation.Common.Constants;
using Presentation.Configurations;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Extensions;
using Presentation.Extensions.AutoMapper;
using Presentation.Models;
using Presentation.Services;
using Presentation.Services.interfaces;
using Presentation.SystemManagement.API.Controllers;
using Xunit;

namespace Presentation.SystemManagement.API.Tests;

public sealed class CategoryTreeTests
{
    private static readonly JsonSerializerOptions StrictJson = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public void StrictSerialization_RejectsTheFormerBackReferenceGraph(string catalog)
    {
        object unsafeGraph;
        if (catalog == "province")
        {
            var parent = new CatProvinceVM { Id = 1 };
            var child = new CatProvinceVM { Id = 2, ParentId = 1, Parent = parent };
            parent.Children = new List<CatProvinceVM> { child };
            unsafeGraph = new[] { parent, child };
        }
        else
        {
            var parent = new CatOccupationVM { Id = 1 };
            var child = new CatOccupationVM { Id = 2, ParentId = 1, Parent = parent };
            parent.Children = new List<CatOccupationVM> { child };
            unsafeGraph = new[] { parent, child };
        }
        Assert.Throws<JsonException>(() => JsonSerializer.Serialize(unsafeGraph, StrictJson));
        var response = Assert.IsType<ContentResult>(MiddlewareContext.ModifyContentResult(200, unsafeGraph));
        using var json = JsonDocument.Parse(response.Content!);
        Assert.Equal(JsonValueKind.Null, json.RootElement.GetProperty("data")[0].GetProperty("children")[0].GetProperty("parent").ValueKind);
    }

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public void EmptyAndSingleRoot_PreserveOuterArrayAndLeafNull(string catalog)
    {
        var empty = new Fixture(catalog);
        Assert.Equal(0, empty.ActiveJson().GetArrayLength());
        Assert.Equal(0, empty.MappingCount);

        var single = new Fixture(catalog, new Seed(1));
        var node = Assert.Single(single.ActiveJson().EnumerateArray());
        Assert.Equal(1, Id(node));
        Assert.Equal(JsonValueKind.Null, node.GetProperty("parentId").ValueKind);
        Assert.Equal(JsonValueKind.Null, node.GetProperty("parent").ValueKind);
        Assert.Equal(JsonValueKind.Null, node.GetProperty("children").ValueKind);
        Assert.Equal(1, single.MappingCount);
    }

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public void Active_PreservesEveryScalarOuterOrderAndInputSiblingOrder(string catalog)
    {
        var fixture = new Fixture(catalog,
            new Seed(4, 1, CreatedOrder: 4), new Seed(3, CreatedOrder: 3),
            new Seed(2, 1, CreatedOrder: 2, Status: GeneralStatus.InActive), new Seed(1, CreatedOrder: 1),
            new Seed(5, CreatedOrder: 1), new Seed(6, Status: GeneralStatus.Deleted));
        var data = fixture.Active();
        var json = fixture.SerializeAndVerify(data);
        Assert.Equal(new[] { 1, 5, 3, 2, 4 }, json.EnumerateArray().Select(Id));
        Assert.Equal(new[] { 4, 2 }, Children(Find(json, 1)).Select(Id));
        Assert.Equal(0, Find(json, 2).GetProperty("status").GetInt32());
        Assert.Equal(5, fixture.MappingCount);
        Assert.Equal(5, json.EnumerateArray().Select(Id).Distinct().Count());
        AssertSummariesAreDetachedScalarCopies(data);
        Assert.Empty(fixture.Warnings);
    }

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public void Active_LinksFourLevelsButParentSummaryHasNoNavigation(string catalog)
    {
        var fixture = new Fixture(catalog, new Seed(4, 3), new Seed(2, 1), new Seed(1), new Seed(3, 2));
        var data = fixture.Active();
        var json = fixture.SerializeAndVerify(data);
        var child = Assert.Single(Children(Find(json, 1)));
        Assert.Equal(2, Id(child));
        child = Assert.Single(Children(child));
        Assert.Equal(3, Id(child));
        child = Assert.Single(Children(child));
        Assert.Equal(4, Id(child));
        Assert.Equal(JsonValueKind.Null, child.GetProperty("children").ValueKind);
        Assert.Equal(4, json.GetArrayLength());
        AssertSummariesAreDetachedScalarCopies(data);
    }

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public void OrphanAndDeletedParent_KeepSourceIdAndAreNotPromotedToRoots(string catalog)
    {
        var fixture = new Fixture(catalog, new Seed(1, Status: GeneralStatus.Deleted),
            new Seed(2, 1), new Seed(3, 999), new Seed(4));
        var json = fixture.ActiveJson();
        Assert.Equal(new[] { 4, 2, 3 }, json.EnumerateArray().Select(Id));
        foreach (var id in new[] { 2, 3 })
        {
            var node = Find(json, id);
            Assert.Equal(id == 2 ? 1 : 999, node.GetProperty("parentId").GetInt32());
            Assert.Equal(JsonValueKind.Null, node.GetProperty("parent").ValueKind);
            Assert.Equal(JsonValueKind.Null, node.GetProperty("children").ValueKind);
        }
    }

    public static IEnumerable<object[]> Cycles()
    {
        foreach (var catalog in new[] { "province", "occupation" })
        foreach (var length in new[] { 1, 2, 4 })
        foreach (var reverse in new[] { false, true })
            yield return new object[] { catalog, length, reverse };
    }

    [Theory]
    [MemberData(nameof(Cycles))]
    public void Cycles_CutExactlySmallestIdsParentEdgeAndPreserveSourceScalars(string catalog, int length, bool reverse)
    {
        var seeds = Enumerable.Range(1, length).Select(id => new Seed(id, id == length ? 1 : id + 1)).ToList();
        seeds.Add(new Seed(10, 1)); // A non-cycle descendant must remain linked.
        if (reverse) seeds.Reverse();
        var fixture = new Fixture(catalog, seeds.ToArray());
        var data = fixture.Active();
        var json = fixture.SerializeAndVerify(data);
        Assert.Equal(length + 1, json.GetArrayLength());
        Assert.Equal(length + 1, json.EnumerateArray().Select(Id).Distinct().Count());
        var edges = json.EnumerateArray().SelectMany(parent => Children(parent).Select(child => (Parent: Id(parent), Child: Id(child)))).ToArray();
        Assert.Equal(length, edges.Length);
        Assert.DoesNotContain(edges, edge => edge.Child == 1);
        Assert.Contains((1, 10), edges);
        foreach (var seed in seeds)
        {
            var node = Find(json, seed.Id);
            Assert.Equal(seed.ParentId, node.GetProperty("parentId").GetInt32());
            Assert.Equal(seed.ParentId, Id(node.GetProperty("parent")));
        }
        AssertSummariesAreDetachedScalarCopies(data);
        var warning = Assert.Single(fixture.Warnings);
        Assert.Contains("source ParentId is unchanged", warning);
        Assert.Contains("child 1;", warning);
    }

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public void DisconnectedCycles_EachLoseOneEdgeIncludingWhenTraversalStartsOutsideCycle(string catalog)
    {
        var fixture = new Fixture(catalog, new Seed(99, 3), new Seed(3, 2), new Seed(2, 3),
            new Seed(7, 8), new Seed(8, 7), new Seed(12, 12), new Seed(20));
        var json = fixture.ActiveJson();
        var children = json.EnumerateArray().SelectMany(Children).Select(Id).ToArray();
        Assert.Equal(new[] { 3, 8, 99 }, children.OrderBy(x => x));
        Assert.Equal(3, fixture.Warnings.Count);
        Assert.Equal(7, json.GetArrayLength());
    }

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public void Pagination_PreservesTwoLevelsCountPagesSortAndLeafEmptyArray(string catalog)
    {
        var fixture = new Fixture(catalog, new Seed(1, CreatedOrder: 1), new Seed(2, CreatedOrder: 2),
            new Seed(3, CreatedOrder: 2), new Seed(4, 3), new Seed(5, 4), new Seed(6, 3),
            new Seed(7, 999), new Seed(8, Status: GeneralStatus.Deleted), new Seed(9, 3, Status: GeneralStatus.Deleted));
        var page = fixture.PageJson(new PagingRequest { PageNumber = 1, PageSize = 2, SortBy = "name", IsDescending = false });
        Assert.Equal(3, page.GetProperty("totalRecords").GetInt32());
        Assert.Equal(1, page.GetProperty("pageNumber").GetInt32());
        var records = page.GetProperty("records");
        Assert.Equal(new[] { 3, 2 }, records.EnumerateArray().Select(Id));
        Assert.Equal(new[] { 4, 6 }, Children(records[0]).Select(Id));
        Assert.Empty(Children(records[1]));
        Assert.Equal(JsonValueKind.Array, records[1].GetProperty("children").ValueKind);
        foreach (var child in Children(records[0]))
        {
            Assert.Equal(JsonValueKind.Null, child.GetProperty("parent").ValueKind);
            Assert.Equal(JsonValueKind.Null, child.GetProperty("children").ValueKind);
        }
        var second = fixture.PageJson(new PagingRequest { PageNumber = 2, PageSize = 2 });
        Assert.Equal(1, Id(Assert.Single(second.GetProperty("records").EnumerateArray())));
        Assert.Empty(fixture.PageJson(new PagingRequest { PageNumber = 3, PageSize = 2 }).GetProperty("records").EnumerateArray());
    }

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public void Pagination_KeywordFiltersBeforeGroupingAndDoesNotRetainUnmatchedParents(string catalog)
    {
        var fixture = new Fixture(catalog, new Seed(1, Name: "Đà Nẵng"), new Seed(2, 1, Name: "ĐÀ   NẴNG con"),
            new Seed(3, 1, Name: "Huế"), new Seed(4, Name: "Huế"), new Seed(5, 4, Name: "Đà Nẵng"));
        var page = fixture.PageJson(new PagingRequest { Keyword = " da nang " });
        Assert.Equal(1, page.GetProperty("totalRecords").GetInt32());
        var root = Assert.Single(page.GetProperty("records").EnumerateArray());
        Assert.Equal(1, Id(root));
        Assert.Equal(2, Id(Assert.Single(Children(root))));
        var noMatch = fixture.PageJson(new PagingRequest { Keyword = "missing" });
        Assert.Equal(0, noMatch.GetProperty("totalRecords").GetInt32());
        Assert.Empty(noMatch.GetProperty("records").EnumerateArray());
        Assert.Empty(new Fixture(catalog).PageJson(new PagingRequest()).GetProperty("records").EnumerateArray());
    }

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public async Task Http_RealRoutesFiltersAndWrapperSerializeSafeGraphAndKeepAuthorization(string catalog)
    {
        var fixture = new Fixture(catalog, new Seed(1), new Seed(2, 1), new Seed(3, 4), new Seed(4, 3),
            new Seed(5, 5), new Seed(6, 999), new Seed(7, Status: GeneralStatus.Deleted));
        using var server = fixture.Server();
        using var client = server.CreateClient();
        var response = await client.GetAsync(fixture.Route);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var envelope = document.RootElement;
        Assert.Equal(new[] { "success", "error", "data" }, envelope.EnumerateObject().Select(x => x.Name));
        Assert.True(envelope.GetProperty("success").GetBoolean());
        Assert.Equal("", envelope.GetProperty("error").GetString());
        var data = envelope.GetProperty("data");
        Assert.Equal(6, data.GetArrayLength());
        AssertWireTypes(data);
        Assert.Equal(fixture.ActiveJson().GetRawText(), data.GetRawText());

        var request = new PagingRequest { PageNumber = 1, PageSize = 10 };
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync(fixture.Route + "/Pagination", request)).StatusCode);
        client.DefaultRequestHeaders.Add("X-Test-Role", "Student");
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PostAsJsonAsync(fixture.Route + "/Pagination", request)).StatusCode);
        client.DefaultRequestHeaders.Remove("X-Test-Role");
        client.DefaultRequestHeaders.Add("X-Test-Role", "Admin");
        response = await client.PostAsJsonAsync(fixture.Route + "/Pagination", request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var paged = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(paged.RootElement.GetProperty("success").GetBoolean());
        Assert.Equal(1, paged.RootElement.GetProperty("data").GetProperty("totalRecords").GetInt32());
        Assert.Equal(fixture.PageJson(request).GetRawText(), paged.RootElement.GetProperty("data").GetRawText());
    }

    private static int Id(JsonElement node) => node.GetProperty("id").GetInt32();
    private static JsonElement Find(JsonElement nodes, int id) => nodes.EnumerateArray().Single(x => Id(x) == id);
    private static IEnumerable<JsonElement> Children(JsonElement node) => node.GetProperty("children").ValueKind == JsonValueKind.Null
        ? Enumerable.Empty<JsonElement>() : node.GetProperty("children").EnumerateArray();

    private static void AssertWireTypes(JsonElement data)
    {
        var pending = new Stack<JsonElement>(data.EnumerateArray());
        var fields = new[] { "children", "code", "createdAt", "createdBy", "description", "id", "name", "parent", "parentId", "status" };
        while (pending.TryPop(out var node))
        {
            Assert.Equal(JsonValueKind.Object, node.ValueKind); // No null collection entries from cycle suppression.
            Assert.Equal(fields, node.EnumerateObject().Select(x => x.Name).OrderBy(x => x));
            foreach (var name in new[] { "name", "description", "code", "createdBy" })
                Assert.Equal(JsonValueKind.String, node.GetProperty(name).ValueKind);
            Assert.Equal(JsonValueKind.Number, node.GetProperty("id").ValueKind);
            Assert.Equal(JsonValueKind.Number, node.GetProperty("status").ValueKind);
            Assert.True(node.GetProperty("createdAt").TryGetDateTime(out _));
            Assert.True(node.GetProperty("parentId").ValueKind is JsonValueKind.Null or JsonValueKind.Number);
            if (node.GetProperty("parent").ValueKind != JsonValueKind.Null)
            {
                var parent = node.GetProperty("parent");
                Assert.Equal(JsonValueKind.Null, parent.GetProperty("parent").ValueKind);
                Assert.Equal(JsonValueKind.Null, parent.GetProperty("children").ValueKind);
                pending.Push(parent);
            }
            foreach (var child in Children(node)) pending.Push(child);
        }
    }

    private static void AssertSummariesAreDetachedScalarCopies(object data)
    {
        var nodes = ((IEnumerable)data).Cast<object>().ToDictionary(x => (int)x.GetType().GetProperty("Id")!.GetValue(x)!);
        foreach (var node in nodes.Values)
        {
            var type = node.GetType();
            if (type.GetProperty("Parent")!.GetValue(node) is not object summary) continue;
            var parent = nodes[(int)type.GetProperty("ParentId")!.GetValue(node)!];
            Assert.NotSame(parent, summary);
            Assert.Null(type.GetProperty("Parent")!.GetValue(summary));
            Assert.Null(type.GetProperty("Children")!.GetValue(summary));
            foreach (var property in type.GetProperties().Where(x => x.Name is not ("Parent" or "Children")))
                Assert.Equal(property.GetValue(parent), property.GetValue(summary));
        }
    }

    internal sealed record Seed(int Id, int? ParentId = null, string? Name = null,
        int? CreatedOrder = null, GeneralStatus Status = GeneralStatus.Active);

    internal sealed class Fixture
    {
        private readonly string _catalog;
        private readonly Mock<IProvinceService> _provinces;
        private readonly Mock<ICatOccupationService> _occupations;
        private readonly IMapper _mapper;
        private readonly IStringLocalizerFactory _localizers;
        internal int MappingCount { get; private set; }
        internal List<string> Warnings { get; } = new();
        internal string Route => "/system-module/api/v2/" + (_catalog == "province" ? "CatProvince" : "Occupation");

        internal Fixture(string catalog, params Seed[] seeds)
        {
            _catalog = catalog;
            var epoch = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            _provinces = Read<IProvinceService, CAT_Province>(seeds.Select(x => new CAT_Province
            {
                Id = x.Id, ParentId = x.ParentId, Name = x.Name ?? $"Name {x.Id}", Code = $"C{x.Id}",
                Description = $"Description {x.Id}", CreatedBy = $"creator-{x.Id}",
                CreatedAt = epoch.AddMinutes(x.CreatedOrder ?? x.Id), Status = x.Status
            }).AsQueryable());
            _occupations = Read<ICatOccupationService, CAT_Occupation>(seeds.Select(x => new CAT_Occupation
            {
                Id = x.Id, ParentId = x.ParentId, Name = x.Name ?? $"Name {x.Id}", Code = $"C{x.Id}",
                Description = $"Description {x.Id}", CreatedBy = $"creator-{x.Id}",
                CreatedAt = epoch.AddMinutes(x.CreatedOrder ?? x.Id), Status = x.Status
            }).AsQueryable());
            var realMapper = new MapperConfiguration(cfg => cfg.AddProfile<AutoMapperConfiguration>(), NullLoggerFactory.Instance).CreateMapper();
            var mapper = new Mock<IMapper>(MockBehavior.Strict);
            mapper.Setup(x => x.Map<CatProvinceVM>(It.IsAny<object>())).Returns((object x) => { MappingCount++; return realMapper.Map<CatProvinceVM>(x); });
            mapper.Setup(x => x.Map<CatOccupationVM>(It.IsAny<object>())).Returns((object x) => { MappingCount++; return realMapper.Map<CatOccupationVM>(x); });
            _mapper = mapper.Object;
            var localizer = new Mock<IStringLocalizer>();
            localizer.Setup(x => x[It.IsAny<string>()]).Returns((string key) => new LocalizedString(key, key));
            var factory = new Mock<IStringLocalizerFactory>();
            factory.Setup(x => x.Create(It.IsAny<string>(), It.IsAny<string>())).Returns(localizer.Object);
            _localizers = factory.Object;
        }

        internal object Active() => Assert.IsType<OkObjectResult>(_catalog == "province"
            ? Province().GetActive() : Occupation().GetActive()).Value!;
        internal JsonElement ActiveJson() => SerializeAndVerify(Active());
        internal JsonElement PageJson(PagingRequest request) => SerializeAndVerify(Assert.IsType<OkObjectResult>(
            _catalog == "province" ? Province().Pagination(request) : Occupation().Pagination(request)).Value!);

        internal JsonElement SerializeAndVerify(object data)
        {
            // No reference handler: a cyclic graph must fail here, rather than be hidden by production IgnoreCycles.
            var strict = JsonSerializer.SerializeToElement(data, StrictJson);
            var response = Assert.IsType<ContentResult>(MiddlewareContext.ModifyContentResult(200, data));
            using var production = JsonDocument.Parse(response.Content!);
            Assert.True(production.RootElement.GetProperty("success").GetBoolean());
            Assert.Equal(strict.GetRawText(), production.RootElement.GetProperty("data").GetRawText());
            return strict;
        }

        private CatProvinceController Province() => new(new WarningLogger<CatProvinceController>(Warnings), _mapper,
            _provinces.Object, Mock.Of<IReferenceChecker>(), _localizers, null!, Mock.Of<IWebHostEnvironment>());
        private OccupationController Occupation() => new(new WarningLogger<OccupationController>(Warnings), _mapper,
            _occupations.Object, Mock.Of<IReferenceChecker>(), _localizers, null!, Mock.Of<IWebHostEnvironment>());

        internal TestServer Server() => new(new WebHostBuilder().ConfigureServices(services =>
        {
            services.AddLogging();
            services.AddSingleton(_mapper);
            services.AddSingleton(_provinces.Object);
            services.AddSingleton(_occupations.Object);
            services.AddSingleton(_localizers);
            services.AddSingleton(Mock.Of<IReferenceChecker>());
            services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
            services.AddAuthentication("test").AddScheme<AuthenticationSchemeOptions, RoleAuthentication>("test", _ => { });
            services.AddAuthorization(options => options.AddPolicy(AuthorizePolicies.AdminOrMaintainer,
                policy => policy.RequireRole("Admin", "Maintainer")));
            services.AddControllers(options =>
            {
                options.Filters.Add(typeof(ApiExceptionFilterAttribute));
                options.Filters.Add(typeof(ReturnResponseAttribute));
                options.Filters.Add(new AuthorizeFilter());
                options.Conventions.Insert(0, new RoutingConfiguration(new RouteAttribute("system-module/api/v2")));
            }).AddApplicationPart(typeof(CatProvinceController).Assembly);
        }).Configure(app =>
        {
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseEndpoints(endpoints => endpoints.MapControllers());
        }));

        private static Mock<TService> Read<TService, TEntity>(IQueryable<TEntity> query)
            where TService : class, IEntityServices<TEntity> where TEntity : class
        {
            var mock = new Mock<TService>(MockBehavior.Strict);
            mock.Setup(x => x.GetMany(It.IsAny<Expression<Func<TEntity, bool>>>(),
                    It.IsAny<Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>>()))
                .Returns((Expression<Func<TEntity, bool>> filter, Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? order) =>
                    order == null ? query.Where(filter) : order(query.Where(filter)));
            return mock;
        }
    }

    private sealed class WarningLogger<T>(List<string> warnings) : ILogger<T>
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel level) => true;
        public void Log<TState>(LogLevel level, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (level == LogLevel.Warning) warnings.Add(formatter(state, exception));
        }
    }

    private sealed class RoleAuthentication(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("X-Test-Role", out var role))
                return Task.FromResult(AuthenticateResult.NoResult());
            var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, "test"), new Claim(ClaimTypes.Role, role.ToString()) }, Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name)));
        }
    }
}
