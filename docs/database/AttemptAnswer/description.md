# AttemptAnswer

**Bảng:** `AttemptAnswers`  
**Entity source:** [`AttemptAnswer.cs`](../../../Presentation.Models/Models/Core/AttemptAnswer.cs)  
**Base type:** `BaseEntity`

## Chức năng

Đáp án người dùng cho một câu hỏi trong một lượt thi.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `AttemptId` | `AttemptId` | `int` | `integer` | Không | — | Lượt làm bài liên quan. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `QuestionId` | `QuestionId` | `int` | `integer` | Không | — | Câu hỏi liên quan. |
| `SelectedOptionId` | `SelectedOptionId` | `int?` | `integer` | Có | — | Lựa chọn được chọn. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `AttemptId` | `ExamAttempts` | `Id` | `Attempt` | N:1 | `Cascade` |
| `QuestionId` | `Questions` | `Id` | `Question` | N:1 | `Restrict` |
| `SelectedOptionId` | `QuestionOptions` | `Id` | `SelectedOption` | N:1 | `SetNull` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_AttemptAnswers_QuestionId` | `QuestionId` | Không | — |
| `IX_AttemptAnswers_SelectedOptionId` | `SelectedOptionId` | Không | — |
| `IX_AttemptAnswers_AttemptId_QuestionId` | `AttemptId, QuestionId` | Có | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
