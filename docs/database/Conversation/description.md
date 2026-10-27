# Conversation

**Bảng:** `Conversations`  
**Entity source:** [`Conversation.cs`](../../../Presentation.Models/Models/Core/Conversation.cs)  
**Base type:** `BaseEntity`

## Chức năng

Phòng hỏi đáp giữa student, instructor và course.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CourseId` | `CourseId` | `int` | `integer` | Không | — | Khóa học liên quan. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `InstructorId` | `InstructorId` | `string` | `varchar(36)` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `LastMessageAt` | `LastMessageAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm tin nhắn cuối. |
| `LastMessageSnippet` | `LastMessageSnippet` | `string` | `varchar(500)` | Có | — | Đoạn trích tin nhắn cuối. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `StudentId` | `StudentId` | `string` | `varchar(36)` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `CourseId` | `Courses` | `Id` | `Course` | N:1 | `Restrict` |
| `InstructorId` | `AspNetUsers` | `Id` | `Instructor` | N:1 | `Restrict` |
| `StudentId` | `AspNetUsers` | `Id` | `Student` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_Conversations_CourseId` | `CourseId` | Không | — |
| `IX_Conversations_InstructorId` | `InstructorId` | Không | — |
| `IX_Conversations_LastMessageAt` | `LastMessageAt` | Không | — |
| `IX_Conversations_StudentId_InstructorId_CourseId` | `StudentId, InstructorId, CourseId` | Có | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
