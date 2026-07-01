# Dependency Injection

- [Giới thiệu](#giới-thiệu)
- [Mục đích](#mục-đích)
- [Kiến trúc hiện tại](#kiến-trúc-hiện-tại)
- [Thành phần chính](#thành-phần-chính)
- [Cách cấu hình](#cách-cấu-hình)
- [Autofac Modules](#autofac-modules)
- [Luồng đăng ký](#luồng-đăng-ký)
- [Cách mở rộng](#cách-mở-rộng)
- [Quy tắc đang áp dụng](#quy-tắc-đang-áp-dụng)
- [Best Practices](#best-practices)
- [Những điểm cần lưu ý](#những-điểm-cần-lưu-ý)
- [Các lỗi thường gặp](#các-lỗi-thường-gặp)
- [Checklist cho lập trình viên](#checklist-cho-lập-trình-viên)

---

## Giới thiệu

Dự án sử dụng **Autofac** làm DI container thay thế cho built-in container của ASP.NET Core. Autofac cung cấp các tính năng nâng cao như assembly scanning, module-based registration, và interceptors. Built-in container (`IServiceCollection`) vẫn được dùng cho các service mặc định (Controllers, Swagger, AutoMapper, v.v.).

## Mục đích

- Tổ chức service registration theo module (theo layer/tính năng).
- Tự động đăng ký services/repositories qua assembly scanning.
- Quản lý lifetime scoped một cách nhất quán.
- Tách biệt configuration code khỏi Program.cs.

## Kiến trúc hiện tại

### Cấu trúc thư mục

```
Presentation.Extensions/
  AutofacDependencies/
    EFModule.cs                # HttpContextAccessor, MemoryCache
    DbContextModule.cs         # DbContext (Presentation.Context)
    RepositoryModule.cs        # Repository (Presentation.Repository)
    ServicesModule.cs          # Services (Presentation.Services)
```

### Dual DI Container

Dự án dùng **hai container** phối hợp:

```mermaid
graph TD
    A[Program.cs] --> B[IServiceCollection]
    A --> C[Autofac ContainerBuilder]
    B --> D[Controllers, Swagger, AutoMapper, Middleware, Serilog]
    C --> E[EFModule]
    C --> F[DbContextModule]
    C --> G[RepositoryModule]
    C --> H[ServicesModule]
    E --> I[HttpContextAccessor, MemoryCache]
    F --> J[Assembly: Presentation.Context → InstancePerLifetimeScope]
    G --> K[Assembly: Presentation.Repository → InstancePerLifetimeScope]
    H --> L[Assembly: Presentation.Services → InstancePerLifetimeScope]
```

### Package

| Project | Package |
|---------|---------|
| `Presentation.Extensions` | `Autofac 8.3.0` |
| `Presentation.Extensions` | `Autofac.Extensions.DependencyInjection 10.0.0` |

## Thành phần chính

### Host configuration

Trong `Program.cs`:

```csharp
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(build =>
{
    build.RegisterModule(new EFModule());
    build.RegisterModule(new DbContextModule());
    build.RegisterModule(new RepositoryModule());
    build.RegisterModule(new ServicesModule());
});
```

- `UseServiceProviderFactory` — Thay thế built-in container bằng Autofac.
- `ConfigureContainer` — Cấu hình Autofac modules.
- Autofac wrap `IServiceCollection` registrations, giữ cả hai hoạt động.

## Autofac Modules

### EFModule

```csharp
public class EFModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<HttpContextAccessor>()
            .As<IHttpContextAccessor>()
            .InstancePerLifetimeScope();

        builder.RegisterType<MemoryCache>()
            .As<IMemoryCache>()
            .SingleInstance();
    }
}
```

**Registrations:**
| Type | Interface | Lifetime |
|------|-----------|----------|
| `HttpContextAccessor` | `IHttpContextAccessor` | InstancePerLifetimeScope |
| `MemoryCache` | `IMemoryCache` | SingleInstance |

### DbContextModule

```csharp
public class DbContextModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Context"))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
    }
}
```

- Quét toàn bộ assembly `Presentation.Context`.
- Đăng ký tất cả class public implement interface (`AsImplementedInterfaces`).
- Lifetime: InstancePerLifetimeScope (tương đương Scoped).

### RepositoryModule

```csharp
public class RepositoryModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Repository"))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
    }
}
```

- Quét assembly `Presentation.Repository`.
- Tương tự DbContextModule.

### ServicesModule

```csharp
public class ServicesModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Services"))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
    }
}
```

- Quét assembly `Presentation.Services`.
- Tương tự các module trên.

## Luồng đăng ký

### Tổng quan

Quy trình đăng ký service khi khởi động:

```
Program.cs
  │
  ├─ IServiceCollection registrations
  │   ├─ AddControllers (global filters)
  │   ├─ AddEndpointsApiExplorer + AddSwaggerGen
  │   ├─ AddMemoryCache + AddHttpContextAccessor
  │   ├─ AddAutoMapper (assembly scanning)
  │   └─ AddLocalization
  │
  └─ Autofac registrations (sau IServiceCollection)
      ├─ EFModule
      ├─ DbContextModule
      ├─ RepositoryModule
      └─ ServicesModule
```

Autofac đọc tất cả registrations từ `IServiceCollection` trước, sau đó áp dụng các module.

### Thứ tự thực thi

1. `IServiceCollection` services được đăng ký.
2. `UseAutofacServiceProviderFactory` tạo `AutofacServiceProvider`.
3. `ConfigureContainer` gọi các module.
4. Autofac kết hợp cả IServiceCollection và ContainerBuilder registrations.
5. Khi resolve service, Autofac ưu tiên registrations từ `ContainerBuilder`.

## Cách mở rộng

### Thêm Module mới

```csharp
public class NewFeatureModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<NewService>()
            .As<INewService>()
            .InstancePerLifetimeScope();
    }
}
```

Đăng ký trong `ConfigureContainer`:

```csharp
builder.Host.ConfigureContainer<ContainerBuilder>(build =>
{
    build.RegisterModule(new EFModule());
    build.RegisterModule(new DbContextModule());
    build.RegisterModule(new RepositoryModule());
    build.RegisterModule(new ServicesModule());
    build.RegisterModule(new NewFeatureModule());
});
```

### Đăng ký service cụ thể thay vì assembly scanning

```csharp
builder.RegisterType<ConcreteService>()
    .As<IServiceInterface>()
    .InstancePerLifetimeScope();
```

### Chọn Lifetime

| Autofac | ASP.NET Core | Khi nào dùng |
|---------|-------------|--------------|
| `InstancePerDependency` | Transient | Service nhẹ, không shared state |
| `InstancePerLifetimeScope` | Scoped | Service trong cùng request |
| `SingleInstance` | Singleton | Service dùng chung toàn app |

## Quy tắc đang áp dụng

- **Module per layer** — Mỗi lớp (Context, Repository, Services) có một module riêng.
- **Assembly scanning** — Dùng `RegisterAssemblyTypes` để tự động đăng ký.
- **InstancePerLifetimeScope** — Lifetime mặc định cho tất cả service (tương đương Scoped).
- **Đăng ký manual cho service cụ thể** — HttpContextAccessor, MemoryCache đăng ký thủ công.
- **IServiceCollection vẫn được dùng** — Cho các service framework (Controllers, Swagger, AutoMapper).

## Best Practices

1. **Dùng Module cho mỗi layer/tính năng** — Giúp dễ quản lý và tái sử dụng.
2. **Ưu tiên assembly scanning** — Giảm boilerplate code, service tự động được đăng ký khi implement interface.
3. **Tránh service locator pattern** — Không dùng `IServiceProvider.GetService()` trong business logic.
4. **Interface segregation** — Interface nhỏ, focused; implement nhiều interface nếu cần.
5. **Override bằng concrete registration** — Dùng `builder.RegisterType<T>()` nếu cần thay thế implementation mặc định từ scanning.
6. **Kiểm tra circular dependency** — Autofac phát hiện circular dependency ở runtime.

## Những điểm cần lưu ý

- Các assembly được load bằng `Assembly.Load("AssemblyName")` — cần đảm bảo assembly name khớp với tên project.
- `AsImplementedInterfaces()` đăng ký class theo tất cả interface nó implement — nếu class implement nhiều interface, tất cả đều được đăng ký.
- InstancePerLifetimeScope là scoped — instances dùng chung trong một request.
- EFModule đăng ký `MemoryCache` thủ công dù `AddMemoryCache()` đã được gọi trong `IServiceCollection` — tạo hai registration. Cần kiểm tra xem có conflict không.
- Hiện tại chưa có đối tượng thực tế trong Context/Repository/Services — chỉ có Class1 placeholder.

## Các lỗi thường gặp

| Lỗi | Nguyên nhân | Giải pháp |
|-----|-------------|-----------|
| `DependencyResolutionException: No service for type` | Service chưa đăng ký | Kiểm tra module và interface |
| `CircularDependencyDetectedException` | Vòng lặp dependency | Tách interface, dùng factory pattern |
| `Assembly.Load không tìm thấy assembly` | Tên assembly sai | Kiểm tra tên project trong solution |
| Service không resolve được dù đã đăng ký | Lifetime không phù hợp | Kiểm tra InstancePerLifetimeScope vs SingleInstance |

## Checklist cho lập trình viên

- [ ] Service mới có interface riêng?
- [ ] Interface nằm cùng project với implementation?
- [ ] Assembly scanning sẽ phát hiện service này?
- [ ] Nếu không, đã đăng ký thủ công trong module phù hợp?
- [ ] Lifetime đã chọn đúng (Scoped/Singleton/Transient)?
- [ ] Module mới đã được thêm vào `ConfigureContainer`?
- [ ] Đã kiểm tra circular dependency?
