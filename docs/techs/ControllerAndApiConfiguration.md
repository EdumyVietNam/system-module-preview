# Controller & API Configuration

- [Giới thiệu](#giới-thiệu)
- [Mục đích](#mục-đích)
- [Kiến trúc hiện tại](#kiến-trúc-hiện-tại)
- [Thành phần chính](#thành-phần-chính)
- [Cách cấu hình](#cách-cấu-hình)
- [Global Filters](#global-filters)
- [Routing](#routing)
- [Response Convention](#response-convention)
- [Authorization](#authorization)
- [Cách hoạt động](#cách-hoạt-động)
- [Cách mở rộng](#cách-mở-rộng)
- [Quy tắc đang áp dụng](#quy-tắc-đang-áp-dụng)
- [Best Practices](#best-practices)
- [Những điểm cần lưu ý](#những-điểm-cần-lưu-ý)
- [Các lỗi thường gặp](#các-lỗi-thường-gặp)
- [Checklist cho lập trình viên](#checklist-cho-lập-trình-viên)

---

## Giới thiệu

Controller layer là điểm vào cho mọi HTTP request. Dự án dùng ASP.NET Core Controller với các global filters để xử lý exception và response format. Controller được đăng ký qua `AddControllers()` với cấu hình tối thiểu.

## Mục đích

- Tiếp nhận request, gọi business service, trả về response.
- Áp dụng các global filters (exception handling, response formatting).
- Cung cấp endpoint cho Swagger/OpenAPI discovery.

## Kiến trúc hiện tại

### Cấu trúc thư mục

```
Presentation.Authentication.API/
  Controllers/
    WeatherForecastController.cs     # Template controller (demo)
```

### Controller duy nhất (hiện tại)

```csharp
namespace Presentation.Authentication.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast(...)).ToArray();
        }
    }
}
```

**Đây là controller template mặc định**, sẽ được thay thế bằng các controller nghiệp vụ khi phát triển.

## Thành phần chính

### Controller Registration

Trong `Program.cs`:

```csharp
builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(ApiExceptionFilterAttribute));
    options.Filters.Add(typeof(ReturnResponseAttribute));
});
```

- `AddControllers()` — Đăng ký Controllers, model binding, validation.
- `options.Filters.Add` — Thêm global filters cho tất cả controllers.

### Convention mặc định

| Thiết lập | Giá trị |
|-----------|---------|
| `[ApiController]` | Bắt buộc trên mỗi Controller |
| `[Route]` | Bắt buộc trên mỗi Controller |
| Model validation | Tự động (`
[ApiController]` tự động trả về 400 khi ModelState invalid) |
| Attribute routing | Bắt buộc (không dùng convention-based routing) |

## Cách cấu hình

### AddControllers options

```csharp
builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(ApiExceptionFilterAttribute));
    options.Filters.Add(typeof(ReturnResponseAttribute));
});
```

**Các thiết lập hiện tại:**
- `Global Filters` — ApiExceptionFilterAttribute và ReturnResponseAttribute.
- `RespectBrowserAcceptHeader` — Không cấu hình (dùng mặc định).
- `SuppressAsyncSuffixInActionNames` — Không cấu hình (dùng mặc định).
- `InvalidModelStateResponseFactory` — Không cấu hình (dùng mặc định từ `[ApiController]`).

### ControllerBase

Mỗi Controller kế thừa `ControllerBase` (không dùng `Controller` với View support).

## Global Filters

### Cách hoạt động

Filters là các attributes được áp dụng global trên tất cả Controllers:

```mermaid
graph LR
    A[Request] --> B[Authorization Filter]
    B --> C[Action Filter - Before]
    C --> D[Model Binding]
    D --> E[Action Execution]
    E --> F[Exception Filter]
    F --> G[Action Filter - After]
    G --> H[Result Filter]
    H --> I[Response]
```

### ApiExceptionFilterAttribute (Exception Filter)

- Loại: `ExceptionFilterAttribute`
- Vị trí: Global
- Chức năng: Bắt mọi exception, map thành ProblemDetails, wrap qua MiddlewareContext.
- Chi tiết: Xem [Middleware.md](./Middleware.md#apiexceptionfilterattribute).

### ReturnResponseAttribute (Result Filter)

- Loại: `ResultFilterAttribute`
- Vị trí: Global
- Chức năng: Wrap ObjectResult thành ContentResult với ResultModel JSON.
- Chi tiết: Xem [Middleware.md](./Middleware.md#returnresponseattribute).

## Routing

### Attribute Routing

Dự án dùng attribute routing thay vì convention-based routing:

```csharp
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    [HttpGet(Name = "GetWeatherForecast")]
    public IEnumerable<WeatherForecast> Get() { ... }
}
```

- `[controller]` token tự động thay thế bằng tên Controller (không có suffix "Controller").
- Endpoint name cho phép tạo URL bằng `IUrlHelper`.

### Route Convention

| Pattern | Ví dụ | URL |
|---------|-------|-----|
| `[Route("[controller]")]` | `WeatherForecastController` | `/weatherforecast` |
| `[HttpGet]` | Mặc định | `GET /weatherforecast` |
| `[HttpGet("{id}")]` | Parameter | `GET /weatherforecast/5` |
| `[HttpPost]` | Create | `POST /weatherforecast` |

### Không dùng

- `app.UseRouting()` / `app.UseEndpoints()` (implicit qua `MapControllers()`).
- Area routing.
- Convention-based routing.

## Response Convention

### Format mặc định

Mọi response từ Controller (ObjectResult) sẽ được wrap:

```json
{
  "success": true,
  "error": "",
  "data": {}
}
```

### Controller methods và status code

| Controller method | HTTP Status Code | Kết quả trong ResultModel |
|---|---|---|
| `Ok(obj)` | 200 | `{ success: true, data: obj }` |
| `Created("", obj)` | 201 | `{ success: true, data: obj }` |
| `Accepted(obj)` | 202 | `{ success: true, data: obj }` |
| `NoContent()` | 204 | `{ success: true, data: null }` |
| `BadRequest(err)` | 400 | `{ success: false, error: "..." }` |
| `NotFound()` | 404 | `{ success: false, error: "..." }` |

### Response type

- Content-Type luôn là `application/json`.
- Response được set qua `ReturnResponseAttribute` (không dùng `ObjectResult` trực tiếp).
- Định dạng JSON: camelCase (qua `System.Text.Json`).

## Authorization

### Middleware

- `UseAuthentication()` — Xác thực danh tính từ JWT Bearer token.
- `UseAuthorization()` — Kiểm tra quyền dựa trên policy/role.

### Sử dụng trên Controller

```csharp
[Authorize]
public class SecureController : ControllerBase { }

[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase { }

[AllowAnonymous]
public class PublicController : ControllerBase { }
```

**Lưu ý:** Hiện tại chưa có JWT Authentication được cấu hình trong `AddAuthentication()` — chỉ có pipeline middleware.

## Cách hoạt động

### Luồng request hoàn chỉnh

```
HTTP Request
  │
  ├─ Swagger (Development)
  ├─ Request Localization
  ├─ Authentication (nếu có JWT)
  ├─ Authorization
  │
  ▼
Controller được chọn
  │
  ├─ ApiExceptionFilterAttribute (OnException — nếu có lỗi)
  ├─ Model Binding + Validation
  ├─ Action Method thực thi
  │   └─ Trả về ObjectResult (Ok, BadRequest, ...)
  ├─ ReturnResponseAttribute (OnResultExecuting)
  │   └─ MiddlewareContext.ModifyContentResult()
  │
  ▼
HTTP Response (JSON)
```

## Cách mở rộng

### Thêm Controller mới

1. Tạo file trong `Controllers/`:
```csharp
namespace Presentation.Authentication.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(new[] { "user1", "user2" });
        }
    }
}
```

2. Controller tự động được phát hiện qua `AddControllers()`.
3. Thêm resource files nếu cần localization.
4. Thêm mapping trong AutoMapper nếu trả về DTO.

### Thêm Filter mới

```csharp
public class MyCustomActionFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        // Before action
    }
}
```

Đăng ký global hoặc per-controller:

```csharp
// Global
options.Filters.Add(typeof(MyCustomActionFilter));

// Per-controller
[ServiceFilter(typeof(MyCustomActionFilter))]
public class MyController : ControllerBase { }
```

## Quy tắc đang áp dụng

- Controller đặt trong thư mục `Controllers/`, namespace `Presentation.Authentication.API.Controllers`.
- Mỗi Controller có attribute `[ApiController]` và `[Route("[controller]")]`.
- Controller kế thừa `ControllerBase` (không dùng `Controller`).
- Response trả về qua `Ok()`, `BadRequest()`, `NotFound()`, `Created()`, `NoContent()`.
- Không dùng `new ObjectResult()` trực tiếp — ReturnResponseAttribute chỉ wrap ObjectResult.
- Validation lỗi tự động trả về 400 nhờ `[ApiController]`.

## Best Practices

1. **Luôn dùng `[ApiController]`** — Tự động model validation, binding source inference.
2. **Đặt route theo chuẩn RESTful** — `[controller]`, `[action]`, `{id}`.
3. **Không dùng `new ObjectResult`** — Trả qua `Ok()`, `BadRequest()`, v.v.
4. **Không throw Exception trong Controller** — Để ApiExceptionFilterAttribute xử lý.
5. **Tách business logic vào Service layer** — Controller chỉ làm nhiệm vụ điều phối.
6. **Dùng IActionResult hoặc specific type** — `ActionResult<T>` cho Swagger schema chính xác.
7. **Đặt tên action theo HTTP method** — `Get`, `Create`, `Update`, `Delete`.

## Những điểm cần lưu ý

- Controller duy nhất hiện tại (`WeatherForecastController`) là template — sẽ được thay thế.
- Chưa có Authentication configured (`AddAuthentication()` chưa gọi) — middleware pipeline có `UseAuthentication()` nhưng chưa có scheme.
- Chưa có logging trong Controller (ngoại trừ ILogger từ template).
- Chưa có API Versioning.
- `NoContent()` trả về 204, `ReturnResponseAttribute` sẽ wrap với `data: null`.
- Model validation lỗi tự động từ `[ApiController]` sẽ xử lý trước khi tới `ApiExceptionFilterAttribute`.

## Các lỗi thường gặp

| Lỗi | Nguyên nhân | Giải pháp |
|-----|-------------|-----------|
| 404 trên endpoint | Thiếu `[ApiController]` hoặc route sai | Kiểm tra attribute |
| Model validation lỗi trả về 400 dạng khác | `[ApiController]` tự động xử lý | Kiểm tra ModelState trong filter |
| Response không wrap trong ResultModel | ReturnResponseAttribute không bắt được ObjectResult | Kiểm tra filter đã đăng ký global |
| Swagger không thấy endpoint | Controller thiếu `[ApiController]` | Thêm attribute |

## Checklist cho lập trình viên

- [ ] Controller mới có `[ApiController]` và `[Route]`?
- [ ] Controller kế thừa `ControllerBase`?
- [ ] Action method trả về `IActionResult` hoặc `ActionResult<T>`?
- [ ] Response dùng `Ok()`, `BadRequest()`, v.v. (không `new ObjectResult`)?
- [ ] Business logic đã tách vào Service layer?
- [ ] Model/DTO có validation attributes?
- [ ] Resource file đã được tạo?
- [ ] Mapping AutoMapper đã được cấu hình?
- [ ] Endpoint mới có xuất hiện trong Swagger?
