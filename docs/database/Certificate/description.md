# Certificate

**Bảng:** `Certificates`  
**Entity source:** [`Certificate.cs`](../../../Presentation.Models/Models/Core/Certificate.cs)  
**Base type:** `BaseEntity`

## Chức năng

Chứng chỉ của người dùng gắn với khóa học hoặc đề thi.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `CertificateNumber` | `CertificateNumber` | `string` | `varchar(50)` | Có | — | Số chứng chỉ duy nhất. |
| `CertificateUrl` | `CertificateUrl` | `string` | `varchar(1000)` | Có | — | URL chứng chỉ. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CourseId` | `CourseId` | `int?` | `integer` | Có | — | Khóa học liên quan. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `ExamId` | `ExamId` | `int?` | `integer` | Có | — | Đề thi liên quan. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `IssuedAt` | `IssuedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm cấp. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `CourseId` | `Courses` | `Id` | `Course` | N:1 | `SetNull` |
| `ExamId` | `Exams` | `Id` | `Exam` | N:1 | `SetNull` |
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Cascade` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_Certificates_CertificateNumber` | `CertificateNumber` | Có | — |
| `IX_Certificates_CourseId` | `CourseId` | Không | — |
| `IX_Certificates_ExamId` | `ExamId` | Không | — |
| `IX_Certificates_UserId` | `UserId` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
