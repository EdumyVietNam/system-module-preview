# SystemManagementModule

Backend API quản trị hệ thống cho nền tảng EDUMY. Module cung cấp trung tâm điều khiển dành cho Admin, tập trung vào quản lý người dùng, phân quyền, phê duyệt giảng viên, quản lý danh mục, dashboard thống kê và nhật ký hoạt động.

## Nội dung chính

- API entry point: `Presentation.SystemManagement.API`
- Business services: `Presentation.Services`
- Repository/unit of work: `Presentation.Repository`
- EF Core DbContext và migrations: `Presentation.Context`
- Entity, DTO, ViewModel: `Presentation.Models`
- Helper dùng chung: `Presentation.Common`
- Thư viện dùng chung: `CommonLibrary`

> **Giai đoạn hiện tại:** Đang phát triển module.

## Yêu cầu môi trường

- .NET SDK 8.x
- PostgreSQL cho database
- Redis nếu chạy đầy đủ cache (tuỳ chọn)
- `dotnet-ef` khi cần tạo hoặc cập nhật migration

## Cấu hình

Ứng dụng đọc cấu hình theo thứ tự trong `Program.cs`:

1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. Environment variables

### Khởi tạo role và admin

Mỗi lần khởi động, API kiểm tra và bổ sung các role hệ thống còn thiếu, tài khoản admin theo email cấu hình và liên kết quyền `Admin`. Cấu hình trong `Presentation.SystemManagement.API/appsettings.json`:

```json
"BootstrapAdmin": {
  "Email": "admin@edumy.com",
  "Password": ""
}
```

Điền mật khẩu đáp ứng quy tắc ASP.NET Identity trước khi khởi động nếu tài khoản chưa tồn tại. Mật khẩu chỉ được sử dụng để tạo mới; tài khoản đã tồn tại giữ nguyên mật khẩu, thông tin và trạng thái. Nếu thiếu quyền `Admin`, API bổ sung quyền đó. Đổi email cấu hình sẽ chọn một tài khoản bootstrap khác, không đổi tên hoặc xóa tài khoản trước đó. Có thể ghi đè cấu hình bằng appsettings theo môi trường hoặc biến môi trường `BootstrapAdmin__Email`, `BootstrapAdmin__Password`.

Database phải có schema đã được áp dụng migration; API không tự chạy migration. Seeder dùng transaction và khóa PostgreSQL để phối hợp nhiều instance. Nếu cấu hình cần thiết thiếu/không hợp lệ hoặc quá trình seed thất bại, API dừng khởi động. Các migration và `HasData` cũ được giữ nguyên; nếu migration đã tạo admin cùng email, mật khẩu cấu hình không ghi đè mật khẩu tài khoản đó.

## Chạy local

Restore package:

```bash
dotnet restore
```

Build API:

```bash
dotnet build Presentation.SystemManagement.API/Presentation.SystemManagement.API.csproj
```

Run API:

```bash
dotnet run --project Presentation.SystemManagement.API/Presentation.SystemManagement.API.csproj
```

Swagger được bật trong pipeline hiện tại. Sau khi chạy, mở Swagger theo URL mà `dotnet run` in ra:

```text
https://localhost:<port>/swagger
```

## Kiến trúc ứng dụng

Dự án áp dụng **Clean Architecture** với 7 project:

```
Presentation.SystemManagement.API (Web API)
  |-- Presentation.Services (Business Logic)
  |     |-- Presentation.Repository (Data Access)
  |     |     |-- Presentation.Context (EF Core DbContext)
  |     |     |     |-- Presentation.Common
  |     |     |-- Presentation.Models
  |     |-- Presentation.Models
  |     |-- Presentation.Common
  |-- Presentation.Models
  |-- Presentation.Common

CommonLibrary (standalone, shared utilities)
```

### Công nghệ đã chọn

| Package                           | Version | Mục đích               |
| --------------------------------- | ------- | ---------------------- |
| ASP.NET Core                      | 8       | RESTful API            |
| Npgsql.EntityFrameworkCore.PostgreSQL | 8.0 | PostgreSQL EF Core provider |
| AutoMapper                        | 16.1.1  | Object mapping         |
| FluentValidation.AspNetCore       | 11.3.1  | Request validation     |
| Serilog.AspNetCore                | 10.0.0  | Structured logging     |
| Swashbuckle.AspNetCore            | 10.2.2  | Swagger/OpenAPI        |
| Microsoft.AspNetCore.Localization | 2.3.11  | Đa ngôn ngữ            |


## Quy ước phát triển

- Controller trả `Ok`, `Created`, `BadRequest`, `NotFound`, `NoContent`.
- Entity kế thừa base soft-delete.
- Khi thêm field entity/VM, cập nhật AutoMapper mapping liên quan.
- Khi thêm service/repository mới, đặt đúng project và interface.
- Giữ using ở đầu file C# theo convention hiện tại.

Migration đánh giá/bình luận: [Feedback migration](docs/feedback-migration.md).

Voucher detail authorization and isolated tests: [VoucherController](docs/controllers/VoucherController.md).

## AI RAG schema

Model, migration, runtime-role script and isolated test evidence: [AI RAG schema](docs/ai-rag-schema.md). The shared EDUMY database has not been migrated.
