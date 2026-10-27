# UserDocument

**Bảng:** `UserDocuments`  
**Entity source:** [`UserDocument.cs`](../../../Presentation.Models/Models/Core/UserDocument.cs)  
**Base type:** `BaseEntity`

## Chức năng

Tài liệu hồ sơ người dùng/giảng viên.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `ApplicationTypeId` | `ApplicationTypeId` | `int` | `integer` | Không | — | Loại hồ sơ/yêu cầu giảng viên. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `FileName` | `FileName` | `string` | `varchar(255)` | Có | — | Tên file. |
| `FileUrl` | `FileUrl` | `string` | `varchar(1000)` | Có | — | URL file. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |
| `UploadedAt` | `UploadedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tải lên. |
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `ApplicationTypeId` | `CAT_InstructorApplicationRequirements` | `Id` | `ApplicationType` | N:1 | `Restrict` |
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Cascade` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_UserDocuments_ApplicationTypeId` | `ApplicationTypeId` | Không | — |
| `IX_UserDocuments_Status` | `Status` | Không | — |
| `IX_UserDocuments_UserId` | `UserId` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
