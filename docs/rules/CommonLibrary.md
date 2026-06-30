# Common Library Standards

## [!] Presentation.Common — Structure

```
Presentation.Common/
├── Attributes/
│   ├── SwaggerExclude.cs
│   └── DefaultValueSchemaFilter.cs
├── Helper/
│   └── ExportFile/
│       ├── FileNameHelper.cs
│       └── MimeTypes.cs
├── Interfaces/
│   └── ITreeNode.cs
├── SwaggerFilter/
│   └── SwaggerExcludePropertySchemaFilter.cs
├── Constant.cs
└── Presentation.Common.csproj
```

## [!] CommonConstant Class

```csharp
namespace Presentation.Common
{
    public static class CommonConstant
    {
        public static string DefaultConnection = "";
        public static string OldEduXConnection = "";

        // MD5 hash helper
        public static string HashMD5(string input) { ... }

        // Build tree menu (recursive)
        public static void BuildMenuTree<T>(T parent, List<T> allMenus) where T : ITreeNode<T> { ... }

        // Build translation model for multi-language
        public static void BuildTranslationModel<T, VM>(T entity, VM viewModel) where T : class where VM : class { ... }

        // Render translate fields by language
        public static void RenderTranslateFields<VM>(VM viewModel, string language = "vi") where VM : class { ... }
    }
}
```

## [!] Enum Definitions

All enums consolidated in `Constant.cs`:

| Enum | Values | Mục đích |
|------|--------|----------|
| `GenderEnum` | Unknown=0, Men=1, Women=2 | Giới tính |
| `UserStatusEnum` | Active=1, Inactive=0, Locked=2, Deleted=-1 | User status |
| `GeneralEnum` | Deleted=-1, InActive=0, Active=1 | General status (soft delete) |
| `CountryCityEnum` | Continent=0, Country=1, City=2, District=3, Ward=4 | Địa chỉ |
| `PaymentStatusEnum` | Pending=0, PartPaid=1, Paid=2, Failed=3, Refunded=4, Cancelled=5 | Payment |
| `PaymentMethodEnum` | Cash=0, BankTransfer=1, EWallet=2, CreditCard=3, OnlinePaymentGateway=4 | Payment method |
| `StudyModeEnum` | Onsite=1, Online=2, Extracurricular=3 | Study mode |
| `LecturerStatusEnum` | Active=1, InActive=0, Retired=2, OnLeave=3 | Lecturer |
| `CourseSubjectTypeEnum` | Theory=1, Practice=2, SelfStudy=3 | Subject type |
| `ClassSectionStatusEnum` | Planning=1, ..., Cancelled=5 | Class section |

## [!] ITreeNode Interface

```csharp
public interface ITreeNode<T>
{
    int Id { get; set; }
    int? ParentId { get; set; }
    List<T> Children { get; set; }
}
```

## [!] SwaggerExcludeAttribute

```csharp
[AttributeUsage(AttributeTargets.Property)]
public class SwaggerExcludeAttribute : Attribute { }
```

## [!] CommonLibrary DLLs (External)

Thư mục `CommonLibrary/` chứa các DLL dùng chung:
- `GeneralCommon.dll` — Common functions (NonUnicode, ApplyChanges, etc.)
- `GeneralExtensions.dll` — Implementations (SecurityContextAccessor, CacheMemoryManager)
- `RestSharp.dll` — HTTP client

## [!] ITreeNode Usage

Tree structure cho entity có ParentId:

```csharp
public class CUR_CurriculumFrameworkDetail : BaseEntity, ITreeNode<CUR_CurriculumFrameworkDetail>
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public List<CUR_CurriculumFrameworkDetail> Children { get; set; }

    // Build tree
    var tree = CommonConstant.BuildMenuTree(parent, allNodes);
}
```

## [!] Placement Rules for Common Items

| Item | Đặt tại |
|------|---------|
| Shared enums | `Presentation.Common/Constant.cs` |
| Global constants | `Presentation.Common/Constant.cs` |
| Custom attributes | `Presentation.Common/Attributes/` |
| Swagger filters | `Presentation.Common/SwaggerFilter/` |
| Shared interfaces | `Presentation.Common/Interfaces/` |
| Helper classes | `Presentation.Common/Helper/` |
| External DLL references | `CommonLibrary/` |
