# Middleware

- [Giới thiệu](#giới-thiệu)
- [Mục đích](#mục-đích)
- [Kiến trúc hiện tại](#kiến-trúc-hiện-tại)
- [Thành phần chính](#thành-phần-chính)
- [Middleware Pipeline](#middleware-pipeline)
- [ApiExceptionFilterAttribute](#apiexceptionfilterattribute)
- [ReturnResponseAttribute](#returnresponseattribute)
- [MiddlewareContext](#middlewarecontext)
- [NotFoundException](#notfoundexception)
- [ResultModel — Response Envelope](#resultmodel--response-envelope)
- [Cách hoạt động](#cách-hoạt-động)
- [Cách mở rộng](#cách-mở-rộng)
- [Quy tắc đang áp dụng](#quy-tắc-đang-áp-dụng)
- [Best Practices](#best-practices)
- [Những điểm cần lưu ý](#những-điểm-cần-lưu-ý)
- [Các lỗi thường gặp](#các-lỗi-thường-gặp)
- [Checklist cho lập trình viên](#checklist-cho-lập-trình-viên)

---

## Giới thiệu

AuthenticationModule sử dụng kiến trúc Middleware của ASP.NET Core kết hợp với global Action Filters để xử lý request/response pipeline. Exception handling và response formatting được thực hiện qua Filter Attributes thay vì middleware truyền thống.

## Mục đích

- Xử lý exception tập trung, trả về response chuẩn.
- Chuẩn hóa mọi API response về cùng một định dạng (`ResultModel`).
- Cung cấp pipeline bảo mật (Authentication → Authorization).
- Hỗ trợ đa ngôn ngữ qua Request Localization.

## Kiến trúc hiện tại

Dự án **không** dùng custom middleware (`app.UseMiddleware<T>()`). Toàn bộ xử lý exception và response formatting được thực hiện qua **global Action Filters** trên Controller. Pipeline middleware gồm các middleware tích hợp sẵn của ASP.NET Core.

### Vị trí file

| File | Vai trò |
|------|---------|
| `Presentation.Extensions/Middlewares/ApiExceptionFilterAttribute.cs` | Exception filter global — bắt và xử lý mọi exception |
| `Presentation.Extensions/Middlewares/ReturnResponseAttribute.cs` | Result filter global — wrap response thành `ResultModel` |
| `Presentation.Extensions/Middlewares/MiddlewareContext.cs` | Static helper — tạo ContentResult chuẩn |
| `Presentation.Extensions/Exceptions/NotFoundException.cs` | Custom exception class |
| `Presentation.Models/Models/ResultModel.cs` | Response envelope model |
| `Presentation.Authentication.API/Program.cs` | Pipeline configuration |

### Namespace convention

| File | Namespace |
|------|-----------|
| `Middlewares/*` | `Presentation.Extensions` |
| `Exceptions/*` | `Presentation.Extensions` |
| `Models/ResultModel.cs` | `Presentation.Model` |

## Thành phần chính

```mermaid
graph TD
    A[HTTP Request] --> B[Swagger Middleware]
    B --> C[Request Localization Middleware]
    C --> D[Authentication Middleware]
    D --> E[Authorization Middleware]
    E --> F[Controller Dispatch]
    F --> G[ApiExceptionFilterAttribute]
    G --> H[Action Execution]
    H --> I[ReturnResponseAttribute]
    I --> J[HTTP Response]
    G -.->|Exception| K[MiddlewareContext]
    K --> L[ResultModel]
    I --> K
```

## Middleware Pipeline

Thứ tự đăng ký trong `Program.cs`:

```csharp
#region Middleware Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("vi")
    .AddSupportedCultures("vi", "en")
    .AddSupportedUICultures("vi", "en");

app.UseRequestLocalization(localizationOptions);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

#endregion Middleware Pipeline
```

### Thứ tự đầy đủ

| Thứ tự | Middleware | Điều kiện | Mục đích |
|--------|-----------|-----------|----------|
| 1 | Swagger | Development | Tài liệu API |
| 2 | Swagger UI | Development | Giao diện thử nghiệm API |
| 3 | Request Localization | Luôn bật | Đặt culture từ request |
| 4 | Authentication | Luôn bật | Xác thực danh tính |
| 5 | Authorization | Luôn bật | Kiểm tra quyền truy cập |
| 6 | Map Controllers | Luôn bật | Dispatch request đến Controller |
| 7 | ApiExceptionFilterAttribute | Global filter | Bắt exception, trả về ProblemDetails |
| 8 | ReturnResponseAttribute | Global filter | Wrap ObjectResult → ResultModel |

### Lưu ý

- `UseHttpsRedirection()` **không** được đăng ký (đã loại bỏ).
- `UseCors()` **không** được đăng ký (dù `AddCors()` đã được cấu hình trong services).
- `UseStaticFiles()` **không** được đăng ký.

## ApiExceptionFilterAttribute

### Cách hoạt động

`ApiExceptionFilterAttribute` kế thừa `ExceptionFilterAttribute` và sử dụng dictionary-based handler pattern:

```csharp
public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
{
    private readonly IDictionary<Type, Action<ExceptionContext>> _exceptionHandlers;

    public ApiExceptionFilterAttribute()
    {
        _exceptionHandlers = new Dictionary<Type, Action<ExceptionContext>>
        {
            { typeof(ValidationException), HandleValidationException },
            { typeof(NotFoundException), HandleNotFoundException },
            { typeof(UnauthorizedAccessException), HandleUnauthorizedAccessException },
            { typeof(BadHttpRequestException), HandleInternalServerErrorException }
        };
    }
}
```

### Luồng xử lý

```mermaid
flowchart TD
    A[Exception xảy ra] --> B{Kiểm tra type trong dictionary?}
    B -->|Có| C[Gọi handler tương ứng]
    B -->|Không| D{ModelState valid?}
    D -->|Không| E[HandleInvalidModelStateException]
    D -->|Có| F[HandleUnknownException]
    C --> G[MiddlewareContext.ModifyContentResult]
    E --> G
    F --> G
    G --> H[ContentResult với ResultModel]
```

### Exception → HTTP Status Code mapping

| Exception Type | Status Code | Handler |
|----------------|-------------|---------|
| `ValidationException` | 400 | `HandleValidationException` |
| `NotFoundException` | — | (throw `NotImplementedException`) |
| `UnauthorizedAccessException` | 401 | `HandleUnauthorizedAccessException` |
| `BadHttpRequestException` | 500 | `HandleInternalServerErrorException` |
| ModelState invalid | 400 | `HandleInvalidModelStateException` |
| Không xác định | 500 | `HandleUnknownException` |

### Chi tiết các handler

**HandleValidationException:**
```csharp
private void HandleValidationException(ExceptionContext context)
{
    ValidationException? exception = context.Exception as ValidationException;
    ValidationProblemDetails details = new ValidationProblemDetails
    {
        Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
        Detail = exception?.Message
    };
    context.Result = MiddlewareContext.ModifyContentResult(StatusCodes.Status400BadRequest, details);
    context.ExceptionHandled = true;
}
```

Mỗi handler:
1. Tạo `ProblemDetails` hoặc `ValidationProblemDetails` với thông tin lỗi.
2. Gọi `MiddlewareContext.ModifyContentResult(statusCode, details)` để tạo `ContentResult`.
3. Set `context.ExceptionHandled = true` để đánh dấu exception đã được xử lý.

### Lưu ý

- `HandleNotFoundException` hiện tại **throw `NotImplementedException`** — chưa được implement. Cần bổ sung handler khi phát triển business logic.

## ReturnResponseAttribute

### Cách hoạt động

`ReturnResponseAttribute` kế thừa `ResultFilterAttribute` và can thiệp vào `OnResultExecuting` (trước khi response được gửi đi):

```csharp
public class ReturnResponseAttribute : ResultFilterAttribute
{
    public override void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult originResult)
        {
            context.HttpContext.Response.ContentType = "application/json";
            int statusCode = originResult.StatusCode ?? StatusCodes.Status200OK;
            context.Result = MiddlewareContext.ModifyContentResult(statusCode, originResult.Value);
        }
        else
        {
            base.OnResultExecuting(context);
        }
    }
}
```

### Luồng xử lý

1. Controller trả về `ObjectResult` (vd: `Ok(result)`, `BadRequest(error)`, `NotFound()`).
2. `ReturnResponseAttribute` kiểm tra nếu result là `ObjectResult`:
   - Set `Content-Type` header thành `application/json`.
   - Lấy `StatusCode` từ result (mặc định 200).
   - Gọi `MiddlewareContext.ModifyContentResult()` để wrap thành `ResultModel`.
3. Nếu result **không** phải `ObjectResult` (vd: `ChallengeResult`, `RedirectResult`), gọi base để xử lý mặc định.

## MiddlewareContext

### Cách hoạt động

`MiddlewareContext` là static helper class chịu trách nhiệm:

1. Tạo `ContentResult` với `Content-Type: application/json`.
2. Chuyển đổi response body thành `ResultModel` JSON.
3. Xác định success/failure dựa trên status code.

### Method chính

```csharp
public static IActionResult ModifyContentResult(int statusCode, object content)
```

### ResultModel building logic

```mermaid
flowchart TD
    A[ModifyContentResult statusCode, body] --> B[Tạo ResultModel]
    B --> C{IsSuccess?}
    C -->|200/201/202/204| D[Success = true, Data = body]
    C -->|Khác| E[Success = false]
    E --> F{body type?}
    F -->|string| G[Error = body]
    F -->|ProblemDetails| H[Error = Detail]
    H --> I{Có ValidationProblemDetails?}
    I -->|Có| J[Error += errors từ Errors.Values]
    F -->|SerializableError| K[Error = errors từ Values]
    F -->|ResultErrorModel| L[Error = Message, Data = Data]
    D --> M[Serialize → JSON camelCase]
    G --> M
    J --> M
    K --> M
    L --> M
    M --> N[ContentResult]
```

### Serialization

Sử dụng `System.Text.Json` với cấu hình:

```csharp
var options = new JsonSerializerOptions
{
    ReferenceHandler = ReferenceHandler.IgnoreCycles,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};
```

- **IgnoreCycles** — Xử lý reference loop trong object graph.
- **CamelCase** — Tuân thủ convention JavaScript.

## NotFoundException

Custom exception với static factory methods:

```csharp
public sealed class NotFoundException : Exception
{
    public static void ThrowNotFoundException(string message);
    public static void ThrowNotFoundException(string message, Exception innerException);
    public static void ThrowNotFoundException(string message, object key);
}
```

### Khi nào dùng

Khi một entity không được tìm thấy trong database. Ví dụ:

```csharp
NotFoundException.ThrowNotFoundException("User", userId);
// => Entity 'User' 123) was not found.
```

### Lưu ý

Hiện tại `HandleNotFoundException` trong `ApiExceptionFilterAttribute` chưa được implement (throw `NotImplementedException`). Cần implement để bắt `NotFoundException` và trả về 404.

## ResultModel — Response Envelope

### Định dạng chung

Mọi API response đều được wrap trong `ResultModel`:

```json
{
  "success": true,
  "error": "",
  "data": {}
}
```

### Các model

| Class | Mô tả |
|-------|-------|
| `ResultModel` | Base response: `Success`, `Error`, `Data` |
| `DataResponseModel<T>` | Generic typed response |
| `DataResponseListModel<T>` | Generic list response |
| `ResultErrorModel` | Error với `Message` và `Data` |

## Cách hoạt động

### Luồng request thành công

```
Request → Controller → Ok(result)
  → ReturnResponseAttribute.OnResultExecuting
    → MiddlewareContext.ModifyContentResult(200, result)
      → ResultModel { Success: true, Data: result }
      → JSON serialize
    → ContentResult (application/json)
```

### Luồng request có exception

```
Request → Controller → throw Exception
  → ApiExceptionFilterAttribute.OnException
    → Dictionary lookup → handler
    → ProblemDetails
    → MiddlewareContext.ModifyContentResult(4xx/5xx, problemDetails)
      → ResultModel { Success: false, Error: message, Data: problemDetails }
      → JSON serialize
    → ContentResult (application/json)
```

## Cách mở rộng

### Thêm exception handler mới

1. Thêm entry vào dictionary trong constructor:
```csharp
{ typeof(MyCustomException), HandleMyCustomException }
```

2. Implement handler method:
```csharp
private void HandleMyCustomException(ExceptionContext context)
{
    var details = new ProblemDetails { ... };
    context.Result = MiddlewareContext.ModifyContentResult(StatusCodes.Status400BadRequest, details);
    context.ExceptionHandled = true;
}
```

### Thêm middleware mới

Trong `Program.cs`, region `Middleware Pipeline`:

```csharp
app.UseMiddleware<MyCustomMiddleware>();
```

## Quy tắc đang áp dụng

- Exception được xử lý qua `ExceptionFilterAttribute` (global filter), không qua middleware.
- Response được chuẩn hóa qua `ResultFilterAttribute` (global filter).
- Mọi response đều dùng `ContentResult` với `Content-Type: application/json`.
- Pipeline tuân thủ thứ tự: Swagger → Localization → Authentication → Authorization → Controllers.
- Built-in middleware (`UseAuthentication`, `UseAuthorization`) được ưu tiên hơn custom middleware.

## Best Practices

1. **Luôn set `ExceptionHandled = true`** — Đánh dấu exception đã xử lý để ASP.NET Core không tự động xử lý lại.
2. **Dùng ProblemDetails** — Tuân thủ RFC 7807 cho error response.
3. **Giữ Response Format nhất quán** — Mọi response đều qua `ReturnResponseAttribute`.
4. **Implement NotFoundException handler** — Handler hiện tại throw NotImplementedException, cần implement khi có business logic.
5. **Test exception filter** — Viết unit test cho từng exception handler.

## Những điểm cần lưu ý

- `HandleNotFoundException` hiện tại **chưa hoạt động** (throw NotImplementedException).
- CORS được cấu hình trong services (`AddCors`) nhưng **chưa kích hoạt** trong middleware pipeline (thiếu `UseCors()`).
- Middleware pipeline không có `UseHttpsRedirection` — HTTPS redirect không hoạt động.
- `MiddlewareContext` dùng `System.Text.Json`, không dùng Newtonsoft.Json — cần lưu ý khi migrate.
- Namespace của middleware files là `Presentation.Extensions` dù file nằm trong thư mục `Middlewares/`.

## Các lỗi thường gặp

| Lỗi | Nguyên nhân | Giải pháp |
|-----|-------------|-----------|
| Response không được wrap trong `ResultModel` | `ReturnResponseAttribute` không đăng ký global | Thêm `options.Filters.Add(typeof(ReturnResponseAttribute))` |
| Exception trả về 500 dù là lỗi validation | Exception type không có trong dictionary | Thêm handler cho exception type đó |
| Swagger hiển thị JSON schema không đúng | Response không qua `ReturnResponseAttribute` | Đảm bảo filter được đăng ký |

## Checklist cho lập trình viên

- [ ] Khi thêm exception type mới, đã thêm handler vào dictionary?
- [ ] Khi thêm custom middleware, đã đặt đúng thứ tự trong pipeline?
- [ ] Khi controller trả về kết quả, đã dùng `Ok()`, `BadRequest()`, `NotFound()` thay vì `new ObjectResult()`?
- [ ] Đã kiểm tra response format là `ResultModel`?
- [ ] Cần implement `HandleNotFoundException` chưa?
- [ ] Cần kích hoạt CORS middleware không?
