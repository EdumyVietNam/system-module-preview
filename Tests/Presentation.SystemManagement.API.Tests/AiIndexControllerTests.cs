using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Presentation.Context.DTOs.AI;
using Presentation.Context.DTOs.Pagination;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;
using Presentation.SystemManagement.API.Controllers;
using Xunit;

namespace Presentation.SystemManagement.API.Tests;

public sealed class AiIndexControllerTests
{
    [Fact]
    public async Task Summary_ReturnsCurrentCounters()
    {
        var service = new Mock<IAiIndexStatusService>();
        var expected = new AiIndexStatusSummaryResponse { Scope = "active-published", TotalCourses = 4, Ready = 2, Processing = 1, NeverIndexed = 1 };
        service.Setup(x => x.GetSummaryAsync("active-published", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var controller = new AiIndexController(service.Object, NullLogger<AiIndexController>.Instance);
        var result = await controller.GetSummary("active-published", CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(expected, ok.Value);
    }

    [Fact]
    public async Task CourseDetail_ReturnsNotFoundWhenCourseDoesNotExist()
    {
        var service = new Mock<IAiIndexStatusService>();
        service.Setup(x => x.GetCourseAsync(404, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AiIndexCourseStatusItem?)null);

        var controller = new AiIndexController(service.Object, NullLogger<AiIndexController>.Instance);
        var result = await controller.GetCourse(404, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task List_MapsInvalidFilterToBadRequest()
    {
        var service = new Mock<IAiIndexStatusService>();
        service.Setup(x => x.GetPageAsync(It.IsAny<AiIndexStatusQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new AiIndexStatusException("AI_INVALID_REQUEST", 400, "Unsupported AI index status."));

        var controller = new AiIndexController(service.Object, NullLogger<AiIndexController>.Instance);
        var result = await controller.GetPage(new AiIndexStatusQuery(), CancellationToken.None);

        var error = Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, error.StatusCode);
    }
}
