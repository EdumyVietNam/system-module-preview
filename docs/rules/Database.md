# Database Standards

## [!] DbContext

DbContext đặt trong `Presentation.Context`:

```csharp
namespace Presentation.Context.CoreDBModelContext
{
    public partial class EDuXDBContext : DbContext
    {
        public EDuXDBContext() { }
        public EDuXDBContext(DbContextOptions<EDuXDBContext> options) : base(options) { }

        // DbSet properties
        public virtual DbSet<CAT_Branch> CAT_Branches { get; set; }
        public virtual DbSet<ACC_TrainingPlan> ACC_TrainingPlans { get; set; }
        // ...

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Fluent API configurations
            modelBuilder.Entity<CUR_CurriculumFramework>()
                .HasOne(c => c.Profession)
                .WithMany()
                .HasForeignKey(c => c.ProfessionId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
```

## [!] Entity DbContext Registration

```csharp
// Program.cs
builder.Services.AddDbContext<EDuXDBContext>(
    (serviceProvider, options) =>
    {
        options.UseNpgsql(
            builder.Configuration.GetConnectionString("DbConnection"),
            providerOptions => providerOptions.EnableRetryOnFailure(
                5, TimeSpan.FromSeconds(30), null));
    });
```

## [!] Connection String Configuration

```csharp
// appsettings.json
{
  "ConnectionStrings": {
    "DbConnection": "Host=...;Port=...;Database=...;Username=...;Password=...",
    "EduX_Student": "Host=...;Port=...;Database=...;Username=...;Password=..."
  }
}
```

## [!] Options Pattern Binding

```csharp
// Program.cs
builder.Services.Configure<ConnectionConfiguration>(
    builder.Configuration.GetSection("ConnectionStrings"));

// Configuration model
public class ConnectionConfiguration
{
    public string DbConnection { get; set; }
    public string EduX_HRM { get; set; }
}
```

## [!] Audit Trail DbContext

`EntityEDuXDBContext` override `SaveChanges()` để tự động audit:

```csharp
public class EntityEDuXDBContext : EDuXDBContext
{
    public override int SaveChanges()
    {
        var modifiedEntries = ChangeTracker.Entries()
            .Where(x => x.Entity is BaseEntity &&
                (x.State == EntityState.Added || x.State == EntityState.Modified));

        foreach (var entry in modifiedEntries)
        {
            if (entry.Entity is IBaseEntity entity)
            {
                // Auto-set CreatedBy/LastModifiedBy từ HttpContext.User
                // Auto-set NameUnsign từ Name field (NonUnicode)
                // Auto-set CreatedAt/LastModifiedAt
            }
        }
        return base.SaveChanges();
    }
}
```

## [!] Entity Table Configuration

```csharp
// [!] Dùng DataAnnotations (Table, Column, ForeignKey)
[Table("ACC_TrainingPlan")]
public class ACC_TrainingPlan : BaseEntity
{
    [Column("Name", TypeName = "character varying(255)")]
    public string? Name { get; set; }

    [ForeignKey("AcademicCohortId")]
    public virtual CAT_AcademicCohort AcademicCohort { get; set; }
}
```

## [!] Relationship Convention

```csharp
// One-to-Many
public int? BranchId { get; set; }
[ForeignKey("BranchId")]
public virtual CAT_Branch Branch { get; set; }
public virtual ICollection<ACC_CourseBooking> CourseBookings { get; set; } = null!;

// Auto-manage delete behavior
.OnDelete(DeleteBehavior.SetNull); // Cho FK nullable
```

## [!] Multiple DbContexts

Hỗ trợ multiple DbContexts cho các database khác nhau:

```csharp
// Master DB
builder.Services.AddDbContext<EDuXDBContext>(options => ...);

// Student DB
builder.Services.AddDbContext<EntityStudentDbContext>(options => ...);

// Entity Core DB (có audit)
builder.Services.AddDbContext<EntityEDuXDBContext>(options => ...);
```

## [!] UserActionLogInterceptor (SaveChanges Interceptor)

```csharp
public class UserActionLogInterceptor : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        // Log mọi thay đổi (Create/Update/Delete) vào UserActionLog
    }
}
```

## [!] Migration

- Migrations lưu trong `Presentation.Context/Migrations/`
- Chạy migration: `dotnet ef migrations add {Name}`
