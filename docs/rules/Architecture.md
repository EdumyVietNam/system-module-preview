# Kiến trúc tổng thể (Architecture)

## [!] Solution Structure

SystemManagementModule sử dụng **Clean Architecture** với các tầng riêng biệt theo project.

```
SystemManagementModule.sln
├── Presentation.SystemManagement.API         (Web API entry point)
├── Presentation.Extensions                 (Middleware, DI, AutoMapper)  
├── Presentation.Services                   (Business logic layer)
├── Presentation.Repository                 (Data access, UnitOfWork)
├── Presentation.Context                    (DbContext, EF Core models)
├── Presentation.Models                     (DTOs, ViewModels, Entities)
├── Presentation.Common                     (Constants, Helpers, Attributes)
└── CommonLibrary                           (Shared DLLs)
```

## [!] Layer Architecture

```
┌─────────────────────────────────────────────────────────┐
│  Presentation.SystemManagement.API                        │
│  (Controllers, Program.cs, appsettings, Resources)      │
├─────────────────────────────────────────────────────────┤
│  Presentation.Extensions                                │
│  (AutofacModules, AutoMapper, Middlewares, Exceptions)  │
├─────────────────────────────────────────────────────────┤
│  Presentation.Services                                  │
│  (Service Interfaces + Implementations)                 │
├─────────────────────────────────────────────────────────┤
│  Presentation.Repository                                │
│  (IRepository<T>, Repository<T>, UnitOfWork)            │
├─────────────────────────────────────────────────────────┤
│  Presentation.Context                                   │
│  (DbContext, Entity type definitions)                   │
├─────────────────────────────────────────────────────────┤
│  Presentation.Models                                    │
│  (DTOs, ViewModels, Configuration models)               │
├─────────────────────────────────────────────────────────┤
│  Presentation.Common                                    │
│  (Constants, Attributes, Helpers, Interfaces)           │
└─────────────────────────────────────────────────────────┘
```

## [!] Dependency Direction

Rules:
- API → mọi layer (tham chiếu tất cả)
- Extensions → Context, Models, Repository, Services, Common
- Services → Repository, Models, Common
- Repository → Context, Models, Common
- Context → Common, Models
- Models → Common
- Common → (không phụ thuộc gì)

**TUYỆT ĐỐI KHÔNG**:
- Services không phụ thuộc API
- Repository không phụ thuộc Services
- Models không phụ thuộc Context, Repository, Services

## [!] Project Naming Convention

| Layer | Template | Ví dụ |
|-------|----------|-------|
| API | `Presentation.{Module}.Api` | `Presentation.SystemManagement.API` |
| Extensions | `Presentation.Extensions` | `Presentation.Extensions` |
| Services | `Presentation.Services` | `Presentation.Services` |
| Repository | `Presentation.Repository` | `Presentation.Repository` |
| Context | `Presentation.Context` | `Presentation.Context` |
| Models | `Presentation.Models` | `Presentation.Models` |
| Common | `Presentation.Common` | `Presentation.Common` |

## [!] Namespace Convention

```
Presentation.{Module}.Api.Controllers
Presentation.{Layer}.{Subfolder}
Ví dụ:
  Presentation.SystemManagement.API.Controllers
  Presentation.Extensions.AutofacDependencies
  Presentation.Extensions.Middlewares
  Presentation.Extensions.AutoMapper
  Presentation.Extensions.Exceptions
  Presentation.Services.Interfaces
  Presentation.Services.Services
  Presentation.Repository.Interfaces
  Presentation.Repository.Repositories
  Presentation.Context.CoreDBModelContext
  Presentation.Models.TrainingPlan
  Presentation.Models.CurriculumFramework
  Presentation.Common.Attributes
  Presentation.Common.Helper
  Presentation.Common.SwaggerFilter
```

## [*] Module Organization

Mỗi module nghiệp vụ là một solution riêng:
- `SystemManagementModule/` — module xác thực
- `TrainningProgramModule/` — module chương trình đào tạo
- Mỗi module có 7-8 projects theo mẫu trên

## [!] File-scoped vs Block-scoped Namespace

- **File mới**: Ưu tiên file-scoped `namespace X.Y.Z;`
- **File hiện tại**: Giữ nguyên phong cách (block-scoped với braces)

Tránh hỗn hợp trong cùng một project — thống nhất một phong cách.
