using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Presentation.Models.Configurations;
using Presentation.Services.Clients;
using Xunit;

namespace Presentation.Services.Tests;

public sealed class AiModuleClientTests
{
    [Fact]
    public async Task CheckReadinessAsync_ReturnsTrueAndSendsServiceHeadersWhenHealthIsReady()
    {
        HttpRequestMessage? request = null;
        using var handler = new RecordingHandler(_ =>
        {
            return new HttpResponseMessage(HttpStatusCode.OK);
        }, captured => request = captured);
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient);

        var result = await client.CheckReadinessAsync();

        Assert.True(result);
        Assert.NotNull(request);
        Assert.Equal(HttpMethod.Get, request!.Method);
        Assert.Equal("http://ai.test/health/ready", request.RequestUri!.ToString());
        Assert.Equal("service-key", request.Headers.GetValues("X-Edumy-Service-Key").Single());
        Assert.Equal("access-id", request.Headers.GetValues("CF-Access-Client-Id").Single());
        Assert.Equal("access-secret", request.Headers.GetValues("CF-Access-Client-Secret").Single());
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task CheckReadinessAsync_ReturnsFalseWhenHealthIsNotReady(HttpStatusCode statusCode)
    {
        using var handler = new RecordingHandler(_ => new HttpResponseMessage(statusCode));
        using var httpClient = new HttpClient(handler);
        var client = CreateClient(httpClient);

        var result = await client.CheckReadinessAsync();

        Assert.False(result);
    }

    [Fact]
    public async Task CheckReadinessAsync_ReturnsFalseWhenClientIsNotConfigured()
    {
        using var httpClient = new HttpClient(new RecordingHandler(_ =>
            throw new InvalidOperationException("request should not be sent")));
        var client = new AiModuleClient(
            httpClient,
            Options.Create(new AiModuleConfiguration()),
            NullLogger<AiModuleClient>.Instance);

        var result = await client.CheckReadinessAsync();

        Assert.False(result);
    }

    private static AiModuleClient CreateClient(HttpClient httpClient)
    {
        httpClient.BaseAddress = new Uri("http://ai.test/");
        return new AiModuleClient(
            httpClient,
            Options.Create(new AiModuleConfiguration
            {
                BaseUrl = "http://ai.test/",
                ServiceKey = "service-key",
                AccessClientId = "access-id",
                AccessClientSecret = "access-secret"
            }),
            NullLogger<AiModuleClient>.Instance);
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;
        private readonly Action<HttpRequestMessage>? _capture;

        public RecordingHandler(
            Func<HttpRequestMessage, HttpResponseMessage> handler,
            Action<HttpRequestMessage>? capture = null)
        {
            _handler = handler;
            _capture = capture;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            _capture?.Invoke(request);
            return Task.FromResult(_handler(request));
        }
    }
}
