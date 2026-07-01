# Swagger

- [Giới thiệu](#giới-thiệu)
- [Mục đích](#mục-đích)
- [Kiến trúc hiện tại](#kiến-trúc-hiện-tại)
- [Cách cấu hình](#cách-cấu-hình)
- [Cách hoạt động](#cách-hoạt-động)
- [Cách mở rộng](#cách-mở-rộng)
- [Quy tắc đang áp dụng](#quy-tắc-đang-áp-dụng)
- [Best Practices](#best-practices)
- [Những điểm cần lưu ý](#những-điểm-cần-lưu-ý)
- [Các lỗi thường gặp](#các-lỗi-thường-gặp)
- [Checklist cho lập trình viên](#checklist-cho-lập-trình-viên)

---

## Giới thiệu

Swagger (OpenAPI) được tích hợp trong dự án để tự động tạo tài liệu API, cho phép developer frontend và tester có thể khám phá và thử nghiệm API trực tiếp qua giao diện Swagger UI.

## Mục đích

- Tự động sinh tài liệu API từ code và XML comments.
- Cung cấp giao diện thử nghiệm API (Swagger UI).
- Hỗ trợ JWT Bearer Authentication để test các endpoint có bảo vệ.
- Chuẩn hóa cách expose API qua OpenAPI Specification.

## Kiến trúc hiện tại

Swagger được cấu hình trực tiếp trong `Program.cs` thông qua package `Swashbuckle.AspNetCore` 6.6.2. Dự án **chưa** có Extension Method riêng cho Swagger — toàn bộ cấu hình nằm inline.

### Vị trí cấu hình

| File | Dòng |
|------|------|
| `Presentation.Authentication.API/Program.cs` | 22 (AddSwaggerGen), 67-69 (UseSwagger) |

### Package

```xml
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.2" />
```

## Cách cấu hình

### 1. Đăng ký Service

Trong `Program.cs`, region `Controller & API Configuration`:

```csharp
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
```

- `AddEndpointsApiExplorer()` — Cho phép API Explorer phát hiện endpoints. Bắt buộc để Swagger hoạt động với Minimal API và Controller.
- `AddSwaggerGen()` — Đăng ký Swagger generator vào DI container.

### 2. Kích hoạt Middleware

Trong `Program.cs`, region `Middleware Pipeline`:

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

- Swagger chỉ được bật trong môi trường Development.
- `UseSwagger()` — Sinh file JSON OpenAPI tại endpoint `/swagger/v1/swagger.json`.
- `UseSwaggerUI()` — Phục vụ giao diện Swagger UI tại `/swagger`.

### 3. launchSettings.json

Cấu hình trong `Properties/launchSettings.json`:

```json
{
  "profiles": {
    "http": {
      "launchUrl": "swagger",
      "applicationUrl": "http://localhost:5083"
    }
  }
}
```

Swagger được đặt làm trang khởi động mặc định khi chạy ở chế độ Development.

## Cách hoạt động

1. Khi ứng dụng khởi động, `AddSwaggerGen()` quét tất cả Controller và endpoint.
2. Ở mỗi request đến `/swagger` (chỉ Development), middleware `UseSwagger()` và `UseSwaggerUI()` xử lý:
   - `UseSwagger()` — Serialize OpenAPI document thành JSON.
   - `UseSwaggerUI()` — Render giao diện HTML/JS từ JSON document.

## Cách mở rộng

### Thêm thông tin API

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AuthenticationModule API",
        Version = "v1",
        Description = "API xác thực và phân quyền cho nền tảng EDUMY"
    });
});
```

### Thêm JWT Bearer Authentication

```csharp
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});
```

### Thêm Schema Filter

```csharp
c.SchemaFilter<SwaggerExcludePropertySchemaFilter>();
c.SchemaFilter<DefaultValueSchemaFilter>();
```

## Quy tắc đang áp dụng

- Swagger chỉ bật trong môi trường Development (kiểm tra bằng `app.Environment.IsDevelopment()`).
- Chưa có document-level configuration (Title, Version, Description).
- Chưa có Security Definition cho JWT.
- Chưa có XML Documentation được cấu hình.
- Chưa có Schema Filter.
- Chưa có API Versioning.

## Best Practices

1. **Luôn thêm Security Definition cho JWT** — Nếu dự án có Authentication, cần cấu hình để Swagger UI có thể gửi Bearer token.
2. **Bật XML Documentation** — Để Swagger hiển thị comments từ Controller và Model.
3. **Giới hạn môi trường** — Chỉ bật Swagger ở Development/Staging, không bật ở Production.
4. **Sử dụng Schema Filter** — Để ẩn các property không cần thiết khỏi tài liệu.
5. **Đặt Swagger làm launch URL** — Giúp developer dễ dàng test API khi khởi động.

## Những điểm cần lưu ý

- Swagger hiện tại dùng cấu hình mặc định, chưa tối ưu cho production.
- Thiếu cấu hình JWT Authentication trong Swagger — khi thêm JWT, cần cập nhật Swagger để có thể test.
- `AddEndpointsApiExplorer()` bắt buộc phải được gọi trước `AddSwaggerGen()`.

## Các lỗi thường gặp

| Lỗi | Nguyên nhân | Giải pháp |
|-----|-------------|-----------|
| Swagger UI không hiển thị | Thiếu `AddEndpointsApiExplorer()` | Thêm `builder.Services.AddEndpointsApiExplorer()` |
| Swagger không thấy Controller | Controller không có `[ApiController]` hoặc route | Thêm attribute đầy đủ |
| Swagger hiển thị ở Production | Thiếu kiểm tra môi trường | Thêm `if (app.Environment.IsDevelopment())` |

## Checklist cho lập trình viên

- [ ] Đã kiểm tra Swagger hoạt động ở môi trường Development?
- [ ] Đã kiểm tra Swagger không hoạt động ở các môi trường khác?
- [ ] Nếu có JWT, đã cấu hình Security Definition?
- [ ] Nếu có XML comments, đã cấu hình `IncludeXmlComments`?
- [ ] Các endpoint mới có xuất hiện trong Swagger?
