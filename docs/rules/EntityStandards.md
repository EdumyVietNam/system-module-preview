# Entity Standards

## [!] BaseEntity

Tất cả entity **phải kế thừa** `BaseEntity`:

```csharp
namespace Presentation.Model.Interfaces
{
    public class BaseEntity : IBaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column(TypeName = "text"), DefaultValue("")]
        public string TranslationJson { get; set; } = "";

        public DateTime LastModifiedAt { get; set; } = DateTime.Now;

        [DefaultValue("")]
        public string? LastModifiedBy { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [DefaultValue("")]
        public string? CreatedBy { get; set; } = "";

        [DefaultValue(GeneralEnum.Active)]
        public virtual GeneralEnum Status { get; set; } = GeneralEnum.Active;

        [Column(TypeName = "character varying(255)")]
        public virtual string? NameUnsign { get; set; } = string.Empty;

        [Column(TypeName = "text")]
        public virtual string? Description { get; set; } = string.Empty;

        public virtual int SortOrder { get; set; } = 0;
    }

    public interface IBaseEntity
    {
        DateTime LastModifiedAt { get; set; }
        string? LastModifiedBy { get; set; }
        DateTime CreatedAt { get; set; }
        string? CreatedBy { get; set; }
        string NameUnsign { get; set; }
        GeneralEnum Status { get; set; }
    }
}
```

## [!] BaseEntity Fields

| Field | Type | Default | Mục đích |
|-------|------|---------|----------|
| `Id` | `int` | Auto-increment | Khóa chính |
| `TranslationJson` | `string` | `""` | Đa ngôn ngữ (JSON) |
| `LastModifiedAt` | `DateTime` | `DateTime.Now` | Thời gian sửa cuối |
| `LastModifiedBy` | `string?` | `""` | Người sửa cuối |
| `CreatedAt` | `DateTime` | `DateTime.Now` | Thời gian tạo |
| `CreatedBy` | `string?` | `""` | Người tạo |
| `Status` | `GeneralEnum` | `Active` | Trạng thái (soft delete) |
| `NameUnsign` | `string?` | `""` | Tên không dấu (search) |
| `Description` | `string?` | `""` | Mô tả |
| `SortOrder` | `int` | `0` | Thứ tự sắp xếp |

## [!] Entity Naming Convention

```csharp
[Table("ACC_TrainingPlan")]
public class ACC_TrainingPlan : BaseEntity
{
    // ...
}
```

- Table prefix: `{Module}_{EntityName}`
- Prefix convention: `ACC_` (kế toán), `CAT_` (danh mục), `CUR_` (chương trình), `EDU_` (giáo dục), `TMP_` (tạm)
- Class name khớp với Table name

## [!] Entity Property Convention

```csharp
public class ACC_TrainingPlan : BaseEntity
{
    // 1. Scalar properties
    [Column("Name", TypeName = "character varying(255)")]
    public string? Name { get; set; }

    [Column("Code", TypeName = "character varying(50)")]
    public string? Code { get; set; }

    public int EducationSystemId { get; set; }

    // 2. Foreign key properties (nullable for optional)
    public int? AcademicYearId { get; set; }
    public int? BranchId { get; set; }

    // 3. Navigation properties
    [ForeignKey("AcademicYearId")]
    public virtual CAT_AcademicYear AcademicYear { get; set; }

    [ForeignKey("BranchId")]
    public virtual CAT_Branch Branch { get; set; }

    // 4. Collection navigation properties
    public virtual ICollection<ACC_TrainingPlanDetailSurcharge> TrainingPlanDetailSurcharges
        { get; set; } = new List<ACC_TrainingPlanDetailSurcharge>();
}
```

## [!] Audit Trail (Auto-generated via DbContext)

`EntityEDuXDBContext` tự động gán audit fields khi `SaveChanges()`:

```csharp
public override int SaveChanges()
{
    // Auto-set CreatedAt, LastModifiedAt, CreatedBy, LastModifiedBy
    // Auto-set NameUnsign from Name property (with NonUnicode conversion)
    // Dựa vào HttpContext.User.Claims cho CreatedBy/LastModifiedBy
}
```

## [!] Soft Delete Convention

- Không xóa dữ liệu thực tế
- Set `Status = GeneralEnum.Deleted` thay vì `Remove()`
- Query luôn kiểm tra `Status != GeneralEnum.Deleted`
- `PaginationFilterHelper.EnsureDefaultStatus()` tự động filter mặc định: `InActive + Active`

```csharp
public enum GeneralEnum
{
    Deleted = -1,
    InActive = 0,
    Active = 1
}
```

## [!] Status Override Convention

Entity có default Status khác:

```csharp
// Mặc định là InActive thay vì Active
public override GeneralEnum Status { get; set; } = GeneralEnum.InActive;
```

## [!] Navigation Property Convention

```csharp
// [!] FK property + Navigation property
public int? BranchId { get; set; }

[ForeignKey("BranchId")]
public virtual CAT_Branch Branch { get; set; }

// [!] Collection: virtual + initialized
public virtual ICollection<ACC_TrainingPlanDetailSurcharge> TrainingPlanDetailSurcharges
    { get; set; } = new List<ACC_TrainingPlanDetailSurcharge>();
```

## [!] Translation Convention (Multi-language)

Sử dụng `TranslationJson` field:

```csharp
// Lưu: Dictionary<string, Dictionary<string, string>>
// Key cấp 1: language code (vi, en...)
// Key cấp 2: field name
// Value: translated text

// Build translation khi create/update
CommonConstant.BuildTranslationModel(entity, viewModel);

// Render translation khi đọc
CommonConstant.RenderTranslateFields(item, language);
```

## [!] Entity Convention Sumary

- **Luôn kế thừa BaseEntity** (hoặc implement IBaseEntity)
- **Luôn có [Table] attribute**
- **Navigation properties: virtual**
- **Collections: virtual + initialized** (`new List<T>()` hoặc `new HashSet<T>()`)
- **String properties**: nullable hoặc default `string.Empty`
- **Override Status** nếu default khác `Active`
- **FK properties**: int (required) hoặc int? (optional)
