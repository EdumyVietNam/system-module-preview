# Development Guidelines — SystemManagementModule

> Bộ tài liệu quy chuẩn phát triển cho dự án SystemManagementModule.
> Áp dụng cho tất cả lập trình viên và AI Agent khi phát triển, sửa đổi hoặc mở rộng module này.

---

## Mục lục

| # | Tài liệu | Mô tả |
|---|----------|-------|
| 1 | [Architecture.md](./Architecture.md) | Kiến trúc tổng thể, solution structure, layer architecture |
| 2 | [FolderStructure.md](./FolderStructure.md) | Quy tắc tổ chức thư mục và file |
| 3 | [NamingConvention.md](./NamingConvention.md) | Quy tắc đặt tên toàn bộ thành phần |
| 4 | [CodingStandards.md](./CodingStandards.md) | Coding convention, coding style |
| 5 | [ControllerStandards.md](./ControllerStandards.md) | Quy chuẩn Controller, route, action, response |
| 6 | [DependencyInjection.md](./DependencyInjection.md) | Quy tắc DI, Autofac modules, lifetime |
| 7 | [EntityStandards.md](./EntityStandards.md) | Quy chuẩn Entity, BaseEntity, audit fields |
| 8 | [DtoStandards.md](./DtoStandards.md) | Quy chuẩn DTO, ViewModel, Request/Response, Pagination |
| 9 | [ExceptionHandling.md](./ExceptionHandling.md) | Xử lý exception, middleware, response format |
| 10 | [Validation.md](./Validation.md) | Quy chuẩn validation (FluentValidation, ModelState) |
| 11 | [Localization.md](./Localization.md) | Quy chuẩn đa ngôn ngữ, resource files |
| 12 | [Mapping.md](./Mapping.md) | Quy chuẩn AutoMapper, Profile, Resolver |
| 13 | [Database.md](./Database.md) | Quy chuẩn DbContext, entity configuration, migration |
| 14 | [Security.md](./Security.md) | Quy chuẩn JWT, authentication, authorization, policies |
| 15 | [Middleware.md](./Middleware.md) | Quy chuẩn middleware, filters, pipeline |
| 16 | [ApiResponse.md](./ApiResponse.md) | Chuẩn hóa response: success, error, pagination |
| 17 | [CommonLibrary.md](./CommonLibrary.md) | Quy tắc dùng chung: constants, helpers, attributes |
| 18 | [Patterns.md](./Patterns.md) | Design patterns: Repository, UoW, Generic Service, Filter, v.v. |

---

## Quy tắc ngầm (Implicit Rules)

### Thứ tự khai báo member trong class

1. Private fields (`_camelCase`)
2. Constructor (inject dependencies → assign to private fields)
3. Public methods (CRUD: Get → Post → Put → Delete)
4. Private helper methods
5. Regions (optional, for grouping)

### Thứ tự using

1. System namespaces
2. Third-party packages (AutoMapper, Autofac, Microsoft.*)
3. Internal project namespaces
4. External DLL references (GeneralCommon, GeneralExtensions)

### Quy tắc xử lý null

- Entity properties: `string` = `string.Empty`, nullable = `null`
- Guard clauses: `ArgumentNullException.ThrowIfNull()` or manual `if (x == null) throw`
- Navigation properties: `new List<T>()` or `new HashSet<T>()` — never null

### Quy tắc trả về kết quả controller

- Mọi action có `try-catch` bao bọc
- `try`: xử lý business logic → `return Ok(result)`
- `catch`: `_logger.LogError(ex, "...")` → `return StatusCode(500, localizer["..."].Value)`
- `ModelState.IsValid` check đầu action

### Quy tắc inject dependency

- Chỉ inject vào constructor, không dùng `[FromServices]`
- Interface → private field: `_camelCase`
- Tham số constructor: camelCase → gán vào `_field`

### Quy tắc đặt tên biến cục bộ

- camelCase
- Tên rõ nghĩa: `mapping`, `entity`, `result`, `filter`, `createVM`, `updateVM`

---

## Bắt buộc vs Khuyến nghị

- **Bắt buộc (Mandatory)**: Đánh dấu `[!]` — phải tuân thủ tuyệt đối.
- **Khuyến nghị (Recommended)**: Đánh dấu `[*]` — nên tuân thủ để đảm bảo consistency.

---

## Dự án tham chiếu

Các quy chuẩn trong tài liệu này được rút ra từ dự án tham chiếu:

```
/home/quangnhathung/HungQuang_WorkSpace/Edux/BE/trainningprogrammodule
```
