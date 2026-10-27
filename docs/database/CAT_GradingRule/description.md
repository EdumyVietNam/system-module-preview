# CAT_GradingRule

**Bảng:** `CAT_GradingRules`  
**Entity source:** [`CAT_GradingRule.cs`](../../../Presentation.Models/Models/CAT_GradingRule.cs)  
**Base type:** `BaseEntity`

## Chức năng

Danh mục quy tắc đạt/rớt theo khoảng điểm.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `IsPass` | `IsPass` | `bool` | `boolean` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `MaxScore` | `MaxScore` | `decimal` | `numeric(5,2)` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `MinScore` | `MinScore` | `decimal` | `numeric(5,2)` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

Không có foreign key được cấu hình trong EF model.


## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_CAT_GradingRules_Code` | `Code` | Có | — |
| `IX_CAT_GradingRules_Name` | `Name` | Không | — |
| `IX_CAT_GradingRules_Status` | `Status` | Không | — |

### Check constraint

| Tên | Điều kiện |
|---|---|
| `CK_CAT_GradingRules_ScoreRange` | `"MinScore" <= "MaxScore"` |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
