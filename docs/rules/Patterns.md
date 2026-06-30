# Design Patterns

Tổng hợp các design patterns được áp dụng trong dự án tham chiếu.

## [!] Repository Pattern

```csharp
// Generic interface
public interface IRepository<T> where T : class
{
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    T GetById(int id);
    IEnumerable<T> GetAll(...);
    IEnumerable<T> GetMany(Expression<Func<T, bool>> where, ...);
    Pagination<T> GetPagination(...);
    Task<Pagination<T>> GetPagingFilter(PaginationFilter filter);
    // ...
}

// Generic implementation
public class Repository<T> : IRepository<T> where T : class
{
    protected DbContext _dataContext;
    protected readonly DbSet<T> _dbSet;
    // ...
}
```

## [!] Unit of Work Pattern

```csharp
public interface IUnitOfWork
{
    void Commit();
    void CommitAsync();
    void ExecuteInTransaction(Action action);
    EntityStudentDbContext StudentDbContext { get; }
}

public sealed class UnitOfWork : IUnitOfWork, IDisposable
{
    public DbContext MasterDbContext { get; }
    public EntityStudentDbContext StudentDbContext { get; }

    public void Commit()
    {
        MasterDbContext.SaveChanges();
    }

    public void ExecuteInTransaction(Action action)
    {
        var strategy = MasterDbContext.Database.CreateExecutionStrategy();
        strategy.Execute(() =>
        {
            using var transaction = MasterDbContext.BeginTransaction();
            try
            {
                action();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        });
    }
}
```

## [!] Generic Service Pattern

```csharp
public interface IEntityServices<T> where T : class
{
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
    T GetById(int id);
    Pagination<T> GetPagination(...);
    Task<Pagination<T>> GetPagingFilter(PaginationFilter filter);
    Task<bool> IsDuplicateCode(string code, int? id = null);
    // ...
}

public class EntityServices<T> : IEntityServices<T> where T : class
{
    private readonly IRepository<T> _repository;
    protected readonly IUnitOfWork _unitOfWork;
    // ...
}
```

## [!] Autofac Module Pattern

```csharp
public class RepositoryModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        // Convention-based batch registration
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Repository"))
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
    }
}
```

## [!] Convention-based DI Registration

Tất cả service/repository được auto-register dựa trên convention:
- Interface trong assembly: `I{Name}Service`, `I{Name}Repository`
- Implementation cùng assembly: `{Name}Service`, `{Name}Repository`
- `AsImplementedInterfaces()` tự động map interface → implementation

## [!] Action Filter Pattern

```csharp
public class ReturnResponseAttribute : ResultFilterAttribute
{
    // Wraps responses in ResultModel envelope
    public override void OnResultExecuting(ResultExecutingContext context) { }
}
```

## [!] Exception Filter Pattern

```csharp
public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
{
    // Dictionary-based dispatch
    private readonly IDictionary<Type, Action<ExceptionContext>> _exceptionHandlers;
    // Maps exception types to handler methods
}
```

## [!] AutoMapper Profile Pattern

```csharp
// Single profile for all mappings
public class AutoMapperConfiguration : Profile
{
    public AutoMapperConfiguration()
    {
        // All CreateMap<>() calls
    }
}
```

## [+!] Options Pattern

```csharp
// Configuration binding
builder.Services.Configure<ConnectionConfiguration>(
    builder.Configuration.GetSection("ConnectionStrings"));

// Usage
public class ConnectionConfiguration
{
    public string DbConnection { get; set; }
}
```

## [+!] Soft Delete Pattern

```csharp
// Not physically deleting — using Status field
entity.Status = GeneralEnum.Deleted;    // Status = -1
_service.Update(entity);
_unitOfWork.Commit();

// All queries filter by status
x.Status == GeneralEnum.Active          // Status = 1
x.Status != GeneralEnum.Deleted         // Exclude deleted
```

## [+!] Multi-language Translation Pattern

```csharp
// Store translations as JSON
entity.TranslationJson = "{\"vi\":{...},\"en\":{...}}";

// Build from VM fields
CommonConstant.BuildTranslationModel(entity, viewModel);

// Render to VM fields
CommonConstant.RenderTranslateFields(item, language);
```

## [+!] Pagination/Filter Pattern

```csharp
// Request: Dictionary-based filter
new PaginationFilter
{
    PageIndex = 1,
    PageSize = 10,
    Condition = new Dictionary<string, object> { { "name", "giá trị" } },
    OrderBy = new Dictionary<string, string> { { "id", "asc" } }
};

// Response: Pagination<T>
new Pagination<T>(pageIndex, pageSize, totalRecords, records);
```

## [+!] Multiple DbContext Pattern

SystemManagementModule hỗ trợ nhiều database qua multiple DbContext:
- `EDuXDBContext` — Master database
- `EntityEDuXDBContext` — Master với audit tracking
- `EntityStudentDbContext` — Student database
