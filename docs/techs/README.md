# Technical Documentation — SystemManagementModule

## Giới thiệu

Đây là bộ tài liệu kỹ thuật cho `SystemManagementModule` — module quản trị hệ thống của nền tảng EDUMY. Tài liệu phản ánh **đúng trạng thái hiện tại** của dự án, giải thích kiến trúc, cách hoạt động, cách mở rộng và các quy tắc đang áp dụng.

Dự án được xây dựng trên nền tảng **.NET 8**, **ASP.NET Core Web API**, áp dụng **Clean Architecture** với 7 project riêng biệt.

## Danh sách tài liệu

| # | Tài liệu | Mô tả |
|---|----------|-------|
| 1 | [Swagger.md](./Swagger.md) | Cấu hình Swagger/OpenAPI, Security Definition, JWT, Schema Filter, XML Documentation |
| 2 | [Middleware.md](./Middleware.md) | Middleware Pipeline, Exception Handling, Authentication/Authorization, Localization, thứ tự Pipeline |
| 3 | [AutoMapper.md](./AutoMapper.md) | Object Mapping, Profile Registration, Assembly Scanning, Dependency Injection, Custom Resolver |
| 4 | [DependencyInjection.md](./DependencyInjection.md) | Service Registration, Autofac Modules, Lifetime, Assembly Scanning, DI Structure |
| 5 | [Localization.md](./Localization.md) | Đa ngôn ngữ, Resource Files, RequestLocalization, Supported Cultures, IStringLocalizer |
| 6 | [ControllerAndApiConfiguration.md](./ControllerAndApiConfiguration.md) | Controller Registration, Filters, Routing, Response Convention, Validation |
| 7 | [JobProcessing.md](./job-processing.md) | Job processing pipeline, IJobHandler&lt;T&gt;, Publisher-Consumer đa luồng, EmailJobHandler |

## Thứ tự đọc khuyến nghị

Để hiểu dự án một cách có hệ thống, nên đọc theo thứ tự:

1. **DependencyInjection.md** — Hiểu cách các thành phần được đăng ký và kết nối với nhau.
2. **Middleware.md** — Nắm Pipeline xử lý request, cách Exception được bắt và Response được định dạng.
3. **ControllerAndApiConfiguration.md** — Cách Controller hoạt động trong Pipeline, Filter, Routing.
4. **AutoMapper.md** — Cách ánh xạ giữa Entity và DTO.
5. **Swagger.md** — Cấu hình tài liệu API và bảo mật.
6. **Localization.md** — Cách hỗ trợ đa ngôn ngữ.
7. **JobProcessing.md** — Cách dùng Job Pipeline xử lý tác vụ bất đồng bộ (email, sync...).

## Kiến trúc tổng quan

```
Request
  │
  ▼
Swagger Middleware (Development only)
  │
  ▼
Request Localization Middleware
  │
  ▼
Authentication Middleware
  │
  ▼
Authorization Middleware
  │
  ▼
Controller Dispatch
  ├── ApiExceptionFilterAttribute (Exception → ProblemDetails → ResultModel)
  └── ReturnResponseAttribute (ObjectResult → ResultModel)
```

Mọi response từ API đều được chuẩn hóa về định dạng `ResultModel`:

```json
{
  "success": true,
  "error": "",
  "data": {}
}
```

## Cấu trúc thư mục

```
SystemManagementModule/
├── Presentation.SystemManagement.API/   # Web API entry point
│   ├── Controllers/
│   ├── Resources/                       # .resx localization files
│   └── Program.cs
├── Presentation.Common/                 # Shared helpers, constants
├── Presentation.Context/                # EF Core DbContext, entities
├── Presentation.Extensions/             # Cross-cutting: DI, AutoMapper, Middleware
│   ├── AutofacDependencies/
│   ├── AutoMapper/
│   │   └── Resolvers/                   # Custom IValueResolver (empty)
│   ├── Exceptions/                      # Custom exception classes
│   └── Middlewares/                     # Filters & response helpers
├── Presentation.Models/                # DTOs, ViewModels, ResultModel
│   └── Models/
├── Presentation.Repository/            # Data access layer (Repository pattern)
└── Presentation.Services/              # Business logic layer
```
