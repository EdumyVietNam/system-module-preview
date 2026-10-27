# Exam

**Bảng:** `Exams`  
**Entity source:** [`Exam.cs`](../../../Presentation.Models/Models/Core/Exam.cs)  
**Base type:** `BaseEntity`

## Chức năng

Đề thi gắn course/lesson hoặc bán độc lập.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `BusinessStatus` | `BusinessStatus` | `BusinessStatus` | `integer` | Không | — | Trạng thái vòng đời nghiệp vụ. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CourseId` | `CourseId` | `int?` | `integer` | Có | — | Khóa học liên quan. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `CreatorId` | `CreatorId` | `string` | `varchar(36)` | Không | — | Người tạo nội dung. |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `DurationMinutes` | `DurationMinutes` | `int` | `integer` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `ExamCategoryId` | `ExamCategoryId` | `int?` | `integer` | Có | — | Danh mục đề thi. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `LessonId` | `LessonId` | `int?` | `integer` | Có | — | Bài học liên quan. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `PassingScore` | `PassingScore` | `decimal?` | `numeric(18,2)` | Có | — | Điểm đạt. |
| `Price` | `Price` | `decimal` | `numeric(18,2)` | Không | — | Giá niêm yết. |
| `PromotionPrice` | `PromotionPrice` | `decimal?` | `numeric(18,2)` | Có | — | Giá khuyến mãi. |
| `QuestionsPerAttempt` | `QuestionsPerAttempt` | `int` | `integer` | Không | DB: `10` | Số câu rút cho mỗi lượt thi. |
| `ReviewNote` | `ReviewNote` | `string` | `text` | Có | — | Ghi chú duyệt. |
| `ReviewedAt` | `ReviewedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm duyệt. |
| `ReviewedBy` | `ReviewedBy` | `string` | `varchar(36)` | Có | — | Người duyệt. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `SubmittedAt` | `SubmittedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm gửi duyệt. |
| `ThumbnailUrl` | `ThumbnailUrl` | `string` | `varchar(500)` | Có | — | URL ảnh đại diện. |
| `Title` | `Title` | `string` | `varchar(255)` | Không | — | Tiêu đề. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `CourseId` | `Courses` | `Id` | `Course` | N:1 | `SetNull` |
| `CreatorId` | `AspNetUsers` | `Id` | `Creator` | N:1 | `Restrict` |
| `ExamCategoryId` | `CAT_ExamCategories` | `Id` | `ExamCategory` | N:1 | `SetNull` |
| `LessonId` | `Lessons` | `Id` | `Lesson` | N:1 | `SetNull` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_Exams_CourseId` | `CourseId` | Không | — |
| `IX_Exams_CreatorId` | `CreatorId` | Không | — |
| `IX_Exams_ExamCategoryId` | `ExamCategoryId` | Không | — |
| `IX_Exams_LessonId` | `LessonId` | Có | — |
| `IX_Exams_Status` | `Status` | Không | — |

### Check constraint

| Tên | Điều kiện |
|---|---|
| `CK_Exams_PassingScore_Range` | `"PassingScore" IS NULL OR ("PassingScore" >= 0 AND "PassingScore" <= 10)` |
| `CK_Exams_QuestionsPerAttempt_Positive` | `"QuestionsPerAttempt" > 0` |

## Ghi chú audit

- `LessonId` là quan hệ 1:1 tùy chọn; `QuestionsPerAttempt > 0` và `PassingScore` nằm trong 0..10.
- Kế thừa `BaseEntity`; `CreatedAt`/`UpdatedAt` được cập nhật bởi `ApplicationDbContext.SaveChangesAsync`.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
