using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Presentation.SystemManagement.API.Controllers;
using Xunit;

namespace Presentation.SystemManagement.API.Tests;

public class EssayUploadSwaggerTests
{
    [Fact]
    public async Task SwaggerGeneratesMultipartFileSchemaForEssayUpload()
    {
        using var server = new TestServer(new WebHostBuilder()
            .ConfigureServices(services =>
            {
                services.AddControllers().AddApplicationPart(typeof(CourseEssayAssignmentController).Assembly);
                services.AddSwaggerGen(options => options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Upload regression test", Version = "v1"
                }));
            })
            .Configure(app => app.UseSwagger()));
        using var client = server.CreateClient();
        using var response = await client.GetAsync("/swagger/v1/swagger.json");
        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var schema = document.RootElement.GetProperty("paths")
            .GetProperty("/CourseEssayAssignment/{id}/upload").GetProperty("post")
            .GetProperty("requestBody").GetProperty("content")
            .GetProperty("multipart/form-data").GetProperty("schema");
        var file = schema.GetProperty("properties").GetProperty("file");
        Assert.Equal("string", file.GetProperty("type").GetString());
        Assert.Equal("binary", file.GetProperty("format").GetString());
    }
}
