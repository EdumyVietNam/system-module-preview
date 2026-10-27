# ExamAttempt

**Bảng:** `ExamAttempts`  
**Entity source:** [`ExamAttempt.cs`](../../../Presentation.Models/Models/Core/ExamAttempt.cs)  
**Base type:** `BaseEntity`

## Chức năng

Lịch sử một lượt làm bài và kết quả chấm.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `ExamId` | `ExamId` | `int` | `integer` | Không | — | Đề thi liên quan. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `PassingScoreSnapshot` | `PassingScoreSnapshot` | `decimal?` | `numeric(18,2)` | Có | — | Ảnh chụp điểm đạt tại lúc bắt đầu. |
| `Score` | `Score` | `decimal?` | `numeric(18,2)` | Có | — | Điểm số. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `StartAt` | `StartAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm bắt đầu. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `SubmitAt` | `SubmitAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm nộp. |
| `TotalCorrect` | `TotalCorrect` | `int?` | `integer` | Có | — | Số câu đúng. |
| `TotalQuestions` | `TotalQuestions` | `int?` | `integer` | Có | — | Tổng số câu. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `ExamId` | `Exams` | `Id` | `Exam` | N:1 | `Cascade` |
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_ExamAttempts_ExamId` | `ExamId` | Không | — |
| `IX_ExamAttempts_UserId` | `UserId` | Không | — |

### Check constraint

| Tên | Điều kiện |
|---|---|
| `CK_ExamAttempts_PassingScoreSnapshot_Range` | `"PassingScoreSnapshot" IS NULL OR ("PassingScoreSnapshot" >= 0 AND "PassingScoreSnapshot" <= 10)` |
| `CK_ExamAttempts_Score_Range` | `"Score" IS NULL OR ("Score" >= 0 AND "Score" <= 10)` |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
