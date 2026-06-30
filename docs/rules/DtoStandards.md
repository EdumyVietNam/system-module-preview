# DTO Standards

## [!] BaseVM

Tất cả ViewModel / DTO **nên** kế thừa `BaseVM`:

```csharp
namespace Presentation.Models.Interfaces
{
    public class BaseVM
    {
        [DefaultValue(0)]
        public int Id { get; set; } = 0;

        [DefaultValue("")]
        [SwaggerExclude]
        public string TranslationJson { get; set; } = "";

        [DefaultValue(1)]
        public int Status { get; set; } = 1;

        [SwaggerExclude]
        public TranslationVM Translation
        {
            get
            {
                if (string.IsNullOrEmpty(TranslationJson))
                    return new TranslationVM();
                try
                {
                    return JsonConvert.DeserializeObject<TranslationVM>(TranslationJson);
                }
                catch
                {
                    return new TranslationVM();
                }
            }
        }
    }
}
```

## [!] ViewModel Naming Convention

| Pattern | Mục đích | Ví dụ |
|---------|----------|-------|
| `{Entity}Create` | Create request (extends BaseVM) | `AccTrainingPlanCreate` |
| `{Entity}VM` | General ViewModel | `AccTrainingPlanVM` |
| `{Entity}ViewVM` | Detail ViewModel (read) | `AccTrainingPlanViewVM` |
| `{Entity}CreateVM` | Create DTO | `CurriculumFrameworkCreateVM` |
| `{Entity}CreateRequestVM` | Complex create request | `CurriculumFrameworkCreateRequestVM` |

## [!] Create DTO Pattern

```csharp
public class AccTrainingPlanCreate : BaseVM
{
    [Required]
    public string? Name { get; set; }
    public string? Name_en { get; set; }
    public string? Code { get; set; }
    public string? Description { get; set; }
    public string? Description_en { get; set; }

    [Required]
    public int EducationSystemId { get; set; }
    public int EducationSystemTypeId { get; set; }

    public int? AcademicYearId { get; set; }
    public int? BranchId { get; set; }
}
```

## [!] General ViewModel Pattern

```csharp
public class AccTrainingPlanVM : AccTrainingPlanCreate  // kế thừa Create
{
    public MajorVM? Major { get; set; }
    public EducationSystemVM? EducationSystem { get; set; }
    public BranchVM? Branch { get; set; }
    public List<AccTrainingPlanDetailSurchargeViewVM>? TrainingPlanDetailSurcharges { get; set; }
}
```

## [!] Response Models

### ResultModel (API Response Envelope)

```csharp
namespace Presentation.Model
{
    public class ResultModel
    {
        public bool Success { get; set; } = false;
        public string Error { get; set; } = string.Empty;
        public object Data { get; set; }
    }
}
```

### Pagination

```csharp
public class Pagination<T>
{
    public Pagination(int pageIndex, int pageSize, int totalRecords, IEnumerable<T> records)
    {
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalRecords = totalRecords;
        Records = records;
        TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
    }

    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public int PageIndex { get; set; }
    public IEnumerable<T> Records { get; set; } = Enumerable.Empty<T>();
}
```

### PaginationFilter (Input for paging)

```csharp
public class PaginationFilter
{
    public PaginationFilter(int pageIndex, int pageSize)
    {
        PageIndex = pageIndex < 1 ? 1 : pageIndex;
        PageSize = pageSize > 100 ? 100 : pageSize;
        Condition = new Dictionary<string, object>();
        OrderBy = new Dictionary<string, string>() { { "id", "asc" } };
    }

    [DefaultValue(1)]
    public int PageIndex { get; set; } = 1;

    [DefaultValue(5)]
    public int PageSize { get; set; }

    [DefaultValue("{\"name\":\"quản trị\"}")]
    public Dictionary<string, object> Condition { get; set; } = new Dictionary<string, object>();

    [DefaultValue("{\"id\":\"asc\"}")]
    public Dictionary<string, string> OrderBy { get; set; } = new Dictionary<string, string>();
}
```

### RequestFilterNotPagination (Input for non-paging filter)

```csharp
public class RequestFilterNotPagination
{
    public RequestFilterNotPagination()
    {
        Condition = new Dictionary<string, object>();
        OrderBy = new Dictionary<string, string>() { { "id", "asc" } };
    }

    public Dictionary<string, object> Condition { get; set; } = new Dictionary<string, object>();
    public Dictionary<string, string> OrderBy { get; set; } = new Dictionary<string, string>();
}
```

### ResponseFilter

```csharp
public class ResponseFilter<T>
{
    public ResponseFilter(int totalRecords, IEnumerable<T> records)
    {
        TotalRecords = totalRecords;
        Records = records;
    }

    public int TotalRecords { get; set; }
    public IEnumerable<T> Records { get; set; } = Enumerable.Empty<T>();
}
```

## [!] TranslationVM

```csharp
namespace Presentation.Models.Translation
{
    public class TranslationVM
    {
        public Dictionary<string, string> vi { get; set; } = new Dictionary<string, string>();
        public Dictionary<string, string> en { get; set; } = new Dictionary<string, string>();
    }
}
```

## [!] Placement Rules

- **Request DTOs** (Create, Update, Filter) → `Presentation.Models/{Domain}/{Name}.cs`
- **Response VMs** (View, List) → `Presentation.Models/{Domain}/{Name}.cs`
- **Shared models** (ResultModel, Pagination, PaginationFilter) → `Presentation.Models/Models/ResultModel.cs`
- **Configuration models** → `Presentation.Models/Configuration/{Name}.cs`
- **Translation VM** → `Presentation.Models/TranslationVM/TranslationVM.cs`
