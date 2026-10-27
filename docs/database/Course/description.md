# Course

**Bảng:** `Courses`  
**Entity source:** [`Course.cs`](../../../Presentation.Models/Models/Core/Course.cs)  
**Base type:** `BaseEntity`

## Chức năng

Khóa học, giá bán, creator và quy trình duyệt.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `BusinessStatus` | `BusinessStatus` | `BusinessStatus` | `integer` | Không | — | Trạng thái vòng đời nghiệp vụ. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CourseTypeId` | `CourseTypeId` | `int` | `integer` | Không | — | Loại khóa học. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `CreatorId` | `CreatorId` | `string` | `varchar(36)` | Không | — | Người tạo nội dung. |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `HasCertificate` | `HasCertificate` | `bool` | `boolean` | Không | DB: `False` | Thuộc tính nghiệp vụ của entity. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `Price` | `Price` | `decimal` | `numeric(18,2)` | Không | — | Giá niêm yết. |
| `PromotionPrice` | `PromotionPrice` | `decimal?` | `numeric` | Có | — | Giá khuyến mãi. |
| `ReviewNote` | `ReviewNote` | `string` | `varchar(2000)` | Có | — | Ghi chú duyệt. |
| `ReviewedAt` | `ReviewedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm duyệt. |
| `ReviewedBy` | `ReviewedBy` | `string` | `varchar(36)` | Có | — | Người duyệt. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `SubjectCategoryId` | `SubjectCategoryId` | `int?` | `integer` | Có | — | Danh mục môn học. |
| `SubmittedAt` | `SubmittedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm gửi duyệt. |
| `TagId` | `TagId` | `int?` | `integer` | Có | — | Tag khóa học. |
| `ThumbnailUrl` | `ThumbnailUrl` | `string` | `varchar(500)` | Có | — | URL ảnh đại diện. |
| `Title` | `Title` | `string` | `varchar(255)` | Không | — | Tiêu đề. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `CourseTypeId` | `CAT_CourseTypes` | `Id` | `CourseType` | N:1 | `Restrict` |
| `CreatorId` | `AspNetUsers` | `Id` | `Creator` | N:1 | `Restrict` |
| `SubjectCategoryId` | `CAT_SubjectCategories` | `Id` | `SubjectCategory` | N:1 | `SetNull` |
| `TagId` | `CAT_Tags` | `Id` | `Tag` | N:1 | `SetNull` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_Courses_CourseTypeId` | `CourseTypeId` | Không | — |
| `IX_Courses_CreatorId` | `CreatorId` | Không | — |
| `IX_Courses_Status` | `Status` | Không | — |
| `IX_Courses_SubjectCategoryId` | `SubjectCategoryId` | Không | — |
| `IX_Courses_TagId` | `TagId` | Không | — |

## Ghi chú audit

- Kế thừa `BaseEntity`; `CreatedAt`/`UpdatedAt` được cập nhật bởi `ApplicationDbContext.SaveChangesAsync`.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
