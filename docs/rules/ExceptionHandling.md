# Exception Handling Standards

## [!] Exception Filter Architecture

Sử dụng `ExceptionFilterAttribute` để xử lý tập trung:

```csharp
public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
{
    private readonly IDictionary<Type, Action<ExceptionContext>> _exceptionHandlers;
    // ...
}
```

## [!] Exception Type Mapping

| Exception Type | HTTP Status | Handler |
|---------------|-------------|---------|
| `ValidationException` (System) | 400 | `HandleValidationException` |
| `NotFoundException` (Custom) | 404 | `HandleNotFoundException` |
| `UnauthorizedAccessException` | 401 | `HandleUnauthorizedAccessException` |
| `BadHttpRequestException` | 500 | `HandleInternalServerErrorException` |
| Không xác định | 500 | `HandleUnknownException` |
| ModelState invalid | 400 | `HandleInvalidModelStateException` |

## [!] Exception Filter Registration

```csharp
// Program.cs
builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(ApiExceptionFilterAttribute));
    options.Filters.Add(typeof(ReturnResponseAttribute));
});
```

## [!] Custom Exception: NotFoundException

```csharp
namespace Presentation.Extensions
{
    public sealed class NotFoundException : Exception
    {
        private NotFoundException(string message) : base(message) { }
        private NotFoundException(string name, object key)
            : base($"Entity '{name}' {key ?? "(empty)"}) was not found.") { }

        public static void ThrowNotFoundException(string message)
            => throw new NotFoundException(message);

        public static void ThrowNotFoundException(string message, object key)
            => throw new NotFoundException(message, key);
    }
}
```

## [!] MiddlewareContext (Response Envelope Builder)

```csharp
public static class MiddlewareContext
{
    public static IActionResult ModifyContentResult(int statusCode, object content)
    {
        string resultData = ModifyResult(statusCode, content);
        return new ContentResult
        {
            StatusCode = statusCode,
            Content = resultData
        };
    }

    private static string ModifyResult(int statusCode, object body)
    {
        ResultModel result = new ResultModel();
        result.Success = IsSuccess(statusCode);
        result.Data = body;

        if (!result.Success)
        {
            // Extract error message from various error types
            if (body is string message)
                result.Error = message;
            else if (body is ProblemDetails problemDetails)
                result.Error = problemDetails.Detail;
            else if (body is ValidationProblemDetails vpd)
                // Extract errors
            else if (body is ResultErrorModel errorModel)
            {
                result.Error = errorModel.Message;
                result.Data = errorModel.Data;
            }
        }

        // Serialize with CamelCase
        var settings = new JsonSerializerSettings
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        };
        settings.ContractResolver = new CamelCasePropertyNamesContractResolver();
        return JsonConvert.SerializeObject(result, settings);
    }

    private static bool IsSuccess(int status)
        => status is 200 or 201 or 202 or 204;
}
```

## [!] Error Response Format

**Success:**
```json
{
    "success": true,
    "error": "",
    "data": {}
}
```

**Error:**
```json
{
    "success": false,
    "error": "Error message",
    "data": null
}
```

**Validation Error:**
```json
{
    "success": false,
    "error": "Field1 is required, Field2 is invalid",
    "data": null
}
```

## [!] ResultErrorModel

```csharp
public class ResultErrorModel
{
    public string Message { get; set; }
    public string Data { get; set; }
}
```

## [!] Logging Convention for Exceptions

Mọi exception trong controller actions phải được log:

```csharp
catch (Exception ex)
{
    _logger.LogError(ex, "Error message with context {Context}", contextParam);
    return StatusCode(500, _localizer["..._Error"].Value);
}
```
