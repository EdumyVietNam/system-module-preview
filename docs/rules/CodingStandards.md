# Coding Standards

## [!] Language Version

- **Target**: .NET 8
- **LangVersion**: 12 (default for net8.0)
- **Nullable**: Enabled (project-level `<Nullable>enable</Nullable>`)
- **ImplicitUsings**: Enabled (global usings)

## [!] Indentation & Spacing

```csharp
// [!] Indentation: 4 spaces (NO tabs)
// [!] Opening brace on new line (Allman style)
public class AccTrainingPlanController : ControllerBase
{
    private readonly IAccTrainingPlanService _service;

    public AccTrainingPlanController(IAccTrainingPlanService service)
    {
        _service = service;
    }
}
```

## [!] Bracing Style

```csharp
// [!] Allman style — braces on new line
if (condition)
{
    DoSomething();
}

// [!] Single-line if/for/foreach without braces — KHÔNG dùng
if (condition) DoSomething(); // WRONG
if (condition)
    DoSomething(); // WRONG
```

## [!] var Usage

```csharp
// [*] var được khuyến khích khi type rõ ràng từ vế phải
var builder = WebApplication.CreateBuilder(args);
var entity = _mapper.Map<ACC_TrainingPlan>(createVM);
var result = service.GetById(id);

// [!] var KHÔNG dùng khi type không rõ ràng
var data = GetData(); // WRONG — không rõ kiểu
```

## [!] Private Fields

```csharp
// [!] Tiền tố _ (underscore), camelCase
private readonly IAccTrainingPlanService _accTrainingPlanService;
private readonly ILogger<AccTraningPlanController> _logger;
private readonly IMapper _mapper;
private readonly IUnitOfWork _unitOfWork;
```

## [!] readonly Fields

```csharp
// [!] Tất cả injected dependencies là readonly
private readonly ISecurityContextAccessor _securityContextAccessor;
private readonly ICacheMemoryManager _cacheMemoryManager;
private readonly IStringLocalizer _localizer;
```

## [!] Constructor Style

```csharp
public AccTraningPlanController
(
    IAccTrainingPlanService accTrainingPlanService,
    ILogger<AccTraningPlanController> logger,
    IMapper mapper
)
{
    _accTrainingPlanService = accTrainingPlanService;
    _logger = logger;
    _mapper = mapper;
}
```

- Mỗi tham số trên một dòng nếu nhiều dependencies
- Gán thẳng: không có logic trong constructor
- Tuân thủ thứ tự: services → logger → infrastructure → mapper → localizer

## [!] Nullable

```csharp
// [!] Reference types are nullable by default (project-level enabled)
public string? Name { get; set; }
public string Name { get; set; } = string.Empty; // Non-nullable with default

// [!] Nên set default string.Empty thay vì null
public string Code { get; set; } = string.Empty;

// [!] Navigation properties nullable
public virtual CAT_Branch? Branch { get; set; }
```

## [!] Expression-bodied Members

```csharp
// [*] Dùng cho single-expression members
public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

// [!] Không dùng cho multi-statement
```

## [!] Using Ordering

```csharp
// [!] Thứ tự:
// 1. System.*
using System.Text;
using System.Text.Json;

// 2. Third-party (AutoMapper, Autofac, Microsoft.*, Newtonsoft, etc.)
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

// 3. Internal project namespaces
using Presentation.Common;
using Presentation.Context.CoreDBModelContext;
using Presentation.Model;
using Presentation.Models.TrainingPlan;
using Presentation.Repository;
using Presentation.Services.Interfaces;

// 4. External DLL references
using GeneralCommon;
using GeneralExtensions.Interfaces;
```

## [!] Region Usage

```csharp
// [*] Dùng trong Program.cs để nhóm các cấu hình
#region Register Services
// ...
#endregion

#region JWT
// ...
#endregion

#region Swagger
// ...
#endregion

// [*] Dùng trong class khi có nhiều member cần phân nhóm
#region Properties
// ...
#endregion

#region Implementation
// ...
#endregion
```

## [!] XML Documentation Comments

```csharp
// [!] Bắt buộc cho Controller actions (Swagger generation)
/// <summary>
/// Lấy danh sách kế hoạch đào tạo đang hoạt động
/// </summary>
/// <returns></returns>
[HttpGet]
public IActionResult GetActives()
{
}

// [*] Khuyến nghị cho entity properties
/// <summary>
/// Tên của chi nhánh
/// </summary>
[Column("Name", TypeName = "character varying(512)")]
public string Name { get; set; } = string.Empty;
```

## [!] Comment Usage

```csharp
// [!] COMMENT CHỈ DÙNG KHI THỰC SỰ CẦN THIẾT
// Không comment "tả lại code"
// Không để code chết (commented-out code) — xóa sạch trước commit

// [*] Dùng để giải thích business logic phức tạp
// ví dụ nếu năm 2026 không phát hành thêm chương trình khung mới,
// thì khóa 2026 vẫn dùng được chương trình khung 2025
var currFrameworks = _curCurriculumFrameworkService.GetMany(...)
```

## [!] Property Order in Entity

```csharp
public class ACC_TrainingPlan : BaseEntity
{
    // 1. Scalar properties (theo alphabet hoặc logical group)
    public string? Name { get; set; }
    public string? Code { get; set; }
    public string? Description { get; set; }
    public int EducationSystemId { get; set; }
    public int EducationSystemTypeId { get; set; }
    public int MajorId { get; set; }
    public int? AcademicYearId { get; set; }
    public int? BranchId { get; set; }

    // 2. Navigation properties (FK relationships)
    [ForeignKey("AcademicCohortId")]
    public virtual CAT_AcademicCohort AcademicCohort { get; set; }
    [ForeignKey("MajorId")]
    public virtual CAT_Major Major { get; set; }

    // 3. Collection navigation properties
    public virtual ICollection<ACC_TrainingPlanDetailSurcharge> TrainingPlanDetailSurcharges { get; set; }
        = new List<ACC_TrainingPlanDetailSurcharge>();
}
```

## [!] Try-Catch Pattern (Controller)

```csharp
[HttpGet]
public IActionResult GetById(int id)
{
    try
    {
        var entity = _service.GetById(id);
        if (entity == null)
            return NotFound(_localizer["..._NotFound"].Value);

        var dto = _mapper.Map<...>(entity);
        return Ok(dto);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error message.");
        return StatusCode(StatusCodes.Status500InternalServerError,
            _localizer["..._Error"].Value);
    }
}
```
