using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Presentation.Context.ViewModels;
using Presentation.Extensions;
using Presentation.SystemManagement.API.Helpers;
using Xunit;
using Xunit.Abstractions;

namespace Presentation.SystemManagement.API.Tests;

public sealed class CategoryTreePerformanceTests(ITestOutputHelper output)
{
    [Fact]
    [Trait("Category", "Performance")]
    public void MeasureAssemblySeparatelyFromSortingAndSerialization()
    {
        // Diagnostic measurements only: no wall-clock assertions. Both implementations
        // receive scalar VMs; mapping, sorting and JSON are outside assembly timings.
        AssembleBefore(CreateNodes(100, "star"));
        AssembleAfter(CreateNodes(100, "star"));
        output.WriteLine("shape,n,before_ms_median,after_ms_median,json_bytes,json_depth_or_error");
        foreach (var shape in new[] { "star", "chain", "multiple-roots" })
        foreach (var count in new[] { 100, 1000, 5000 })
        {
            var before = Measure(() => CreateNodes(count, shape), AssembleBefore);
            var after = Measure(() => CreateNodes(count, shape), AssembleAfter);
            var nodes = CreateNodes(count, shape);
            AssembleAfter(nodes);
            var json = MeasureJson(nodes);
            output.WriteLine($"{shape},{count},{before:F3},{after:F3},{json}");
        }

        foreach (var count in new[] { 10, 20, 30, 32, 40 })
        {
            var nodes = CreateNodes(count, "chain");
            AssembleAfter(nodes);
            output.WriteLine($"chain-json,{count},{MeasureJson(nodes)}");
        }
    }

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public void LongCycle_IsDetectedIterativelyWithoutLosingNodes(string catalog)
    {
        const int count = 5000;
        var seeds = Enumerable.Range(1, count).Select(id => new CategoryTreeTests.Seed(id, id == count ? 1 : id + 1)).Reverse().ToArray();
        var fixture = new CategoryTreeTests.Fixture(catalog, seeds);
        var nodes = ((System.Collections.IEnumerable)fixture.Active()).Cast<object>().ToArray();
        Assert.Equal(count, nodes.Length);
        Assert.Equal(count, fixture.MappingCount);
        Assert.Single(fixture.Warnings);
        // Traverse the resulting chain iteratively too; no serializer depth override.
        var current = nodes.Single(x => (int)x.GetType().GetProperty("Id")!.GetValue(x)! == 1);
        var visited = new HashSet<int>();
        while (current != null)
        {
            Assert.True(visited.Add((int)current.GetType().GetProperty("Id")!.GetValue(current)!));
            var children = (System.Collections.IEnumerable?)current.GetType().GetProperty("Children")!.GetValue(current);
            current = children?.Cast<object>().SingleOrDefault();
        }
        Assert.Equal(count, visited.Count);
    }

    [Theory]
    [InlineData("province")]
    [InlineData("occupation")]
    public void DeepAcyclicTree_StillHonorsDefaultSerializerDepthLimit(string catalog)
    {
        var fixture = new CategoryTreeTests.Fixture(catalog,
            Enumerable.Range(1, 40).Select(id => new CategoryTreeTests.Seed(id, id == 1 ? null : id - 1)).ToArray());
        var nodes = fixture.Active();
        Assert.Throws<JsonException>(() => JsonSerializer.Serialize(nodes));
        Assert.Throws<JsonException>(() => MiddlewareContext.ModifyContentResult(200, nodes));
    }

    private static List<CatProvinceVM> CreateNodes(int count, string shape) => Enumerable.Range(1, count).Select(id => new CatProvinceVM
    {
        Id = id,
        ParentId = shape switch
        {
            "star" => id == 1 ? null : 1,
            "chain" => id == 1 ? null : id - 1,
            _ => (id - 1) % 10 == 0 ? null : ((id - 1) / 10) * 10 + 1
        },
        Name = $"Node {id}", Code = $"C{id}", Description = "Benchmark category", CreatedBy = "benchmark",
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    }).ToList();

    private static CatProvinceVM Summary(CatProvinceVM node) => new()
    {
        Id = node.Id, ParentId = node.ParentId, Name = node.Name, Code = node.Code,
        Description = node.Description, CreatedAt = node.CreatedAt, CreatedBy = node.CreatedBy, Status = node.Status
    };

    private static void AssembleAfter(List<CatProvinceVM> nodes) => CategoryTreeBuilder.Build(nodes,
        x => x.Id, x => x.ParentId, Summary, (x, parent) => x.Parent = parent,
        (x, children) => x.Children = children, (_, _) => { });

    private static void AssembleBefore(List<CatProvinceVM> nodes)
    {
        var byId = nodes.ToDictionary(x => x.Id);
        foreach (var node in nodes)
        {
            if (node.ParentId is int parentId && byId.TryGetValue(parentId, out var parent)) node.Parent = parent;
            var children = nodes.Where(x => x.ParentId == node.Id).Select(x => byId[x.Id]).ToList();
            node.Children = children.Count == 0 ? null : children;
        }
    }

    private static double Measure(Func<List<CatProvinceVM>> create, Action<List<CatProvinceVM>> assemble)
    {
        var times = new double[5];
        for (var i = 0; i < times.Length; i++)
        {
            var nodes = create();
            var timer = Stopwatch.StartNew();
            assemble(nodes);
            timer.Stop();
            times[i] = timer.Elapsed.TotalMilliseconds;
        }
        Array.Sort(times);
        return times[times.Length / 2];
    }

    private static string MeasureJson(List<CatProvinceVM> nodes)
    {
        try
        {
            var content = ((ContentResult)MiddlewareContext.ModifyContentResult(200, nodes)).Content!;
            using var document = JsonDocument.Parse(content);
            var depth = 0;
            var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(content));
            while (reader.Read()) depth = Math.Max(depth, reader.CurrentDepth);
            return $"{Encoding.UTF8.GetByteCount(content)},{depth}";
        }
        catch (JsonException)
        {
            return "NA,JsonException(default-depth-limit)";
        }
    }
}
