# Quy tắc tổ chức thư mục và file

## [!] Cấu trúc chuẩn cho mỗi project

### Presentation.SystemManagement.API

```
Presentation.SystemManagement.API/
├── Controllers/            # API Controllers
│   └── {Name}Controller.cs
├── Helpers/                # Helper classes (e.g. PaginationFilterHelper)
├── Models/                 # API-specific models (configuration, request models)
├── Properties/
│   └── launchSettings.json
├── Resources/              # Localization .resx files
│   ├── {ControllerName}.en.resx
│   └── {ControllerName}.vi.resx
├── wwwroot/                # Static files (if needed)
├── appsettings.json
├── appsettings.{Env}.json
├── Program.cs
└── scaffold.ps1            # Optional scaffolding script
```

### Presentation.Extensions

```
Presentation.Extensions/
├── AutofacDependencies/    # Autofac modules
│   ├── EFModule.cs
│   ├── DbContextModule.cs
│   ├── RepositoryModule.cs
│   └── ServicesModule.cs
├── AutoMapper/             # AutoMapper profiles & resolvers
│   ├── AutoMapperConfiguration.cs
│   └── Resolvers/
│       └── {Name}Resolver.cs
├── Exceptions/             # Custom exception classes
│   └── {Name}Exception.cs
├── Middlewares/             # Filters & middleware
│   ├── ApiExceptionFilterAttribute.cs
│   ├── ReturnResponseAttribute.cs
│   └── MiddlewareContext.cs
```

### Presentation.Services

```
Presentation.Services/
├── Interfaces/             # Service interfaces
│   └── I{Entity}Service.cs
├── Services/               # Service implementations
│   └── {Entity}Service.cs
├── IEntityServices.cs      # Base service interface
└── EntityServices.cs       # Base service implementation
```

### Presentation.Repository

```
Presentation.Repository/
├── Interfaces/             # Repository interfaces
│   └── I{Entity}Repository.cs
├── Repositories/           # Repository implementations
│   └── {Entity}Repository.cs
├── IRepository.cs          # Generic repository interface
├── Repository.cs           # Generic repository implementation
├── IUnitOfWork.cs          # UnitOfWork interface
├── UnitOfWork.cs           # UnitOfWork implementation
├── MasterContextRepository.cs
└── StudentContextRepository.cs
```

### Presentation.Context

```
Presentation.Context/
├── CoreDBModelContext/     # Main DB entities + DbContext
│   ├── EDuXDBContext.cs
│   ├── {Entity1}.cs
│   └── {Entity2}.cs
├── StudentDbContext/       # Student DB entities + DbContext
│   ├── EntityStudentDbContext.cs
│   └── {Entity}.cs
├── EntityCoreDbContext.cs  # Override DbContext with audit logic
├── UserActionLogInterceptor.cs
└── Migrations/             # EF Core migrations
```

### Presentation.Models

```
Presentation.Models/
├── Interfaces/
│   ├── BaseEntity.cs       # Base entity class + IBaseEntity interface
│   └── BaseVM.cs           # Base ViewModel class
├── Models/                 # Shared models
│   ├── ResultModel.cs      # API response models
│   └── {Name}Model.cs
├── Configuration/          # Options pattern models
├── TranslationVM/          # Translation model
└── {Entity}VM/             # Domain-specific ViewModels
    ├── {Entity}VM.cs
    ├── {Entity}CreateVM.cs
    └── {Entity}ViewVM.cs
```

### Presentation.Common

```
Presentation.Common/
├── Attributes/
│   ├── SwaggerExclude.cs
│   └── DefaultValueSchemaFilter.cs
├── Helper/
│   └── ExportFile/
│       ├── FileNameHelper.cs
│       └── MimeTypes.cs
├── Interfaces/
│   └── ITreeNode.cs
├── SwaggerFilter/
│   └── SwaggerExcludePropertySchemaFilter.cs
├── Constant.cs             # CommonConstant + Enums
```

## [!] Entity file location

**Entity classes** (database models) đặt trong `Presentation.Context/{ContextName}/`:

```csharp
// Presentation.Context/CoreDBModelContext/ACC_TrainingPlan.cs
namespace Presentation.Context.CoreDBModelContext
{
    [Table("ACC_TrainingPlan")]
    public class ACC_TrainingPlan : BaseEntity { }
}
```

**ViewModel/DTO classes** đặt trong `Presentation.Models/{Domain}/`:

```csharp
// Presentation.Models/TrainingPlan/AccTrainingPlanViewVM.cs
namespace Presentation.Models.TrainingPlan
{
    public class AccTrainingPlanViewVM : BaseVM { }
}
```

## [!] File naming rules

| Loại | Quy tắc | Ví dụ |
|------|---------|-------|
| Controller | `{Name}Controller.cs` | `AccTrainingPlanController.cs` |
| Service Interface | `I{Name}Service.cs` | `IAccTrainingPlanService.cs` |
| Service Implementation | `{Name}Service.cs` | `AccTrainingPlanService.cs` |
| Repository Interface | `I{Name}Repository.cs` | `IAccTrainingPlanRepository.cs` |
| Repository Implementation | `{Name}Repository.cs` | `AccTrainingPlanRepository.cs` |
| Entity | `{Prefix}_{Name}.cs` | `ACC_TrainingPlan.cs` |
| ViewModel | `{Name}VM.cs` | `AccTrainingPlanVM.cs` |
| Create DTO | `{Name}Create.cs` hoặc `{Name}CreateVM.cs` | `AccTrainingPlanCreate.cs` |
| View DTO | `{Name}ViewVM.cs` | `AccTrainingPlanViewVM.cs` |
| Resource | `{ControllerName}.{culture}.resx` | `AccTrainingPlanController.vi.resx` |
| Autofac Module | `{Name}Module.cs` | `EFModule.cs`, `RepositoryModule.cs` |
| Exception | `{Name}Exception.cs` | `NotFoundException.cs` |
| Attribute | `{Name}Attribute.cs` | `SwaggerExcludeAttribute.cs` |
| Configuration | `{Name}Settings.cs` hoặc `{Name}Configuration.cs` | `ConnectionConfiguration.cs` |
