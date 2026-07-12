# Database Operations - Entity Framework Core

> **Module:** SystemManagementModule
> **Phiên bản:** 1.5.0
> **ORM:** Entity Framework Core 8.0 + MySQL (Pomelo 8.0.2)
> **Identity:** ASP.NET Core Identity + Identity.EntityFrameworkCore 8.0.11

---

## Mục lục

1. [Tổng quan](#1-tổng-quan)
2. [Cấu hình & Đăng ký DbContext](#2-cấu-hình--đăng-ký-dbcontext)
3. [Entity Models](#3-entity-models)
4. [Relationships & Mapping](#4-relationships--mapping)
5. [ApplicationDbContext](#5-applicationdbcontext)
6. [Migrations](#6-migrations)
7. [Repository Pattern](#7-repository-pattern)
8. [Generic Service Pattern](#8-generic-service-pattern)
9. [Soft Delete](#9-soft-delete)
10. [Audit Trail (SaveChanges)](#10-audit-trail-savechanges)
11. [AutoMapper & Projection](#11-automapper--projection)
12. [Dependency Injection](#12-dependency-injection)
13. [Thao tác CRUD cơ bản](#13-thao-tác-crud-cơ-bản)

---

## 1. Tổng quan

SystemManagementModule sử dụng **Entity Framework Core 8** với **MySQL** qua provider **Pomelo.EntityFrameworkCore.MySql 8.0.2**.

Kiến trúc database được chia làm 3 phần:

| Phần | Công nghệ | Số bảng | Mục đích |
|------|-----------|---------|----------|
| **Identity tables** | ASP.NET Core Identity | 7 | Quản lý user, role, login, claim, token |
| **Catalog tables (CAT_*)** | Entity Framework Core | 13 | Danh mục dùng chung cho toàn hệ thống |
| **Custom table** | Entity Framework Core | 1 | `UserActionTokens` — token cho refresh/verify/reset |

**Các project liên quan:**

| Project | Vai trò |
|---------|---------|
| `Presentation.Models` | Entity models, BaseEntity, interfaces |
| `Presentation.Context` | DbContext (`ApplicationDbContext`), Migrations, DTOs |
| `Presentation.Repository` | Generic Repository + Custom Repositories |
| `Presentation.Services` | Generic EntityServices + Business Services |
| `Presentation.Extensions` | Autofac modules đăng ký DI |

---

## 2. Cấu hình & Đăng ký DbContext

### 2.1 Connection String

File: `Presentation.SystemManagement.API/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DbConnection": "Server=db.nhathungdev.site;Port=3306;Database=lxctpfwi_edumy_master;User=...;Password=...;SslMode=none;"
  }
}
```

### 2.2 Đăng ký trong Program.cs

```csharp
var connectionString = builder.Configuration.GetConnectionString("DbConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});
```

`ServerVersion.AutoDetect(connectionString)` tự động phát hiện phiên bản MySQL từ connection string.

### 2.3 Đăng ký Identity

```csharp
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();
```

---

## 3. Entity Models

### 3.1 BaseEntity

File: `Presentation.Models/BaseEntity.cs`

```csharp
public class BaseEntity : IBaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [Column(TypeName = "varchar(50)")]
    public string Code { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "varchar(255)")]
    public string Name { get; set; } = string.Empty;

    [Column(TypeName = "longtext")]
    public string? Description { get; set; }

    [Column(TypeName = "tinyint(1)")]
    public bool IsDefault { get; set; } = false;

    public int SortOrder { get; set; } = 0;

    [Column(TypeName = "datetime(6)")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "varchar(255)")]
    public string? CreatedBy { get; set; } = "";

    public GeneralStatus Status { get; set; } = GeneralStatus.Active;
}
```

| Field | Type | Default | Ghi chú |
|-------|------|---------|---------|
| `Id` | `int` | Auto-increment | Khóa chính |
| `Code` | `string` | `""` | Mã duy nhất (có unique index) |
| `Name` | `string` | `""` | Tên danh mục |
| `Description` | `string?` | `null` | Mô tả |
| `IsDefault` | `bool` | `false` | Có phải giá trị mặc định không |
| `SortOrder` | `int` | `0` | Thứ tự sắp xếp |
| `CreatedAt` | `DateTime` | `DateTime.UtcNow` | Thời gian tạo |
| `CreatedBy` | `string?` | `""` | Người tạo |
| `Status` | `GeneralStatus` | `Active` | Soft delete enum |

### 3.2 ApplicationUser

File: `Presentation.Models/Models/ApplicationUser.cs`

Kế thừa từ `IdentityUser` — bảng `AspNetUsers`.

```csharp
[Index(nameof(GoogleId), IsUnique = true)]
[Index(nameof(CreatedAt))]
public class ApplicationUser : IdentityUser
{
    // Profile
    public string FullName { get; set; } = "Guest";
    public string? AvatarUrl { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public string? Address { get; set; }

    // Authentication
    public string? GoogleId { get; set; }
    public DateTime? LastLoginAt { get; set; }

    // Audit
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;

    // FK to Province (địa bàn hành chính)
    public int? ProvinceId { get; set; }
    public virtual CAT_Province? Province { get; set; }

    // FK to Occupation (ngành nghề)
    public int? OccupationId { get; set; }
    public virtual CAT_Occupation? Occupation { get; set; }

    // FK to Level (trình độ học vấn)
    public int? LevelId { get; set; }
    public virtual CAT_Level? Level { get; set; }

    // Navigation
    [InverseProperty("ApplicationUser")]
    public virtual ICollection<UserActionToken> ListUserActionToken { get; set; }
        = new List<UserActionToken>();
}
```

### 3.3 UserActionToken

File: `Presentation.Models/Models/UserActionToken.cs`

Kế thừa từ `BaseEntity` — bảng `UserActionTokens`.

```csharp
[Table("UserActionTokens")]
[Index(nameof(TokenHash), IsUnique = true)]
public class UserActionToken : BaseEntity
{
    public string ApplicationUserId { get; set; } = null!;
    public string TokenHash { get; set; } = null!;
    public string Email { get; set; } = null!;
    public TokenType Type { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }

    [ForeignKey(nameof(ApplicationUserId))]
    public virtual ApplicationUser ApplicationUser { get; set; } = null!;
}
```

### 3.4 Catalog Entities (CAT_*)

13 entity danh mục, tất cả đều kế thừa `BaseEntity`. Chia làm 2 loại:

#### Tree entities (có cấu trúc cây — self-referencing FK)

| Entity | Bảng | FK cha | Ghi chú |
|--------|------|--------|---------|
| `CAT_CourseCategory` | `CAT_CourseCategories` | `ParentId` | Phân loại khóa học (Công nghệ thông tin → Lập trình backend → .NET) |
| `CAT_DocumentCategory` | `CAT_DocumentCategories` | `ParentId` | Phân loại tài liệu |
| `CAT_ExamCategory` | `CAT_ExamCategories` | `ParentId` | Phân loại đề thi |
| `CAT_SubjectCategory` | `CAT_SubjectCategories` | `ParentId` | Phân loại môn học |
| `CAT_Province` | `CAT_Provinces` | `ParentId` | Địa bàn hành chính (Tỉnh → Huyện → Xã) |
| `CAT_Occupation` | `CAT_Occupations` | `ParentId` | Ngành nghề (cấp cha → cấp con) |

```csharp
// Ví dụ: CAT_CourseCategory
[Table("CAT_CourseCategories")]
public class CAT_CourseCategory : BaseEntity
{
    public int? ParentId { get; set; }

    [ForeignKey(nameof(ParentId))]
    public virtual CAT_CourseCategory? Parent { get; set; }

    [InverseProperty(nameof(Parent))]
    public virtual ICollection<CAT_CourseCategory> Children { get; set; }
        = new List<CAT_CourseCategory>();
}
```

#### Flat entities (không phân cấp)

| Entity | Bảng | Ghi chú |
|--------|------|---------|
| `CAT_CourseType` | `CAT_CourseTypes` | Loại khóa học (Online, Offline, Hybrid) |
| `CAT_DocumentType` | `CAT_DocumentTypes` | Loại tài liệu (PDF, Video, Link) |
| `CAT_VoucherType` | `CAT_VoucherTypes` | Loại voucher (Giảm giá, Tặng kèm) |
| `CAT_Tag` | `CAT_Tags` | Thẻ gắn cho khóa học/bài viết |
| `CAT_InstructorApplicationRequirement` | `CAT_InstructorApplicationRequirements` | Yêu cầu khi đăng ký giảng viên |
| `CAT_Level` | `CAT_Levels` | Trình độ học vấn (Cử nhân, Thạc sĩ, ...) |
| `CAT_GradingRule` | `CAT_GradingRules` | Thang điểm (kèm check constraint `MinScore <= MaxScore`) |

```csharp
// Ví dụ: CAT_GradingRule (có check constraint)
[Table("CAT_GradingRules")]
public class CAT_GradingRule : BaseEntity
{
    public decimal MinScore { get; set; }
    public decimal MaxScore { get; set; }
    public bool IsPass { get; set; }
}
```

### 3.5 Enums

File: `Presentation.Common/Constants/GeneralConstant.cs`

```csharp
public enum Gender : byte { Other = 0, Male = 1, Female = 2 }

public enum GeneralStatus
{
    Deleted = -1,
    InActive = 0,
    Active = 1
}

public enum TokenType : byte
{
    RefreshToken = 0,
    EmailVerification = 1,
    PasswordReset = 2
}

public enum SystemRole { Admin, Maintainer, Instructor, User }
```

---

## 4. Relationships & Mapping

### 4.1 Sơ đồ quan hệ

```
AspNetUsers (ApplicationUser)
  ├── 1──N  UserActionTokens              (FK: ApplicationUserId, Cascade)
  ├── 1──N  AspNetUserRoles               (M:N với AspNetRoles)
  ├── 1──N  AspNetUserClaims
  ├── 1──N  AspNetUserLogins
  ├── 1──N  AspNetUserTokens
  ├── N──1  CAT_Provinces                 (FK: ProvinceId, SetNull)
  ├── N──1  CAT_Occupations              (FK: OccupationId, SetNull)
  └── N──1  CAT_Levels                    (FK: LevelId, SetNull)

CAT_CourseCategories / CAT_DocumentCategories / CAT_ExamCategories /
CAT_SubjectCategories / CAT_Provinces / CAT_Occupations
  └── 1──N  chính nó                      (FK: ParentId, NoAction) — tự tham chiếu
```

### 4.2 Chi tiết bảng

| Bảng | PK | FK | Mục đích |
|------|----|----|----------|
| `AspNetUsers` | `Id` (string) | → Provinces, Occupations, Levels | Người dùng |
| `AspNetRoles` | `Id` (string) | — | Danh sách Role |
| `AspNetUserRoles` | `UserId` + `RoleId` | → Users, → Roles | User-Role mapping |
| `AspNetUserClaims` | `Id` (int) | → Users.Id | Claims của user |
| `AspNetRoleClaims` | `Id` (int) | → Roles.Id | Claims của role |
| `AspNetUserLogins` | `LoginProvider` + `ProviderKey` | → Users.Id | External logins (Google) |
| `AspNetUserTokens` | `UserId` + `LoginProvider` + `Name` | → Users.Id | External tokens |
| `UserActionTokens` | `Id` (int) | → Users.Id (Cascade) | Refresh/Verify/Reset tokens |
| `CAT_CourseCategories` | `Id` (int) | → ParentId (self, NoAction) | Danh mục khóa học (cây) |
| `CAT_CourseTypes` | `Id` (int) | — | Loại khóa học |
| `CAT_DocumentCategories` | `Id` (int) | → ParentId (self, NoAction) | Danh mục tài liệu (cây) |
| `CAT_DocumentTypes` | `Id` (int) | — | Loại tài liệu |
| `CAT_ExamCategories` | `Id` (int) | → ParentId (self, NoAction) | Danh mục đề thi (cây) |
| `CAT_GradingRules` | `Id` (int) | — (CHECK: MinScore <= MaxScore) | Thang điểm |
| `CAT_InstructorApplicationRequirements` | `Id` (int) | — | Yêu cầu giảng viên |
| `CAT_Levels` | `Id` (int) | — | Trình độ học vấn |
| `CAT_Occupations` | `Id` (int) | → ParentId (self, NoAction) | Ngành nghề (cây) |
| `CAT_Provinces` | `Id` (int) | → ParentId (self, NoAction) | Địa bàn hành chính (cây) |
| `CAT_SubjectCategories` | `Id` (int) | → ParentId (self, NoAction) | Danh mục môn học (cây) |
| `CAT_Tags` | `Id` (int) | — | Thẻ |
| `CAT_VoucherTypes` | `Id` (int) | — | Loại voucher |

### 4.3 Indexes

| Bảng | Index | Unique |
|------|-------|--------|
| `AspNetUsers` | `IX_AspNetUsers_GoogleId` | Yes |
| `AspNetUsers` | `IX_AspNetUsers_CreatedAt` | No |
| `AspNetUsers` | `UserNameIndex` (`NormalizedUserName`) | Yes |
| `AspNetUsers` | `EmailIndex` (`NormalizedEmail`) | No |
| `AspNetUsers` | `IX_AspNetUsers_LevelId` | No |
| `AspNetUsers` | `IX_AspNetUsers_OccupationId` | No |
| `AspNetUsers` | `IX_AspNetUsers_ProvinceId` | No |
| `AspNetRoles` | `RoleNameIndex` (`NormalizedName`) | Yes |
| `UserActionTokens` | `IX_UserActionTokens_TokenHash` | Yes |
| `UserActionTokens` | `IX_UserActionTokens_ApplicationUserId` | No |
| `CAT_*` (mỗi entity) | `IX_CAT_{Entity}_Code` | Yes |
| `CAT_*` (mỗi entity) | `IX_CAT_{Entity}_Name` | No |
| `CAT_*` (mỗi entity) | `IX_CAT_{Entity}_Status` | No |
| Tree entities | `IX_CAT_{Entity}_ParentId` | No |

### 4.4 Delete Behaviors

| Relationship | Behavior | Ghi chú |
|-------------|----------|---------|
| UserActionToken → ApplicationUser | Cascade | Xóa user → xóa token |
| ApplicationUser → Province/Occupation/Level | SetNull | Xóa danh mục → user giữ nguyên, FK về null |
| Tree entity → Parent (self) | NoAction | Không tự động xóa cha khi xóa con |

---

## 5. ApplicationDbContext

File: `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`

### 5.1 Định nghĩa

```csharp
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Identity tables: tự động qua IdentityDbContext

    // Catalog tables
    public DbSet<CAT_SubjectCategory> CAT_SubjectCategories { get; set; }
    public DbSet<CAT_Province> CAT_Provinces { get; set; }
    public DbSet<CAT_Occupation> CAT_Occupations { get; set; }
    public DbSet<CAT_DocumentCategory> CAT_DocumentCategories { get; set; }
    public DbSet<CAT_CourseCategory> CAT_CourseCategories { get; set; }
    public DbSet<CAT_ExamCategory> CAT_ExamCategories { get; set; }
    public DbSet<CAT_DocumentType> CAT_DocumentTypes { get; set; }
    public DbSet<CAT_CourseType> CAT_CourseTypes { get; set; }
    public DbSet<CAT_VoucherType> CAT_VoucherTypes { get; set; }
    public DbSet<CAT_InstructorApplicationRequirement> CAT_InstructorApplicationRequirements { get; set; }
    public DbSet<CAT_Level> CAT_Levels { get; set; }
    public DbSet<CAT_Tag> CAT_Tags { get; set; }
    public DbSet<CAT_GradingRule> CAT_GradingRules { get; set; }

    // Custom tables
    public DbSet<UserActionToken> UserActionTokens { get; set; }
}
```

### 5.2 Fluent API Configurations

OnModelCreating thiết lập:

**1. ApplicationUser → Province/Occupation/Level** (SetNull)

```csharp
builder.Entity<ApplicationUser>()
    .HasOne(e => e.Province).WithMany().HasForeignKey(e => e.ProvinceId)
    .OnDelete(DeleteBehavior.SetNull);
```

**2. Tree entities — self-referencing FK** (NoAction, unique Code index)

```csharp
builder.Entity<CAT_CourseCategory>(entity =>
{
    entity.HasIndex(e => e.Code).IsUnique();
    entity.HasIndex(e => e.Name);
    entity.HasIndex(e => e.ParentId);
    entity.HasIndex(e => e.Status);

    entity.HasOne(e => e.Parent)
        .WithMany(e => e.Children)
        .HasForeignKey(e => e.ParentId)
        .OnDelete(DeleteBehavior.NoAction);
});
```

**3. Flat entities** (unique Code + Name/Status indexes)

```csharp
builder.Entity<CAT_CourseType>(entity =>
{
    entity.HasIndex(e => e.Code).IsUnique();
    entity.HasIndex(e => e.Name);
    entity.HasIndex(e => e.Status);
});
```

**4. CAT_GradingRule** (thêm check constraint)

```csharp
builder.Entity<CAT_GradingRule>(entity =>
{
    entity.HasIndex(e => e.Code).IsUnique();
    entity.HasIndex(e => e.Name);
    entity.HasIndex(e => e.Status);
    entity.ToTable(t => t.HasCheckConstraint("CK_CAT_GradingRules_ScoreRange",
        "MinScore <= MaxScore"));
});
```

**5. UserActionToken → ApplicationUser** (Cascade)

```csharp
builder.Entity<UserActionToken>(entity =>
{
    entity.HasIndex(e => e.TokenHash).IsUnique();
    entity.HasOne(e => e.ApplicationUser)
        .WithMany(u => u.ListUserActionToken)
        .HasForeignKey(e => e.ApplicationUserId)
        .OnDelete(DeleteBehavior.Cascade);
});
```

### 5.3 Global Query Filter

```csharp
builder.Entity<ApplicationUser>()
    .HasQueryFilter(x => x.Status != GeneralStatus.Deleted);
```

Các entity CAT_* mặc định không có global filter — soft delete do repository xử lý qua `IsDuplicateCode`.

### 5.4 SaveChangesAsync override

```csharp
public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    var entries = ChangeTracker.Entries()
        .Where(e => e.Entity is ApplicationUser || e.Entity is BaseEntity)
        .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

    foreach (var entry in entries)
    {
        var now = DateTime.UtcNow;

        if (entry.Property("UpdatedAt") != null)
            entry.Property("UpdatedAt").CurrentValue = now;

        if (entry.State == EntityState.Added && entry.Property("CreatedAt") != null)
            entry.Property("CreatedAt").CurrentValue = now;
    }

    return base.SaveChangesAsync(cancellationToken);
}
```

Xử lý tự động cho **tất cả entity kế thừa BaseEntity** (cả 13 CAT entity + UserActionToken) + ApplicationUser.

### 5.5 Các điểm quan trọng

| Thành phần | Mô tả |
|------------|-------|
| `IdentityDbContext<ApplicationUser>` | Kế thừa Identity, tự động tạo 7 bảng AspNet* |
| 14 DbSet | 13 CAT entities + UserActionToken |
| Fluent API | Indexes, delete behaviors, check constraint |
| `HasQueryFilter` | Global filter: loại trừ user có `Status == Deleted` |
| `SaveChangesAsync` override | Auto-assign `CreatedAt`/`UpdatedAt` cho mọi entity |

---

## 6. Migrations

### 6.1 Cấu trúc thư mục

```
Presentation.Context/                          # DbContext project
  Migrations/                                  # Thư mục migrations
    20260712024000_InitialCreate.cs                # Migration file
    20260712024000_InitialCreate.Designer.cs       # Snapshot của migration này (auto-gen)
    ApplicationDbContextModelSnapshot.cs           # Full snapshot của model hiện tại (auto-gen)
  initalization/                               # Seed data configurations
    RoleInitalization.cs                      # IEntityTypeConfiguration<IdentityRole>
```

**Giải thích file migration:**
- `{Timestamp}_{Name}.cs` — code Up/Down do developer viết + auto-gen
- `{Timestamp}_{Name}.Designer.cs` — EF tự sinh, **không sửa tay** (chứa metadata của migration)
- `ApplicationDbContextModelSnapshot.cs` — ảnh chụp toàn bộ model, **không sửa tay**, EF dùng để diff khi add migration mới

### 6.2 Migration hiện có

| Migration | Mô tả |
|-----------|-------|
| `20260712024000_InitialCreate` | Tạo **toàn bộ** 21 bảng: 7 Identity + 13 CAT + UserActionTokens + __EFMigrationsHistory |

### 6.3 Cấu hình dự án (quan trọng)

| Yếu tố | Giá trị |
|--------|---------|
| **DbContext project** | `Presentation.Context` |
| **Startup project** | `Presentation.SystemManagement.API` |
| **Namespace migrations** | `Presentation.Context.Migrations` |
| **Design package** | `Microsoft.EntityFrameworkCore.Design 8.0.14` (trong API project, `PrivateAssets=all`) |
| **Output migrations** | Mặc định: thư mục `Migrations/` trong DbContext project |

### 6.4 Các thao tác Migration

#### 6.4.1 Tạo migration mới

```bash
dotnet ef migrations add {MigrationName} \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

Ví dụ:
```bash
dotnet ef migrations add AddNewCatalogField \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

**Quy tắc đặt tên Migration:**
- PascalCase, mô tả rõ hành động + đối tượng
- Ví dụ: `AddEmailIndex`, `UpdateUserTable`, `SeedDefaultRoles`, `AddUserActionTokenStatusColumn`

#### 6.4.2 Áp dụng migration vào database

```bash
# Áp dụng tất cả migration chưa chạy
dotnet ef database update \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API

# Áp dụng đến một migration cụ thể (roll-forward)
dotnet ef database update InitialCreate \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

#### 6.4.3 Rollback migration

```bash
# Rollback về migration cụ thể (hủy các migration sau nó)
dotnet ef database update {TargetMigrationName} \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API

# Rollback về 0 (xóa hết bảng)
dotnet ef database update 0 \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

#### 6.4.4 Xoá migration (chưa apply)

Khi migration chưa được `database update`, có thể xoá:

```bash
dotnet ef migrations remove \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

Migration cuối cùng sẽ bị xoá. Có thể gọi nhiều lần để xoá nhiều migration.

#### 6.4.5 Tạo script SQL

```bash
# Script từ migration đầu đến cuối
dotnet ef migrations script \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API

# Script từ migration A đến migration B
dotnet ef migrations script InitialCreate \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API

# Script idempotent (kiểm tra trước khi chạy)
dotnet ef migrations script --idempotent \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

#### 6.4.6 Liệt kê migrations

```bash
dotnet ef migrations list \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

### 6.5 Seed Data Migration

#### 6.5.1 Cách triển khai (đúng dự án)

Dùng `IEntityTypeConfiguration<T>` — EF Core tự động phát hiện qua `base.OnModelCreating(builder)`:

File: `Presentation.Context/initalization/RoleInitalization.cs`

```csharp
public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole
            {
                Id = "12e2cfc7-0105-4f40-af8f-d65fa9dd4c01",
                Name = SystemRole.Admin.ToRoleName(),
                NormalizedName = SystemRole.Admin.ToRoleName().ToUpperInvariant()
            },
            new IdentityRole
            {
                Id = "7a41c19b-c36b-4e6a-a28d-1926c0c21db3",
                Name = SystemRole.Maintainer.ToRoleName(),
                NormalizedName = SystemRole.Maintainer.ToRoleName().ToUpperInvariant()
            },
            new IdentityRole
            {
                Id = "55e2deae-4f70-4e8c-8f15-38b81db6a2a0",
                Name = SystemRole.Instructor.ToRoleName(),
                NormalizedName = SystemRole.Instructor.ToRoleName().ToUpperInvariant()
            },
            new IdentityRole
            {
                Id = "d7c8fc38-4e59-4d6d-b873-1df25f826359",
                Name = SystemRole.User.ToRoleName(),
                NormalizedName = SystemRole.User.ToRoleName().ToUpperInvariant()
            }
        );
    }
}
```

#### 6.5.2 Khi nào cần migration mới cho seed data

| Tình huống | Cách làm |
|------------|----------|
| Thêm role mới | Thêm vào `HasData()`, tạo migration mới |
| Sửa role name | Tạo migration tay `migrationBuilder.UpdateData()` |
| Xoá role | Tạo migration tay `migrationBuilder.DeleteData()` |

### 6.6 Migration và Git

#### 6.6.1 Quy tắc commit

- **Luôn commit cả 3 file** của migration: `{name}.cs` + `{name}.Designer.cs` + `ModelSnapshot.cs`
- **Không sửa tay** file Designer.cs và ModelSnapshot.cs
- **Rebase nhánh cẩn thận**: nếu hai nhánh cùng thêm migration, sẽ xung đột số thứ tự

#### 6.6.2 Kiểm tra trước khi commit

```bash
# 1. Kiểm tra migration mới có sinh ra đúng không
dotnet ef migrations list

# 2. Kiểm tra model có đồng bộ với snapshot không
dotnet ef migrations has-missing-model-changes

# 3. Build toàn solution
dotnet build

# 4. Xem xét file migration trước khi commit
git diff --cached
```

### 6.7 Migration trong CI/CD

Với môi trường production, **không dùng** `dotnet ef database update` tự động. Thay vào đó:

1. **Tạo script SQL** từ migration:
   ```bash
   dotnet ef migrations script --idempotent -o deploy/migration.sql
   ```

2. **Chạy script thủ công** hoặc qua công cụ database migration (Flyway, Liquibase, GitHub Actions)

3. Hoặc dùng **code-first** với `context.Database.Migrate()` trong startup (chỉ development):
   ```csharp
   if (app.Environment.IsDevelopment())
   {
       using var scope = app.Services.CreateScope();
       var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
       db.Database.Migrate();
   }
   ```

### 6.8 Xử lý lỗi thường gặp

| Lỗi | Nguyên nhân | Cách xử lý |
|-----|-------------|-------------|
| `No project was found` | Sai `--project` path | Kiểm tra đường dẫn đến `.csproj` |
| `No DbContext found` | Sai `--startup-project` hoặc DbContext không được register | Kiểm tra `AddDbContext<>()` trong Program.cs |
| `Cannot remove migration '{name}'` | Migration đã được apply vào DB | `dotnet ef database update {PreviousMigration}` rồi mới remove |
| `An error occurred while accessing the database` | Connection string sai hoặc DB offline | Kiểm tra `ConnectionStrings:DbConnection` |
| `There is no __EFMigrationsHistory table` | Chưa apply migration nào | Chạy `dotnet ef database update` |

---

## 7. Repository Pattern

### 7.1 Generic Repository Interface

File: `Presentation.Repository/IRepository.cs`

```csharp
public interface IRepository<T> where T : class
{
    void Add(T entity);
    void AddRange(IEnumerable<T> entities);
    void Update(T entity);
    void Update(IEnumerable<T> entities);
    void Delete(T entity);
    void Delete(Expression<Func<T, bool>> where);

    T GetById(int id);
    T Get(Expression<Func<T, bool>> where, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    TDestination Get<TDestination>(Expression<Func<T, bool>> where,
        Expression<Func<T, TDestination>> selector,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);

    IEnumerable<T> GetAll(Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    IEnumerable<T> GetMany(Expression<Func<T, bool>> where,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    IEnumerable<TDestination> GetMany<TDestination>(Expression<Func<T, bool>> where,
        Expression<Func<T, TDestination>> selector,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    IEnumerable<TDestination> GetMany<TDestination>(Expression<Func<T, bool>> where,
        Func<T, TDestination> selector);

    IQueryable<T> AsQueryable();
    void SaveChanges();
}
```

### 7.2 Generic Repository Implementation

File: `Presentation.Repository/Repository.cs`

```csharp
public class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context) { ... }

    public void Add(T entity) { _dbSet.Add(entity); }
    public void AddRange(IEnumerable<T> entities) { _dbSet.AddRange(entities); }
    public void Update(T entity) { _dbSet.Update(entity); }
    public void Delete(T entity) { _dbSet.Remove(entity); }

    public void Delete(Expression<Func<T, bool>> where)
    {
        var entities = _dbSet.Where(where).ToList();
        if (entities.Count == 0) return;
        _dbSet.RemoveRange(entities);
    }

    public T GetById(int id)
    {
        return _dbSet.Find(id)!;
    }

    public T Get(Expression<Func<T, bool>> where,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
    {
        var query = ApplyOrder(_dbSet.Where(where), orderBy);
        return query.FirstOrDefault()!;
    }

    public IEnumerable<T> GetAll(
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
    {
        return ApplyOrder(_dbSet, orderBy).ToList();
    }

    public IQueryable<T> AsQueryable() => _dbSet.AsQueryable();
    public void SaveChanges() => _context.SaveChanges();
}
```

### 7.3 Custom Repositories

Hiện tại chưa có custom repository riêng cho từng entity. Generic `Repository<T>` đủ dùng cho tất cả CAT entity, ApplicationUser, UserActionToken. Tạo custom repository khi cần thêm method đặc thù.

```csharp
// Ví dụ mẫu: CAT_CourseCategoryRepository (khi cần mở rộng)
public interface ICourseCategoryRepository : IRepository<CAT_CourseCategory> { }
public class CourseCategoryRepository : Repository<CAT_CourseCategory>, ICourseCategoryRepository { }
```

---

## 8. Generic Service Pattern

File: `Presentation.Services/EntityServices.cs`

### 8.1 Interface

```csharp
public interface IEntityServices<T> where T : class
{
    void Add(T entity);
    void AddRange(IEnumerable<T> entities);
    void Update(T entity);
    void Update(IEnumerable<T> entities);
    void Delete(T entity);
    T GetById(int id);
    T Get(Expression<Func<T, bool>> where);
    IEnumerable<T> GetMany(Expression<Func<T, bool>> where,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    IEnumerable<T> GetAll();
    Task<bool> IsDuplicateCode(string code, int? id = null);
    void SaveChanges();
}
```

### 8.2 Implementation

```csharp
public class EntityServices<T> : IEntityServices<T> where T : class
{
    private readonly IRepository<T> _repository;

    public EntityServices(IRepository<T> repository) { ... }

    public virtual void Add(T entity) { _repository.Add(entity); }
    public virtual T GetById(int id) { return _repository.GetById(id); }

    // IsDuplicateCode:
    // - reflection để lấy property Code
    // - So sánh case-insensitive: entity.Code.ToLower() == code.ToLower()
    // - Loại trừ entity có Status == Deleted
    // - Loại trừ entity hiện tại nếu id != null
    public virtual Task<bool> IsDuplicateCode(string code, int? id = null) { ... }
}
```

### 8.3 Custom Services

Hiện tại không có service riêng cho từng CAT entity. Generic `EntityServices<T>` đủ dùng cho CRUD cơ bản.

---

## 9. Soft Delete

### 9.1 Cơ chế

Dùng `GeneralStatus` enum thay vì xóa vật lý:

```csharp
public enum GeneralStatus
{
    Deleted = -1,   // Đã xóa
    InActive = 0,   // Vô hiệu hóa
    Active = 1      // Đang hoạt động
}
```

### 9.2 Global Query Filter

```csharp
builder.Entity<ApplicationUser>()
    .HasQueryFilter(x => x.Status != GeneralStatus.Deleted);
```

Chỉ áp dụng cho `ApplicationUser`. Các entity CAT_* hiện không có global filter.

### 9.3 IsDuplicateCode

Trong `EntityServices.IsDuplicateCode`, tự động loại trừ entity có `Status == Deleted`, ngăn conflict với dữ liệu đã xóa.

### 9.4 Khi cần lấy entity đã xóa

```csharp
_context.Set<T>()
    .IgnoreQueryFilters()
    .Where(x => x.Status == GeneralStatus.Deleted)
    .ToList();
```

---

## 10. Audit Trail (SaveChanges)

### 10.1 Auto-assign CreatedAt / UpdatedAt

ApplicationDbContext override `SaveChangesAsync`:

```csharp
public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    var entries = ChangeTracker.Entries()
        .Where(e => e.Entity is ApplicationUser || e.Entity is BaseEntity)
        .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

    foreach (var entry in entries)
    {
        var now = DateTime.UtcNow;

        if (entry.Property("UpdatedAt") != null)
            entry.Property("UpdatedAt").CurrentValue = now;

        if (entry.State == EntityState.Added && entry.Property("CreatedAt") != null)
            entry.Property("CreatedAt").CurrentValue = now;
    }

    return base.SaveChangesAsync(cancellationToken);
}
```

### 10.2 Behavior

| Hành động | CreatedAt | UpdatedAt |
|-----------|-----------|-----------|
| `Add` | Set `DateTime.UtcNow` | Set `DateTime.UtcNow` |
| `Modify` | Không đổi | Set `DateTime.UtcNow` |
| `Delete` (soft) | Không đổi | Set `DateTime.UtcNow` |

---

## 11. AutoMapper & Projection

### 11.1 AutoMapper Profile

File: `Presentation.Extensions/AutoMapper/AutoMapperConfiguration.cs`

```csharp
public class AutoMapperConfiguration : Profile
{
    public AutoMapperConfiguration()
    {
        CreateMap<ApplicationUser, UserVM>();
        CreateMap<ApplicationUser, UserProfileResponse>();
    }
}
```

### 11.2 Đăng ký

```csharp
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(AutoMapperConfiguration).Assembly);
});
```

### 11.3 Sử dụng với Repository Projection

```csharp
var userDto = _userRepository.Get(
    x => x.Id == userId,
    x => new UserProfileResponse
    {
        UserId = x.Id,
        Email = x.Email,
        FullName = x.FullName
    });
```

Hoặc dùng AutoMapper trong service:

```csharp
var user = _userService.GetById(id);
var vm = _mapper.Map<UserProfileResponse>(user);
```

---

## 12. Dependency Injection

### 12.1 Autofac Modules

File: `Presentation.Extensions/AutofacDependencies/`

```csharp
// EFModule
public class EFModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<HttpContextAccessor>()
            .As<IHttpContextAccessor>().InstancePerLifetimeScope();
        builder.RegisterType<MemoryCache>()
            .As<IMemoryCache>().SingleInstance();
    }
}

// RepositoryModule — auto-scan Presentation.Repository
public class RepositoryModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Repository"))
            .AsImplementedInterfaces().InstancePerLifetimeScope();
    }
}

// ServicesModule — auto-scan Presentation.Services
public class ServicesModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Services"))
            .AsImplementedInterfaces().InstancePerLifetimeScope();
    }
}
```

### 12.2 Đăng ký trong Program.cs

```csharp
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(build =>
{
    build.RegisterModule(new EFModule());
    build.RegisterModule(new RepositoryModule());
    build.RegisterModule(new ServicesModule());
});
```

**Cơ chế hoạt động:** Repository và Service được auto-register theo convention — interface `I{Name}Repository` / implementation `{Name}Repository` trong cùng assembly.

### 12.3 DI Chain hoàn chỉnh

```
Controller
  → IEntityServices<CAT_CourseCategory> (EntityServices<CAT_CourseCategory>)
    → IRepository<CAT_CourseCategory> (Repository<CAT_CourseCategory>)
      → ApplicationDbContext
```

Generic service/repository cho phép inject trực tiếp `IEntityServices<T>` hoặc `IRepository<T>` cho bất kỳ entity nào.

---

## 13. Thao tác CRUD cơ bản

### 13.1 Tạo entity

```csharp
// Qua Service
var category = new CAT_CourseCategory
{
    Code = "IT",
    Name = "Công nghệ thông tin",
    SortOrder = 1
};
_categoryService.Add(category);
_categoryService.SaveChanges();

// Qua Repository (trực tiếp)
_categoryRepository.Add(category);
_categoryRepository.SaveChanges();
```

### 13.2 Đọc entity

```csharp
// By Id
var category = _categoryService.GetById(1);

// Single with condition
var cat = _categoryService.Get(x => x.Code == "IT");

// Multiple with ordering
var activeCategories = _categoryService.GetMany(
    x => x.Status == GeneralStatus.Active,
    q => q.OrderBy(x => x.SortOrder));

// Projection (chỉ lấy field cần)
var codes = _categoryRepository.GetMany(
    x => x.Status == GeneralStatus.Active,
    x => x.Code);
```

### 13.3 Cập nhật entity

```csharp
var category = _categoryService.GetById(1);
category.Name = "Công nghệ thông tin & Truyền thông";
_categoryService.Update(category);
_categoryService.SaveChanges();
```

### 13.4 Xoá entity (Physical)

```csharp
// Single
_categoryService.Delete(category);

// By condition
_categoryRepository.Delete(x => x.Code == "OBSOLETE");
_categoryRepository.SaveChanges();
```

### 13.5 Soft delete

```csharp
var user = _userService.GetById(userId);
user.Status = GeneralStatus.Deleted;
_userService.Update(user);
_userService.SaveChanges();
```

### 13.6 Kiểm tra duplicate Code

```csharp
// Create: kiểm tra code chưa tồn tại
bool exists = await _categoryService.IsDuplicateCode("IT");

// Update: loại trừ chính nó
bool exists = await _categoryService.IsDuplicateCode("IT", currentId: 1);
```

---

## Phụ lục

### A. Cấu trúc database

```
Database: lxctpfwi_edumy_master
  Collation: utf8mb4
  Tables:
    ├── AspNetUsers                  (ApplicationUser)
    ├── AspNetRoles
    ├── AspNetUserRoles
    ├── AspNetUserClaims
    ├── AspNetRoleClaims
    ├── AspNetUserLogins
    ├── AspNetUserTokens
    ├── UserActionTokens
    ├── CAT_CourseCategories         (cây — ParentId)
    ├── CAT_CourseTypes
    ├── CAT_DocumentCategories       (cây — ParentId)
    ├── CAT_DocumentTypes
    ├── CAT_ExamCategories           (cây — ParentId)
    ├── CAT_GradingRules             (CHECK: MinScore <= MaxScore)
    ├── CAT_InstructorApplicationRequirements
    ├── CAT_Levels
    ├── CAT_Occupations              (cây — ParentId)
    ├── CAT_Provinces                (cây — ParentId)
    ├── CAT_SubjectCategories        (cây — ParentId)
    ├── CAT_Tags
    └── CAT_VoucherTypes
```

### B. Connection String

```json
{
  "ConnectionStrings": {
    "DbConnection": "Server=db.nhathungdev.site;Port=3306;Database=lxctpfwi_edumy_master;User=lxctpfwi_edumy_root;Password=...;SslMode=none;"
  }
}
```

### C. NuGet Packages

| Package | Phiên bản |
|---------|-----------|
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 8.0.11 |
| `Pomelo.EntityFrameworkCore.MySql` | 8.0.2 |
| `Microsoft.EntityFrameworkCore.Design` | 8.0.14 |
| `AutoMapper` | 16.1.1 |
| `Autofac` | 8.3.0 |

---

> **Tài liệu tham khảo:**
> - [Entity Standards](docs/rules/EntityStandards.md)
> - [Database Standards](docs/rules/Database.md)
> - [Patterns (Repository, Unit of Work)](docs/rules/Patterns.md)
> - [Dependency Injection](docs/rules/DependencyInjection.md)
