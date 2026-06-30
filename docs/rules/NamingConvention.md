# Naming Convention

## [!] PascalCase — Bắt buộc

| Thành phần | Ví dụ | Ghi chú |
|-----------|-------|---------|
| Project | `Presentation.SystemManagement.API` | Dấu `.` phân cách |
| Namespace | `Presentation.TrainningProgramModule.Api.Controllers` | Dấu `.` phân cách |
| Class | `AccTrainingPlanController` | |
| Interface | `IAccTrainingPlanService` | Tiền tố `I` |
| Record | `WeatherForecast` | |
| Method | `GetActives()`, `GetById()` | |
| Property | `FirstName`, `LastName` | |
| Enum | `GeneralEnum`, `GenderEnum` | |
| Attribute | `SwaggerExcludeAttribute` | Hậu tố `Attribute` (hoặc dùng short name `[SwaggerExclude]`) |
| Action | `GetActive`, `PaginationFilter`, `Create` | |
| Autofac Module | `EFModule`, `RepositoryModule` | |
| Middleware/Filter | `ApiExceptionFilterAttribute` | Hậu tố `Attribute` |
| Constant class | `CommonConstant` | |
| Enum values | `Active`, `InActive`, `Deleted` | |

## [!] camelCase — Bắt buộc

| Thành phần | Ví dụ | Ghi chú |
|-----------|-------|---------|
| Private field | `_logger`, `_repository`, `_unitOfWork` | Tiền tố `_` |
| Parameter | `logger`, `createVM`, `filter` | |
| Local variable | `entity`, `result`, `mapping` | |
| Method parameter | `AccTrainingPlanCreate createVM` | |

## [!] UPPER_CASE / PascalCase cho Enum values

```csharp
public enum GeneralEnum
{
    Deleted = -1,
    InActive = 0,
    Active = 1
}
```

## [*] snake_case

Chỉ dùng cho:
- Cột database: `created_at` nếu DB convention yêu cầu (trong Entity Framework dùng `[Column("column_name")]`)
- File .resx: `AccTrainingPlanController.vi.resx` (hỗn hợp)

## [*] kebab-case

- Không sử dụng trong code C#
- Dùng trong URL routes nếu cấu hình: `api/acc-training-plan` (ASP.NET tự động theo `[controller]`)

## [!] Quy tắc đặt tên cụ thể

### Entity Naming

```csharp
[Table("ACC_TrainingPlan")]
public class ACC_TrainingPlan : BaseEntity { }
```

- Tiền tố theo module: `ACC_` (Accounting), `CAT_` (Category), `CUR_` (Curriculum), `EDU_` (Education), `TMP_` (Temporary)
- Tên entity: PascalCase, số ít
- Table attribute với tên bảng trong DB

### ViewModel Naming

```csharp
// View model (read)
public class AccTrainingPlanViewVM : BaseVM { }

// Create/Update model
public class AccTrainingPlanCreate : BaseVM { }

// General VM
public class AccTrainingPlanVM : AccTrainingPlanCreate { }
```

- Hậu tố: `VM`, `ViewVM`, `Create`, `CreateVM`, `CreateRequestVM`
- Không hậu tố `DTO` — dùng `VM`

### Service Naming

```csharp
public interface IAccTrainingPlanService : IEntityServices<ACC_TrainingPlan> { }
public class AccTrainingPlanService : EntityServices<ACC_TrainingPlan>, IAccTrainingPlanService { }
```

- Interface: `I{Domain}{Entity}Service`
- Implementation: `{Domain}{Entity}Service`

### Repository Naming

```csharp
public interface IAccTrainingPlanRepository : IRepository<ACC_TrainingPlan> { }
public class AccTrainingPlanRepository : Repository<ACC_TrainingPlan>, IAccTrainingPlanRepository { }
```

### Controller Naming

```csharp
[Route("api/[controller]")]
public class AccTraningPlanController : ControllerBase { }
```

- Hậu tố `Controller`
- Route: `[controller]` tự động mapping từ tên class (bỏ `Controller` suffix)

### Resx Resource Naming

```
{ControllerName}.{culture}.resx
```

Ví dụ:
- `AccTrainingPlanController.en.resx`
- `AccTrainingPlanController.vi.resx`

Keys trong resx:
```
{ControllerName}_{Key}
```
Ví dụ: `AccTrainingPlan_Error`, `AccTrainingPlan_NotFound`, `AccTrainingPlan_Duplicate`
