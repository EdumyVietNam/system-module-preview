# AutoMapper

- [Giới thiệu](#giới-thiệu)
- [Mục đích](#mục-đích)
- [Kiến trúc hiện tại](#kiến-trúc-hiện-tại)
- [Thành phần chính](#thành-phần-chính)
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

AutoMapper được sử dụng để ánh xạ giữa Entity (Domain Model) và DTO/ViewModel. Dự án dùng **AutoMapper 16.1.1** với cấu hình assembly scanning — tất cả Profile classes được tự động phát hiện và đăng ký.

## Mục đích

- Giảm boilerplate code khi map giữa Entity và DTO.
- Tập trung mapping configuration tại một nơi (Profile classes).
- Tự động phát hiện mapping profiles qua assembly scanning.
- Dễ dàng kiểm tra tính hợp lệ của mapping configuration.

## Kiến trúc hiện tại

### Cấu trúc thư mục

```
Presentation.Extensions/
  AutoMapper/
    AutoMapperConfiguration.cs     # Profile class (dual-constructor)
    Resolvers/                      # Folder cho custom IValueResolver (empty)
```

### Namespace

| File | Namespace |
|------|-----------|
| `AutoMapperConfiguration.cs` | `Presentation.Extensions.AutoMapper` |
| Custom Resolvers | `Presentation.Extensions.AutoMapper.Resolvers` |

### Package

| Project | Package |
|---------|---------|
| `Presentation.Extensions` | `AutoMapper 16.1.1` |
| `Presentation.Services` | `AutoMapper 16.1.1` |
| `Presentation.Authentication.API` | `AutoMapper 16.1.1` |

## Thành phần chính

### AutoMapperConfiguration

Profile class duy nhất trong dự án, sử dụng dual-constructor pattern:

```csharp
namespace Presentation.Extensions.AutoMapper
{
    public class AutoMapperConfiguration : Profile
    {
        public AutoMapperConfiguration()
        : this("MyProfile")
        {
        }

        protected AutoMapperConfiguration(string profileName)
        : base(profileName)
        {
        }
    }
}
```

**Dual-constructor pattern:**
- Constructor parameterless gọi `this("MyProfile")` — tiện lợi khi đăng ký.
- Constructor protected nhận `profileName` — cho phép class kế thừa đặt tên Profile khác.

Hiện tại Profile **chưa có mapping nào** (`CreateMap<>()`). Đây là scaffolding — mapping sẽ được thêm khi phát triển business logic.

## Cách cấu hình

### 1. Đăng ký trong Program.cs

```csharp
#region AutoMapper Configuration

builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(AutoMapperConfiguration).Assembly);
});

#endregion AutoMapper Configuration
```

### 2. Cơ chế hoạt động

`AddAutoMapper` với `AddMaps`:
1. Lấy assembly chứa `AutoMapperConfiguration` (assembly của project `Presentation.Extensions`).
2. Quét toàn bộ assembly để tìm tất cả class kế thừa `Profile`.
3. Tự động đăng ký `IMapper` và `IConfigurationProvider` dưới dạng **singleton** trong DI container.
4. Khi có nhiều Profile, tất cả đều được merge vào một `MapperConfiguration` duy nhất.

### 3. Sử dụng trong Controller/Service

```csharp
public class SomeService
{
    private readonly IMapper _mapper;

    public SomeService(IMapper mapper) // Inject qua DI
    {
        _mapper = mapper;
    }

    public SomeDto GetData()
    {
        var entity = _repository.Get();
        return _mapper.Map<SomeDto>(entity);
    }
}
```

## Cách hoạt động

### Luồng đăng ký

```
AddAutoMapper(cfg.AddMaps(assembly))
  → Quét assembly tìm class kế thừa Profile
  → Tạo MapperConfiguration (merge tất cả Profile)
  → Đăng ký IMapper (singleton)
  → Đăng ký IConfigurationProvider (singleton)
```

### Luồng mapping

```
mapper.Map<Destination>(source)
  → Kiểm tra mapping configuration
  → Áp dụng CreateMap rules (ForMember, Ignore, ReverseMap, ...)
  → Tạo instance Destination
  → Map properties (cùng tên tự động, khác tên qua MapFrom)
  → Trả về Destination
```

## Cách mở rộng

### Thêm mapping mới

Trong `AutoMapperConfiguration.cs`:

```csharp
public class AutoMapperConfiguration : Profile
{
    protected AutoMapperConfiguration(string profileName)
    : base(profileName)
    {
        CreateMap<User, UserVm>().ReverseMap();
        CreateMap<CreateUserRequest, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => HashPassword(src.Password)));
    }
}
```

### Thêm Profile mới (multi-profile)

Tạo class riêng:

```csharp
namespace Presentation.Extensions.AutoMapper
{
    public class UserProfile : Profile
    {
        public UserProfile() : base("UserProfile")
        {
            CreateMap<User, UserVm>();
            CreateMap<CreateUserRequest, User>();
        }
    }
}
```

Profile này sẽ tự động được phát hiện qua `AddMaps` vì nằm trong cùng assembly.

### Thêm Custom Value Resolver

1. Tạo file trong `AutoMapper/Resolvers/`:

```csharp
namespace Presentation.Extensions.AutoMapper.Resolvers
{
    public class UserFullNameResolver : IValueResolver<User, UserVm, string>
    {
        public string Resolve(User source, UserVm destination, string destMember, ResolutionContext context)
        {
            return $"{source.FirstName} {source.LastName}";
        }
    }
}
```

2. Sử dụng trong Profile:

```csharp
CreateMap<User, UserVm>()
    .ForMember(dest => dest.FullName, opt => opt.MapFrom<UserFullNameResolver>());
```

## Quy tắc đang áp dụng

- **Single Profile** — Hiện tại dùng 1 Profile class duy nhất (`AutoMapperConfiguration`).
- **Dual-constructor** — Profile class dùng pattern hai constructor (parameterless + protected).
- **Assembly scanning** — Dùng `AddMaps(assembly)` thay vì `AddProfile<T>()` để tự động phát hiện Profile.
- **Namespace** — Profile trong `Presentation.Extensions.AutoMapper`, Resolver trong `Presentation.Extensions.AutoMapper.Resolvers`.
- **Không dùng ProjectTo** — Mapping thực hiện in-memory, không dùng `IQueryable.ProjectTo()`.

## Best Practices

1. **Luôn dùng `ReverseMap()` cho mapping hai chiều đơn giản** — Tránh khai báo `CreateMap` hai lần.
2. **Ignore Id field trên CreateVM → Entity** — Khi tạo mới, Id do database sinh:
   ```csharp
   .ForMember(dest => dest.Id, opt => opt.Ignore())
   ```
3. **Sử dụng `ForMember` cho property khác tên** — AutoMapper tự động map property cùng tên.
4. **Test mapping configuration** — Dùng `MapperConfiguration.AssertConfigurationIsValid()` trong unit test.
5. **Ưu tiên Profile riêng cho từng domain** — Khi có nhiều mapping, tách thành nhiều Profile để dễ quản lý.
6. **Không dùng AutoMapper cho mapping phức tạp** — Nếu cần nhiều logic, dùng manual mapping hoặc custom resolver.

## Những điểm cần lưu ý

- Profile hiện tại **hoàn toàn trống** — chưa có `CreateMap<>()` nào. Đây là scaffolding.
- Khi thêm mapping đầu tiên, cần đảm bảo không vi phạm quy tắc Ignore cho Id.
- AutoMapper 16.x khác với 14.x ở một số API — kiểm tra tài liệu nếu gặp lỗi.
- Assembly scanning chỉ quét assembly của `Presentation.Extensions` — Profile ở project khác sẽ không được phát hiện.
- Không có unit test cho mapping configuration hiện tại.

## Các lỗi thường gặp

| Lỗi | Nguyên nhân | Giải pháp |
|-----|-------------|-----------|
| `AutoMapperMappingException` | Không có `CreateMap` cho cặp type | Thêm mapping hoặc dùng `ReverseMap()` |
| `Missing type map configuration` | Chưa đăng ký mapping | Kiểm tra `CreateMap<>()` trong Profile |
| `Ignoring member ... because of property name mismatch` | Property name khác nhau | Dùng `ForMember(dest => ..., opt => opt.MapFrom(src => ...))` |
| `Sequence contains no elements` | Không tìm thấy Profile | Kiểm tra assembly scanning hoạt động |

## Checklist cho lập trình viên

- [ ] Khi thêm Entity/DTO mới, đã thêm `CreateMap<>()` trong Profile?
- [ ] Đã dùng `ReverseMap()` cho mapping hai chiều?
- [ ] Đã `Ignore` Id trên CreateVM → Entity?
- [ ] Nếu custom mapping phức tạp, đã tách thành Resolver?
- [ ] Đã kiểm tra mapping với `AssertConfigurationIsValid()`?
- [ ] Profile có nằm trong assembly được scan không?
- [ ] Nếu tách Profile riêng, có được tự động phát hiện qua `AddMaps` không?
