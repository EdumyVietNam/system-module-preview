# Resource

**Bảng:** `Resources`  
**Entity source:** [`Resource.cs`](../../../Presentation.Models/Models/Core/Resource.cs)  
**Base type:** `BaseEntity`

## Chức năng

Tài liệu/URL của một lesson.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `DocumentTypeId` | `DocumentTypeId` | `int?` | `integer` | Có | — | Loại tài liệu. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `LessonId` | `LessonId` | `int` | `integer` | Không | — | Bài học liên quan. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `Title` | `Title` | `string` | `varchar(255)` | Không | — | Tiêu đề. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |
| `Url` | `Url` | `string` | `varchar(1000)` | Không | — | URL tài nguyên. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `DocumentTypeId` | `CAT_DocumentTypes` | `Id` | `DocumentType` | N:1 | `SetNull` |
| `LessonId` | `Lessons` | `Id` | `Lesson` | N:1 | `Cascade` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_Resources_DocumentTypeId` | `DocumentTypeId` | Không | — |
| `IX_Resources_LessonId` | `LessonId` | Có | — |

## Ghi chú audit

- Quan hệ 1:1 với `Lesson`, enforced bởi unique index trên `LessonId`; xóa lesson cascade.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
