# Dependency Injection Standards

## [!] DI Container

SystemManagementModule sử dụng **Autofac** làm DI container, thay thế default ASP.NET Core DI.

```csharp
// Program.cs — bắt buộc
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(build =>
{
    build.RegisterModule(new EFModule());
    build.RegisterModule(new DbContextModule());
    build.RegisterModule(new RepositoryModule());
    build.RegisterModule(new ServicesModule());
});
```

## [!] Autofac Module Structure

Có 4 Autofac modules, mỗi module chịu trách nhiệm một tầng:

### EFModule

```csharp
public class EFModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        // Đăng ký DbContext cụ thể
        builder.RegisterType(typeof(EDuXDBContext))
            .As(typeof(EDuXDBContext))
            .InstancePerLifetimeScope();

        builder.RegisterType(typeof(EntityStudentDbContext))
            .As(typeof(EntityStudentDbContext))
            .InstancePerLifetimeScope();

        builder.RegisterType(typeof(EntityEDuXDBContext))
            .As(typeof(DbContext))
            .InstancePerLifetimeScope();

        // UnitOfWork
        builder.RegisterType(typeof(UnitOfWork))
            .As(typeof(IUnitOfWork))
            .InstancePerLifetimeScope();

        // Infrastructure services
        builder.RegisterType(typeof(SecurityContextAccessor))
            .As(typeof(ISecurityContextAccessor))
            .InstancePerLifetimeScope();

        builder.RegisterType(typeof(CacheMemoryManager))
            .As(typeof(ICacheMemoryManager))
            .InstancePerLifetimeScope();

        // Generic repository
        builder.RegisterGeneric(typeof(MasterContextRepository<>))
            .As(typeof(IRepository<>))
            .InstancePerLifetimeScope();
    }
}
```

### DbContextModule

```csharp
public class DbContextModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        // [!] Convetion-based registration — auto-wire all types in assembly
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Context"))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
    }
}
```

### RepositoryModule

```csharp
public class RepositoryModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        // [!] Auto-register tất cả Repository trong Presentation.Repository
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Repository"))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
    }
}
```

### ServicesModule

```csharp
public class ServicesModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        // [!] Auto-register tất cả Service trong Presentation.Services
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Services"))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
    }
}
```

## [!] Lifetime Rules

| Service Type | Lifetime | Ghi chú |
|-------------|----------|---------|
| DbContext | `InstancePerLifetimeScope()` | = Scoped per request |
| Repository | `InstancePerLifetimeScope()` | Scoped |
| Service | `InstancePerLifetimeScope()` | Scoped |
| UnitOfWork | `InstancePerLifetimeScope()` | Scoped |
| SecurityContextAccessor | `InstancePerLifetimeScope()` | Scoped |
| CacheMemoryManager | `InstancePerLifetimeScope()` | Scoped |
| IMemoryCache | `SingleInstance()` | Singleton |

## [!] Registration Convention

**Convention-based batch registration** là pattern chính:

```csharp
builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Repository"))
    .AsImplementedInterfaces()
    .InstancePerLifetimeScope();
```

Quy tắc:
- **Mọi class trong assembly** implement interface → tự động đăng ký
- Interface và implementation cùng assembly
- Tên interface = `I` + tên implementation (ví dụ: `I{Name}Service` ↔ `{Name}Service`)
- Không cần đăng ký từng service riêng lẻ

## [!] Service Registration Convention (Interface → Implementation)

```csharp
// Interface: Presentation.Services.Interfaces
// Implementation: Presentation.Services.Services

// Convention:
// I{Entity}Service → {Entity}Service
// IAccTrainingPlanService → AccTrainingPlanService
```

## [!] Repository Registration Convention

```csharp
// Interface: Presentation.Repository.Interfaces
// Implementation: Presentation.Repository.Repositories

// Convention:
// I{Entity}Repository → {Entity}Repository
// IAccTrainingPlanRepository → AccTrainingPlanRepository
```

## [!] IServiceCollection Registration

Các service built-in vẫn đăng ký qua `IServiceCollection`:

```csharp
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<AutoMapperConfiguration>());
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
```

## [*] Module Registration Order

```
1. EFModule        — DbContext, UnitOfWork, generic repository, infrastructure
2. DbContextModule — Additional context services
3. RepositoryModule — Repository implementations
4. ServicesModule   — Service implementations
```
