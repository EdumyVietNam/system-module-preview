# Hướng dẫn thay đổi Service / Business Logic

## Checklist bắt buộc

### 1. Đọc hiểu context
- [ ] Đọc service interface + implementation
- [ ] Đọc repository interface + implementation
- [ ] Đọc entity liên quan
- [ ] Đọc AutoMapper profile (nếu mapping)
- [ ] Đọc controller caller
- [ ] Đọc UnitOfWork pattern (nếu có)

### 2. Service Layer Rules
- **Business logic trong service/data layer** — không để trong controller
- Generic service (`EntityServices<T>`) cung cấp CRUD base
- Concrete service extends `EntityServices<T>` + implement interface
- Interface và implementation cùng assembly (Presentation.Services)

### 3. EntityServices<T> Base Methods (virtual)
```csharp
public virtual void Add(T entity)
public virtual void AddRange(IEnumerable<T> entities)
public virtual void Update(T entity)
public virtual void Delete(T entity)
public virtual T GetById(int id)
public virtual T Get(Expression<Func<T, bool>> where)
public virtual IEnumerable<T> GetMany(...)
public virtual IEnumerable<T> GetAll()
public virtual Task<bool> IsDuplicateCode(string code, int? id = null)
public virtual void SaveChanges()
```

### 4. Concrete Service Constructor Pattern
```csharp
public class UserService : EntityServices<ApplicationUser>, IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository repository, ILogger<UserService> logger)
        : base(repository)
    {
        _userRepository = repository;
        _logger = logger;
    }
}
```

### 5. Transaction & Unit of Work
- Hiện tại: `SaveChanges()` trực tiếp trên repository
- Tương lai: `IUnitOfWork.Commit()` pattern
- Nếu có multiple writes trong một action, cần wrap trong transaction
- Không bypass repository — luôn qua `IRepository<T>`

### 6. Soft Delete Convention
- Không xóa dữ liệu thực tế
- Set `entity.Status = GeneralStatus.Deleted`
- Query luôn filter `x.Status != GeneralStatus.Deleted` (hoặc dùng HasQueryFilter)

### 7. Error Handling
- Services throw exception cho controller xử lý
- Hoặc return Result pattern (tùy dự án)
- Log error trong service nếu cần thiết

### 8. Token Service Pattern
```csharp
public class TokenService : EntityServices<UserActionToken>, ItokenService
{
    public TokenService(IUserActionTokenRepository repository) : base(repository) { }
}
```

## Verification Checklist
- [ ] Interface và implementation signatures đồng bộ
- [ ] Pagination/filter logic không bị broken
- [ ] Soft-delete convention được tôn trọng
- [ ] Error handling matching controller expectations
- [ ] Không bypass repository pattern
- [ ] `dotnet build` thành công
