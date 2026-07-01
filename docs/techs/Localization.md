# Localization

- [Giới thiệu](#giới-thiệu)
- [Mục đích](#mục-đích)
- [Kiến trúc hiện tại](#kiến-trúc-hiện-tại)
- [Thành phần chính](#thành-phần-chính)
- [Cách cấu hình](#cách-cấu-hình)
- [Resource Files](#resource-files)
- [Request Localization Middleware](#request-localization-middleware)
- [Cách sử dụng trong Controller](#cách-sử-dụng-trong-controller)
- [Luồng hoạt động](#luồng-hoạt-động)
- [Cách mở rộng](#cách-mở-rộng)
- [Quy tắc đang áp dụng](#quy-tắc-đang-áp-dụng)
- [Best Practices](#best-practices)
- [Những điểm cần lưu ý](#những-điểm-cần-lưu-ý)
- [Các lỗi thường gặp](#các-lỗi-thường-gặp)
- [Checklist cho lập trình viên](#checklist-cho-lập-trình-viên)

---

## Giới thiệu

Dự án hỗ trợ đa ngôn ngữ thông qua ASP.NET Core Localization. Hai ngôn ngữ được hỗ trợ: **Tiếng Việt (vi)** và **Tiếng Anh (en)**, với mặc định là **Tiếng Việt**.

## Mục đích

- Hiển thị thông báo, lỗi, và nội dung theo ngôn ngữ người dùng chọn.
- Tách biệt string resources khỏi code, dễ dàng thêm ngôn ngữ mới.
- Cho phép người dùng gửi ngôn ngữ qua HTTP request (header, query, cookie).

## Kiến trúc hiện tại

### Cấu trúc thư mục

```
Presentation.Authentication.API/
  Resources/
    WeatherForecastController.en.resx    # English resource
    WeatherForecastController.vi.resx    # Vietnamese resource
```

### Quy tắc đặt tên file

```
{ControllerName}.{culture}.resx
```

### Các package

| Package | Phiên bản |
|---------|-----------|
| `Microsoft.AspNetCore.Localization` | 2.3.11 |
| `Microsoft.Extensions.Localization` | 10.0.9 |

## Cách cấu hình

### 1. Đăng ký Service

Trong `Program.cs`, region `Localization Configuration`:

```csharp
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
```

- `ResourcesPath` — Đường dẫn đến thư mục chứa `.resx` files (tương đối từ project root).

### 2. Cấu hình Middleware

Trong `Program.cs`, region `Middleware Pipeline`:

```csharp
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("vi")
    .AddSupportedCultures("vi", "en")
    .AddSupportedUICultures("vi", "en");

app.UseRequestLocalization(localizationOptions);
```

- `SetDefaultCulture("vi")` — Culture mặc định nếu không xác định được từ request.
- `AddSupportedCultures("vi", "en")` — Các culture được hỗ trợ (định dạng số, ngày tháng).
- `AddSupportedUICultures("vi", "en")` — Các culture được hỗ trợ (UI strings).

## Resource Files

### Quy tắc

- File `.resx` được đặt trong thư mục `Resources/` (theo `ResourcesPath`).
- Tên file: `{ControllerName}.{culture}.resx`.
- Key: Tên message (vd: `WeatherForecast_Error`).
- Value: Nội dung message theo ngôn ngữ tương ứng.

### Ví dụ: `WeatherForecastController.vi.resx`

| Key | Value |
|-----|-------|
| `WeatherForecast_Error` | Đã xảy ra lỗi trong quá trình xử lý... |
| `WeatherForecast_InvalidData` | Dữ liệu không hợp lệ. |
| `WeatherForecast_NotFound` | Không tìm thấy dữ liệu thời tiết. |

### Ví dụ: `WeatherForecastController.en.resx`

| Key | Value |
|-----|-------|
| `WeatherForecast_Error` | An error occurred while processing... |
| `WeatherForecast_InvalidData` | Invalid data. |
| `WeatherForecast_NotFound` | Weather forecast not found. |

### Cách thêm Resource

Khi cần thêm string mới, thêm entry vào tất cả file `.resx` với cùng key:

```xml
<data name="KeyName" xml:space="preserve">
    <value>Translated text</value>
</data>
```

## Request Localization Middleware

### Cách xác định culture

`RequestLocalizationMiddleware` xác định culture theo thứ tự ưu tiên:

1. **Query string** — `?culture=vi&ui-culture=vi`
2. **Cookie** — `.AspNetCore.Culture`
3. **Accept-Language header** — Trình duyệt gửi
4. **Default culture** — `"vi"` (cấu hình trong code)

### Thứ tự middleware

```
Request → Swagger → RequestLocalization → Authentication → Authorization → Controllers
```

Culture được thiết lập trước khi Authentication để các message lỗi xác thực có thể được dịch.

## Cách sử dụng trong Controller

### Constructor Injection

```csharp
public class WeatherForecastController : ControllerBase
{
    private readonly IStringLocalizer<WeatherForecastController> _localizer;

    public WeatherForecastController(IStringLocalizer<WeatherForecastController> localizer)
    {
        _localizer = localizer;
    }
}
```

### Sử dụng

```csharp
var errorMessage = _localizer["WeatherForecast_Error"];
var notFoundMessage = _localizer["WeatherForecast_NotFound"];
```

### Shared Resource (khi cần)

Nếu cần dùng resource chung cho nhiều Controller, tạo `SharedResource` class:

```csharp
// Tạo class marker (có thể empty)
public class SharedResource { }
```

Tạo file resource: `Resources/SharedResource.vi.resx`, `Resources/SharedResource.en.resx`.

Inject:

```csharp
private readonly IStringLocalizer<SharedResource> _localizer;
```

## Luồng hoạt động

```
Request gửi header Accept-Language: vi
  │
  ▼
RequestLocalizationMiddleware
  ├─ Đọc Accept-Language → "vi"
  ├─ Set CultureInfo.CurrentCulture = "vi"
  └─ Set CultureInfo.CurrentUICulture = "vi"
  │
  ▼
Controller gọi _localizer["Key"]
  │
  ▼
IStringLocalizer tìm resource:
  ├─ Resources/{ControllerName}.vi.resx
  ├─ Key: "Key"
  └─ Trả về giá trị tương ứng
```

Nếu không tìm thấy key trong resource của culture hiện tại, fallback về default culture ("vi").

## Cách mở rộng

### Thêm ngôn ngữ mới

1. Thêm culture vào `SupportedCultures` và `SupportedUICultures`:
```csharp
.AddSupportedCultures("vi", "en", "ja")
.AddSupportedUICultures("vi", "en", "ja")
```

2. Tạo file `.resx` mới:
```
Resources/
  WeatherForecastController.ja.resx
  WeatherForecastController.vi.resx
  WeatherForecastController.en.resx
```

3. Thêm entry cho mỗi key.

### Thêm Resource cho Controller mới

1. Tạo file `Resources/{ControllerName}.vi.resx`.
2. Tạo file `Resources/{ControllerName}.en.resx`.
3. Thêm các entry tương ứng.
4. Inject `IStringLocalizer<{ControllerName}>` trong Controller.

## Quy tắc đang áp dụng

- Resource files đặt trong thư mục `Resources/` (config qua `ResourcesPath`).
- Tên file theo pattern `{ControllerName}.{culture}.resx`.
- Hai ngôn ngữ: Tiếng Việt (default) và Tiếng Anh.
- Culture mặc định: `"vi"`.
- Không có Shared Resource class — mỗi Controller có resource riêng.
- Không dùng DataAnnotation localization cho validation messages.

## Best Practices

1. **Luôn đồng bộ key giữa các file resx** — Nếu thêm key trong file `.vi.resx`, thêm tương ứng trong `.en.resx`.
2. **Đặt tên key có tổ chức** — Dùng prefix: `{Controller}_{Action}_{Description}` (vd: `WeatherForecast_Error`).
3. **Dùng IStringLocalizer<T> thay vì IStringLocalizer (non-generic)** — Generic version type-safe hơn.
4. **Không hardcode message trong Controller** — Luôn dùng `_localizer["Key"]`.
5. **Tạo SharedResource cho message dùng chung** — Tránh duplicate key giữa các Controller.
6. **Kiểm tra fallback** — Khi thêm ngôn ngữ mới, resource không đầy đủ sẽ fallback về default.

## Những điểm cần lưu ý

- Chỉ có resource cho `WeatherForecastController` — các Controller mới cần tạo resource riêng.
- Chưa có localization cho DataAnnotation validation messages (dùng `FluentValidation.AspNetCore` thay thế).
- `IStringLocalizer` inject vào Controller, không inject vào Middleware/Filter — cần hỗ trợ thêm nếu cần dịch message từ `ApiExceptionFilterAttribute`.
- `Microsoft.Extensions.Localization` v10.0.9 có thể gây conflict version với ASP.NET Core 8 — đã được thêm explicit để override.

## Các lỗi thường gặp

| Lỗi | Nguyên nhân | Giải pháp |
|-----|-------------|-----------|
| Resource không tìm thấy | Sai đường dẫn `ResourcesPath` | Kiểm tra thư mục Resources đúng project |
| Key không có trong resource | Chưa thêm entry | Thêm entry vào tất cả file resx |
| Luôn hiển thị default culture | Culture detection sai | Kiểm tra RequestLocalizationOptions, Accept-Language header |
| MissingManifestResourceException | Tên file resx sai convention | Đảm bảo format `{Controller}.{culture}.resx` |

## Checklist cho lập trình viên

- [ ] Controller mới có resource file (cả .vi.resx và .en.resx)?
- [ ] Key trong resource được đặt tên theo convention?
- [ ] Đã inject `IStringLocalizer<T>` trong Controller?
- [ ] Message trong Controller dùng `_localizer["Key"]` thay vì hardcode?
- [ ] Nếu thêm ngôn ngữ mới, đã cập nhật `SupportedCultures`?
- [ ] Key mới đã được thêm trong tất cả file resx?
