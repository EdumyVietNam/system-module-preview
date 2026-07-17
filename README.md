# SystemManagementModule

Backend API quản trị hệ thống cho nền tảng EDUMY. Module cung cấp trung tâm điều khiển dành cho Admin, tập trung vào quản lý người dùng, phân quyền, phê duyệt giảng viên, quản lý danh mục, dashboard thống kê và nhật ký hoạt động. Dự án dùng .NET 8, ASP.NET Core Web API, EF Core, MySQL, AutoMapper, FluentValidation, Serilog và Swagger/OpenAPI.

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
- MySQL 8 cho database
- Redis nếu chạy đầy đủ cache (tuỳ chọn)
- `dotnet-ef` khi cần tạo hoặc cập nhật migration

## Cấu hình

Ứng dụng đọc cấu hình theo thứ tự trong `Program.cs`:

1. `appsettings.json`
2. `appsettings.{Environment}.json`
3. Environment variables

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

Swagger được bật trong pipeline hiện tại. Sau khi chạy, mở Swagger theo URL mà `dotnet run` in ra, thường là:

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
| Pomelo.EntityFrameworkCore.MySql  | 9.0.0   | MySQL EF Core provider |
| AutoMapper                        | 16.1.1  | Object mapping         |
| FluentValidation.AspNetCore       | 11.3.1  | Request validation     |
| Serilog.AspNetCore                | 10.0.0  | Structured logging     |
| Swashbuckle.AspNetCore            | 10.2.2  | Swagger/OpenAPI        |
| Microsoft.AspNetCore.Localization | 2.3.11  | Đa ngôn ngữ            |

## Chức năng dự kiến

Module sẽ triển khai các chức năng sau:

| Chức năng            | Mô tả                                                        |
| -------------------- | ------------------------------------------------------------ |
| Quản lý người dùng   | Xem, tìm kiếm, khóa/mở khóa tài khoản                        |
| Phê duyệt giảng viên | Workflow: Gửi yêu cầu → Xét duyệt → Approve/Reject kèm lý do |
| CRUD danh mục        | Tạo/sửa/xóa danh mục khóa học, tags                          |
| Admin Dashboard      | Biểu đồ tổng quan: số người dùng, khóa học, doanh thu        |
| Nhật ký hoạt động    | Audit log: ghi lại toàn bộ thao tác quan trọng               |
| Phân quyền RBAC      | Thiết lập quyền chi tiết cho từng vai trò                    |
| Cấu hình hệ thống    | API config, backup settings, tham số vận hành                |

### Workflow phê duyệt giảng viên

``` bash
Học viên               System                 Admin
  │                      │                      │
  │── Yêu cầu nâng cấp ──│                      │
  │   (kèm hồ sơ)        │── Thông báo ─────────│
  │                      │                      │
  │                      │◄── Duyệt/Từ chối ────│
  │                      │                      │
  │◄── Thông báo kết quả─│                      │
  │   (Approved/Rejected)│                      │
```

## Quy ước phát triển

- Controller trả `Ok`, `Created`, `BadRequest`, `NotFound`, `NoContent`.
- Entity kế thừa base soft-delete.
- Khi thêm field entity/VM, cập nhật AutoMapper mapping liên quan.
- Khi thêm service/repository mới, đặt đúng project và interface.
- Giữ using ở đầu file C# theo convention hiện tại.
