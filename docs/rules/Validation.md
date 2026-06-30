# Validation Standards

## [!] Validation Approach

SystemManagementModule sử dụng hai lớp validation:

1. **ModelState Validation** — kiểm tra `[Required]`, `[Range]`, v.v. trong controller action
2. **FluentValidation** — package đã thêm (FluentValidation.AspNetCore) nhưng chưa cấu hình

## [!] ModelState Validation Pattern

```csharp
[HttpPost]
public async Task<IActionResult> Create([FromBody] AccTrainingPlanCreate createVM)
{
    if (!ModelState.IsValid)
        return BadRequest(ModelState);

    // Business logic...
}
```

## [!] DataAnnotations trong DTO

```csharp
public class AccTrainingPlanCreate : BaseVM
{
    [Required]
    public int EducationSystemId { get; set; }

    [Required]
    public int EducationSystemTypeId { get; set; }

    [Required]
    public int MajorId { get; set; }

    public string? Name { get; set; }
    public string? Code { get; set; }
}
```

## [!] Business Validation Pattern

```csharp
// 1. Check null
if (entity == null) return NotFound();
if (createVM == null) return BadRequest(_localizer["..._InvalidData"].Value);

// 2. Check exist
if (academicCorhot == null)
    return BadRequest(_localizer["..._InvalidData"].Value);

// 3. Check duplicate
var isDuplicate = _service.GetMany(x => x.Code == createVM.Code && x.Status != GeneralEnum.Deleted).Any();
if (isDuplicate)
    return BadRequest(_localizer["..._Duplicate"].Value);

// 4. Check business rules
if (semesterAcademicYear.AcademicYearId != createVM.AcademicYearId)
    return BadRequest(_localizer["..._InvalidData"].Value);
```

## [!] Localized Validation Messages

```csharp
// Resource key convention: {ControllerName}_{Key}
return BadRequest(_localizer["AccTrainingPlan_Duplicate"].Value);
return BadRequest(_localizer["CurriculumFramework_NotFound"].Value);
return BadRequest(_localizer["EduClassSchedule_InvalidData"].Value);
```

## [!] Pagination Validation

```csharp
if (paginationFilter == null)
    return BadRequest(_localizer["..._InvalidPagination"].Value);

PaginationFilterHelper.EnsureDefaultStatus(paginationFilter);
```

## [!] PaginationFilterHelper

```csharp
public static class PaginationFilterHelper
{
    public static void EnsureDefaultStatus(PaginationFilter paginationFilter)
    {
        if (paginationFilter?.Condition == null) return;

        var hasStatus = paginationFilter.Condition.Keys
            .Any(key => string.Equals(key, "status", StringComparison.OrdinalIgnoreCase));

        if (hasStatus) return;

        paginationFilter.Condition["status"] = JsonConvert.SerializeObject(
            new List<int> { (int)GeneralEnum.InActive, (int)GeneralEnum.Active });
    }
}
```

## [!] FluentValidation (Future)

Khi cấu hình FluentValidation, tuân thủ:
- Mỗi DTO có một validator class riêng
- Validator đặt trong `Presentation.Models` hoặc project riêng
- Tên: `{Entity}Validator.cs`
- Đăng ký: `builder.Services.AddFluentValidation()`
