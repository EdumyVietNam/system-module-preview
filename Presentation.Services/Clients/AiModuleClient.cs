using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Presentation.Context.DTOs.AI;
using Presentation.Models.Configurations;

namespace Presentation.Services.Clients;

/// <summary>
/// Client xử lý rag AI, gọi sang AI module
/// </summary>
public interface IAiModuleClient
{
    Task<bool> CheckReadinessAsync(CancellationToken cancellationToken = default);

    Task<AiModuleAnswerResponse> AnswerAsync(
        int courseId,
        AiModuleAnswerRequest request,
        string requestId,
        CancellationToken cancellationToken = default);

    Task<AiModuleHistoryResponse> GetHistoryAsync(
        int courseId,
        string userId,
        string requestId,
        CancellationToken cancellationToken = default);
}

public sealed class AiModuleClient : IAiModuleClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;
    private readonly AiModuleConfiguration _configuration;
    private readonly ILogger<AiModuleClient> _logger;

    public AiModuleClient(
        HttpClient httpClient,
        IOptions<AiModuleConfiguration> options,
        ILogger<AiModuleClient> logger)
    {
        _httpClient = httpClient;
        _configuration = options.Value;
        _logger = logger;
        if (Uri.TryCreate(_configuration.BaseUrl, UriKind.Absolute, out var baseAddress))
            _httpClient.BaseAddress = baseAddress;
        _httpClient.Timeout = TimeSpan.FromSeconds(Math.Clamp(_configuration.TimeoutSeconds, 1, 180));
    }

    public async Task<bool> CheckReadinessAsync(CancellationToken cancellationToken = default)
    {
        if (_httpClient.BaseAddress is null || string.IsNullOrWhiteSpace(_configuration.ServiceKey))
            return false;

        using var message = new HttpRequestMessage(HttpMethod.Get, "health/ready");
        message.Headers.TryAddWithoutValidation("X-Edumy-Service-Key", _configuration.ServiceKey);
        AddOptionalHeader(message, "CF-Access-Client-Id", _configuration.AccessClientId);
        AddOptionalHeader(message, "CF-Access-Client-Secret", _configuration.AccessClientSecret);

        try
        {
            using var response = await _httpClient.SendAsync(
                message,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
            return response.StatusCode == HttpStatusCode.OK;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("AIModule readiness check timed out");
            return false;
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "AIModule readiness check failed");
            return false;
        }
    }

    public async Task<AiModuleAnswerResponse> AnswerAsync(
        int courseId,
        AiModuleAnswerRequest request,
        string requestId,
        CancellationToken cancellationToken = default)
    {
        if (_httpClient.BaseAddress is null || string.IsNullOrWhiteSpace(_configuration.ServiceKey))
            throw new AiModuleClientException("AI_UNAVAILABLE", 503, "AI module is not configured.");

        using var message = new HttpRequestMessage(
            HttpMethod.Post,
            $"ai-module/internal/v1/courses/{courseId}/assistant/answer")
        {
            Content = JsonContent.Create(request, options: JsonOptions)
        };
        message.Headers.TryAddWithoutValidation("X-Edumy-Service-Key", _configuration.ServiceKey);
        message.Headers.TryAddWithoutValidation("X-Request-ID", requestId);
        AddOptionalHeader(message, "CF-Access-Client-Id", _configuration.AccessClientId);
        AddOptionalHeader(message, "CF-Access-Client-Secret", _configuration.AccessClientSecret);

        try
        {
            using var response = await _httpClient.SendAsync(
                message,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var failure = TryParseError(body);
                throw new AiModuleClientException(
                    MapFailureCode(failure?.Code, response.StatusCode),
                    MapPublicStatus(response.StatusCode),
                    failure?.Message ?? "AI module is unavailable.");
            }

            var result = JsonSerializer.Deserialize<AiModuleAnswerResponse>(body, JsonOptions);
            return result ?? throw new AiModuleClientException(
                "AI_INVALID_RESPONSE", 502, "AI module returned an empty response.");
        }
        catch (AiModuleClientException)
        {
            throw;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new AiModuleClientException("AI_UNAVAILABLE", 503, "AI module timed out.");
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "AIModule request failed for course {CourseId}", courseId);
            throw new AiModuleClientException("AI_UNAVAILABLE", 503, "AI module is unavailable.");
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(exception, "AIModule returned invalid JSON for course {CourseId}", courseId);
            throw new AiModuleClientException("AI_INVALID_RESPONSE", 502, "AI module returned an invalid response.");
        }
    }

    public async Task<AiModuleHistoryResponse> GetHistoryAsync(
        int courseId,
        string userId,
        string requestId,
        CancellationToken cancellationToken = default)
    {
        if (_httpClient.BaseAddress is null || string.IsNullOrWhiteSpace(_configuration.ServiceKey))
            throw new AiModuleClientException("AI_UNAVAILABLE", 503, "AI module is not configured.");

        using var message = new HttpRequestMessage(
            HttpMethod.Get,
            $"ai-module/internal/v1/courses/{courseId}/assistant/history");
        message.Headers.TryAddWithoutValidation("X-Edumy-Service-Key", _configuration.ServiceKey);
        message.Headers.TryAddWithoutValidation("X-Edumy-User-Id", userId);
        message.Headers.TryAddWithoutValidation("X-Request-ID", requestId);
        AddOptionalHeader(message, "CF-Access-Client-Id", _configuration.AccessClientId);
        AddOptionalHeader(message, "CF-Access-Client-Secret", _configuration.AccessClientSecret);

        try
        {
            using var response = await _httpClient.SendAsync(
                message,
                HttpCompletionOption.ResponseHeadersRead,
                cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var failure = TryParseError(body);
                throw new AiModuleClientException(
                    MapFailureCode(failure?.Code, response.StatusCode),
                    MapPublicStatus(response.StatusCode),
                    failure?.Message ?? "AI module is unavailable.");
            }

            var result = JsonSerializer.Deserialize<AiModuleHistoryResponse>(body, JsonOptions);
            return result ?? throw new AiModuleClientException(
                "AI_INVALID_RESPONSE", 502, "AI module returned an empty response.");
        }
        catch (AiModuleClientException)
        {
            throw;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new AiModuleClientException("AI_UNAVAILABLE", 503, "AI module timed out.");
        }
        catch (HttpRequestException exception)
        {
            _logger.LogWarning(exception, "AIModule history request failed for course {CourseId}", courseId);
            throw new AiModuleClientException("AI_UNAVAILABLE", 503, "AI module is unavailable.");
        }
        catch (JsonException exception)
        {
            _logger.LogWarning(exception, "AIModule returned invalid history JSON for course {CourseId}", courseId);
            throw new AiModuleClientException("AI_INVALID_RESPONSE", 502, "AI module returned an invalid response.");
        }
    }

    private static void AddOptionalHeader(HttpRequestMessage message, string name, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            message.Headers.TryAddWithoutValidation(name, value);
    }

    private static AiModuleErrorResponse? TryParseError(string body)
    {
        try
        {
            return JsonSerializer.Deserialize<AiModuleErrorResponse>(body, JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string MapStatus(HttpStatusCode statusCode)
        => statusCode switch
        {
            HttpStatusCode.Unauthorized => "AI_UNAUTHORIZED",
            HttpStatusCode.Conflict => "AI_INDEX_NOT_READY",
            HttpStatusCode.BadGateway => "AI_INVALID_RESPONSE",
            _ => "AI_UNAVAILABLE"
        };

    private static string MapFailureCode(string? code, HttpStatusCode statusCode)
        => string.Equals(code, "index_unavailable", StringComparison.OrdinalIgnoreCase)
            ? "AI_INDEX_NOT_READY"
            : code ?? MapStatus(statusCode);

    private static int MapPublicStatus(HttpStatusCode statusCode)
        => statusCode switch
        {
            HttpStatusCode.Conflict => 409,
            HttpStatusCode.BadGateway => 502,
            HttpStatusCode.BadRequest or HttpStatusCode.UnprocessableEntity => 400,
            _ => 503
        };
}

public sealed class AiModuleClientException : Exception
{
    public AiModuleClientException(string code, int statusCode, string message)
        : base(message)
    {
        Code = code;
        StatusCode = statusCode;
    }

    public string Code { get; }
    public int StatusCode { get; }
}
