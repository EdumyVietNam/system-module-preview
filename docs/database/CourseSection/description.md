# CourseSection

**Bảng:** `CourseSections`  
**Entity source:** [`CourseSection.cs`](../../../Presentation.Models/Models/Core/CourseSection.cs)  
**Base type:** `BaseEntity`

## Chức năng

Chương của khóa học.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `BusinessStatus` | `BusinessStatus` | `BusinessStatus` | `integer` | Không | — | Trạng thái vòng đời nghiệp vụ. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CompletedLessons` | `CompletedLessons` | `int` | `integer` | Không | — | Số bài đã hoàn thành. |
| `CourseId` | `CourseId` | `int` | `integer` | Không | — | Khóa học liên quan. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `IsRequired` | `IsRequired` | `bool` | `boolean` | Không | — | Có bắt buộc hay không. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `Order` | `Order` | `int` | `integer` | Không | — | Thứ tự. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `Title` | `Title` | `string` | `varchar(255)` | Không | — | Tiêu đề. |
| `TotalLessons` | `TotalLessons` | `int` | `integer` | Không | — | Tổng số bài học. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `CourseId` | `Courses` | `Id` | `Course` | N:1 | `Cascade` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_CourseSections_CourseId` | `CourseId` | Không | — |

## Ghi chú audit

- Kế thừa `BaseEntity`; `CreatedAt`/`UpdatedAt` được cập nhật bởi `ApplicationDbContext.SaveChangesAsync`.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
