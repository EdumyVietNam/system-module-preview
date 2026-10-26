using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Presentation.Context.DTOs.AI;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;
using Presentation.SystemManagement.API.Controllers;
using Xunit;

namespace Presentation.SystemManagement.API.Tests;

public sealed class AiAssistantControllerTests
{
    [Fact]
    public async Task Readiness_ReturnsServiceResponse()
    {
        var assistant = new Mock<IAiAssistantService>();
        assistant.Setup(x => x.GetReadinessAsync("user-1", 7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AiAssistantReadinessResponse
            {
                CourseId = 7,
                CanChat = true,
                Status = "ready"
            });

        var controller = CreateController(assistant.Object, Mock.Of<IAiReindexBackfillService>());
        controller.ControllerContext.HttpContext.User = new System.Security.Claims.ClaimsPrincipal(
            new System.Security.Claims.ClaimsIdentity(
                new[] { new System.Security.Claims.Claim(System.Security.Claims.ClaimTypes.NameIdentifier, "user-1") },
                "test"));

        var result = await controller.Readiness(7, CancellationToken.None);

        var response = Assert.IsType<OkObjectResult>(result);
        var readiness = Assert.IsType<AiAssistantReadinessResponse>(response.Value);
        Assert.True(readiness.CanChat);
        assistant.Verify(x => x.GetReadinessAsync("user-1", 7, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReindexCourses_ReturnsAcceptedResponseFromBackfillService()
    {
        var assistant = new Mock<IAiAssistantService>();
        var backfill = new Mock<IAiReindexBackfillService>();
        var expected = new AiReindexBackfillResponse
        {
            RequestId = "trace-1",
            TotalEligible = 3,
            Queued = 2,
            SkippedReady = 1
        };
        backfill.Setup(x => x.EnqueueAsync(
                It.IsAny<AiReindexBackfillRequest>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);

        var controller = CreateController(assistant.Object, backfill.Object);
        var result = await controller.ReindexCourses(null, CancellationToken.None);

        var accepted = Assert.IsType<AcceptedResult>(result);
        Assert.Same(expected, accepted.Value);
        backfill.Verify(x => x.EnqueueAsync(
            It.Is<AiReindexBackfillRequest>(request => request.CourseIds == null && !request.Force),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReindexCourses_MapsValidationExceptionToItsStatusCode()
    {
        var backfill = new Mock<IAiReindexBackfillService>();
        backfill.Setup(x => x.EnqueueAsync(
                It.IsAny<AiReindexBackfillRequest>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new AiReindexBackfillException("AI_INVALID_REQUEST", 400, "invalid course ids"));

        var controller = CreateController(Mock.Of<IAiAssistantService>(), backfill.Object);
        var result = await controller.ReindexCourses(new AiReindexBackfillRequest(), CancellationToken.None);

        var error = Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, error.StatusCode);
        Assert.Contains("AI_INVALID_REQUEST", error.Value!.ToString());
    }

    private static AiAssistantController CreateController(
        IAiAssistantService assistant,
        IAiReindexBackfillService backfill)
    {
        return new AiAssistantController(assistant, backfill, NullLogger<AiAssistantController>.Instance)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { TraceIdentifier = "trace-1" }
            }
        };
    }
}
