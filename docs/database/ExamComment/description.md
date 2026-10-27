# ExamComment

**Bảng:** `ExamComments`  
**Entity source:** [`ExamComment.cs`](../../../Presentation.Models/Models/Core/ExamComment.cs)  
**Base type:** `BaseEntity`

## Chức năng

Bình luận/đánh giá đề thi và reply phân cấp.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `Content` | `Content` | `string` | `text` | Không | — | Nội dung. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `ExamId` | `ExamId` | `int` | `integer` | Không | — | Đề thi liên quan. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `ParentCommentId` | `ParentCommentId` | `int?` | `integer` | Có | — | Bình luận cha. |
| `Rating` | `Rating` | `int?` | `integer` | Có | — | Điểm đánh giá. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `ExamId` | `Exams` | `Id` | `Exam` | N:1 | `Cascade` |
| `ParentCommentId` | `ExamComments` | `Id` | `ParentComment` | N:1 | `Restrict` |
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Cascade` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_ExamComments_ExamId` | `ExamId` | Không | — |
| `IX_ExamComments_ParentCommentId` | `ParentCommentId` | Không | — |
| `IX_ExamComments_UserId` | `UserId` | Không | — |
| `UX_ExamComments_UserRating` | `UserId, ExamId` | Có | ` "ParentCommentId" IS NULL AND "Rating" IS NOT NULL AND "Status" <> -1 ` |

## Ghi chú audit

- Partial unique index chỉ áp dụng cho top-level rating còn hoạt động; reply không được tính là rating độc lập.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
