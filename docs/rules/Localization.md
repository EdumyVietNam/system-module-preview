# Localization Standards

## [!] Localization Setup

```csharp
// Program.cs
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Middleware pipeline
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("vi")
    .AddSupportedCultures("vi", "en")
    .AddSupportedUICultures("vi", "en");

app.UseRequestLocalization(localizationOptions);
```

## [!] Resource File Structure

```
Presentation.SystemManagement.API/
└── Resources/
    ├── {ControllerName}.en.resx
    └── {ControllerName}.vi.resx
```

- Default culture: `vi` (Vietnamese)
- Supported cultures: `vi`, `en`
- Resource path: `Resources/`

## [!] Resource File Naming

```
{ControllerName}.{culture}.resx
```

Ví dụ:
- `AccTrainingPlanController.en.resx`
- `AccTrainingPlanController.vi.resx`
- `WeatherForecastController.en.resx`
- `WeatherForecastController.vi.resx`

## [!] Resource Key Convention

```
{ControllerName}_{Key}
```

Ví dụ:
| Key | Value (en) | Value (vi) |
|-----|-----------|------------|
| `AccTrainingPlan_Error` | An error occurred | Đã xảy ra lỗi |
| `AccTrainingPlan_NotFound` | Training plan not found | Không tìm thấy kế hoạch |
| `AccTrainingPlan_Duplicate` | Duplicate training plan | Kế hoạch đào tạo đã tồn tại |
| `AccTrainingPlan_InvalidData` | Invalid data | Dữ liệu không hợp lệ |

## [!] IStringLocalizer Usage

```csharp
// [!] Inject via IStringLocalizerFactory
public {Name}Controller(IStringLocalizerFactory localizerFactory)
{
    _localizer = localizerFactory.Create("{ControllerName}",
        "Presentation.SystemManagement.API");
}

// [!] Usage in controllers
_localizer["AccTrainingPlan_Error"].Value
_localizer["AccTrainingPlan_NotFound"].Value

// [!] Usage in error responses
return NotFound(_localizer["..._NotFound"].Value);
return StatusCode(500, _localizer["..._Error"].Value);
return BadRequest(_localizer["..._InvalidData"].Value);
```

## [!] TranslationJson (Multi-language Fields)

Entity sử dụng `TranslationJson` cho multi-language field values:

```csharp
// Storage format (JSON):
{
    "vi": { "Name": "Tên tiếng Việt", "Description": "Mô tả tiếng Việt" },
    "en": { "Name": "English Name", "Description": "English Description" }
}
```

## [!] Translation Helper Methods

```csharp
// Build translation when saving
CommonConstant.BuildTranslationModel(entity, viewModel);

// Render translation when reading
CommonConstant.RenderTranslateFields(item, _securityContextAccessor.Language);
```

## [!] ViewModel Convention for Multi-language

```csharp
public class CurriculumFrameworkVM : BaseVM
{
    public string Name { get; set; } = string.Empty;     // Vietnamese (default)
    public string Name_en { get; set; } = string.Empty;  // English

    public string Description { get; set; } = string.Empty;
    public string Description_en { get; set; } = string.Empty;
}
```

Quy tắc:
- Field không hậu tố = ngôn ngữ mặc định (vi)
- Field hậu tố `_en` = tiếng Anh
- `BuildTranslationModel` tự động map `Name` + `Name_en` → `TranslationJson`
- `RenderTranslateFields` tự động gán giá trị từ `TranslationJson` vào field tương ứng

## [!] TranslationVM Model

```csharp
public class TranslationVM
{
    public Dictionary<string, string> vi { get; set; } = new();
    public Dictionary<string, string> en { get; set; } = new();
}
```
