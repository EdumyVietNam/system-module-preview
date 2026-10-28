# Database Overview — SystemManagementModule

```bash
dotnet ef database update \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API \
  --context ApplicationDbContext
```

## 1. Phạm vi và nguồn sự thật

Tài liệu này mô tả model database hiện tại của `SystemManagementModule` tại migration cuối trong repository: **`20261028033533_AllowMultipleVoucherGrants`**.

Nguồn đối chiếu theo thứ tự:

1. `Presentation.Models/Models` và `Presentation.Models/BaseEntity.cs` — entity, field, initializer và navigation.
2. `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs` — `DbSet`, Fluent API, index, FK, delete behavior và constraint.
3. `Presentation.Context/Configurations/AiModelConfiguration.cs` — schema `ai`, pgvector và mapping AI.
4. `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs` và các migration — schema đã được EF ghi nhận, migration-only SQL, index và trigger.

Phạm vi đặc tả entity là 55 lớp được EF map: `ApplicationUser` và 54 `DbSet`. Các value object `VoucherGrantRange` và `VoucherGrantPaidAmountRule` không có bảng riêng; chúng được map vào bảng `VoucherGrantRules`.

## 2. Inventory schema

| Nhóm                         | Số entity/bảng | Schema   | Ghi chú                                                  |
| ---------------------------- | -------------: | -------- | -------------------------------------------------------- |
| ASP.NET Identity             |         7 bảng | `public` | `AspNetUsers` dùng `ApplicationUser` và 6 bảng framework |
| Catalog `CAT_*`              |             12 | `public` | Danh mục phẳng hoặc cây                                  |
| Core business/operational    |             35 | `public` | Course, exam, payment, voucher, notification, chat       |
| Auth custom                  |              1 | `public` | `UserActionTokens`                                       |
| AI RAG                       |              6 | `ai`     | PostgreSQL-only, pgvector                                |
| **Tổng bảng trong snapshot** |         **61** | —        | Chưa tính `__EFMigrationsHistory`                        |
| EF migration history         |              1 | `public` | Tổng hệ thống: 62 bảng                                   |

### 2.1 Danh mục đặc tả

### Identity extension

- [`ApplicationUser`](ApplicationUser/description.md)

### Catalog entities

- [`CAT_CourseType`](CAT_CourseType/description.md)
- [`CAT_DocumentType`](CAT_DocumentType/description.md)
- [`CAT_ExamCategory`](CAT_ExamCategory/description.md)
- [`CAT_GradingRule`](CAT_GradingRule/description.md)
- [`CAT_InstructorApplicationRequirement`](CAT_InstructorApplicationRequirement/description.md)
- [`CAT_Level`](CAT_Level/description.md)
- [`CAT_NotificationType`](CAT_NotificationType/description.md)
- [`CAT_Occupation`](CAT_Occupation/description.md)
- [`CAT_Province`](CAT_Province/description.md)
- [`CAT_SubjectCategory`](CAT_SubjectCategory/description.md)
- [`CAT_Tag`](CAT_Tag/description.md)
- [`CAT_VoucherType`](CAT_VoucherType/description.md)

### AI RAG entities

- [`AiCourseIndex`](AiCourseIndex/description.md)
- [`AiChunk`](AiChunk/description.md)
- [`AiReindexJob`](AiReindexJob/description.md)

### Auth custom

- [`UserActionToken`](UserActionToken/description.md)

### Core business and operational entities

- [`Article`](Article/description.md)
- [`AttemptAnswer`](AttemptAnswer/description.md)
- [`AttemptQuestion`](AttemptQuestion/description.md)
- [`Certificate`](Certificate/description.md)
- [`ChatMessage`](ChatMessage/description.md)
- [`Conversation`](Conversation/description.md)
- [`Course`](Course/description.md)
- [`CourseComment`](CourseComment/description.md)
- [`CourseSection`](CourseSection/description.md)
- [`Enrollment`](Enrollment/description.md)
- [`EnrollmentSectionCompletion`](EnrollmentSectionCompletion/description.md)
- [`Exam`](Exam/description.md)
- [`ExamAttempt`](ExamAttempt/description.md)
- [`ExamComment`](ExamComment/description.md)
- [`ExamEnrollment`](ExamEnrollment/description.md)
- [`ExamQuestion`](ExamQuestion/description.md)
- [`InstructorRequest`](InstructorRequest/description.md)
- [`Lesson`](Lesson/description.md)
- [`Notification`](Notification/description.md)
- [`NotificationOutbox`](NotificationOutbox/description.md)
- [`PaymentOrder`](PaymentOrder/description.md)
- [`PaymentOrderItem`](PaymentOrderItem/description.md)
- [`PaymentTransaction`](PaymentTransaction/description.md)
- [`Question`](Question/description.md)
- [`QuestionOption`](QuestionOption/description.md)
- [`Resource`](Resource/description.md)
- [`UserDocument`](UserDocument/description.md)
- [`UserNotification`](UserNotification/description.md)
- [`UserVoucher`](UserVoucher/description.md)
- [`Video`](Video/description.md)
- [`Voucher`](Voucher/description.md)
- [`VoucherGrantCampaign`](VoucherGrantCampaign/description.md)
- [`VoucherGrantRules`](VoucherGrantRules/description.md)
- [`VoucherGrantCampaignResult`](VoucherGrantCampaignResult/description.md)
- [`VoucherUsage`](VoucherUsage/description.md)

## 3. Quy ước model dùng chung

### 3.1 `BaseEntity`

Các entity kế thừa `BaseEntity` có `Id` integer identity, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt` và `Status`. Đây là các field dùng chung ở C#; không mặc nhiên có PostgreSQL `DEFAULT`. `ApplicationDbContext.SaveChangesAsync` cập nhật `CreatedAt` khi thêm và `UpdatedAt` khi thêm/sửa cho `BaseEntity` và `ApplicationUser`.

`Status` dùng `GeneralStatus`: `Deleted = -1`, `InActive = 0`, `Active = 1`. Hiện tại `ApplicationDbContext` **không cấu hình `HasQueryFilter`**; việc loại bản ghi soft-delete phụ thuộc query/repository/service.

### 3.2 Identity

`ApplicationUser` map tới `AspNetUsers` và mở rộng `IdentityUser` bằng hồ sơ, `GoogleId`, audit/status và FK tới `CAT_Province`, `CAT_Occupation`, `CAT_Level`. Sáu bảng Identity framework còn lại là `AspNetRoles`, `AspNetRoleClaims`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetUserRoles`, `AspNetUserTokens`.

### 3.3 PostgreSQL provider

- Entity AI chỉ được map khi provider là PostgreSQL; SQLite/InMemory bỏ qua ba entity AI.
- AI dùng schema `ai`, tên cột snake_case và `vector(768)`.
- Enum nghiệp vụ thông thường lưu dạng integer; enum AI lưu lowercase string theo `AiModelConfiguration`.
- Kiểu JSON dùng `jsonb` cho AI rules/template/changes; payload webhook thanh toán là `text`.
- Thời gian được map `timestamp with time zone`; code khởi tạo dùng UTC.

## 4. Quan hệ và invariant chính

- Cây catalog: `CAT_ExamCategory`, `CAT_SubjectCategory`, `CAT_Province`, `CAT_Occupation` tự tham chiếu qua `ParentId`, delete `NoAction`.
- Course tree: `Course -> CourseSection -> Lesson`; các nội dung `Video`, `Resource`, `Article` là 1:1 với `Lesson` qua unique `LessonId` và cascade khi xóa lesson.
- Exam: creator `Restrict`, course/category/lesson tùy chọn `SetNull`; `ExamQuestion` là bảng nối composite PK và cả hai FK đều `Restrict` trong runtime model.
- Enrollment: `Enrollment` PK `(UserId, CourseId)`; `ExamEnrollment` PK `(UserId, ExamId)`; user `Restrict`, course/exam `Cascade`, payment order `SetNull`.
- Payment/voucher: `PaymentOrder` giữ snapshot checkout; `PaymentOrderItem` dùng `(PaymentOrderId, ItemType, ItemId)` và không có FK polymorphic tới sản phẩm; voucher usage là ledger reserve/consume/release.
- Notification/chat: `UserNotification` là bảng nối composite; `Conversation` có unique `(StudentId, InstructorId, CourseId)` và course FK `Restrict`; `ChatMessage` cascade theo conversation.
- AI: generation có composite key `(CourseId, GenerationId)`; chunks/jobs cascade theo generation và không tạo business FK tới source IDs.

## 5. Index, constraint và migration-only object

Các đặc tả entity liệt kê index thực tế từ runtime model. Những điểm cần chú ý:

- Catalog có unique `Code`, cùng index `Name`/`Status`; tree catalog có thêm `ParentId`.
- Feedback có partial unique index `UX_CourseComments_UserRating` và `UX_ExamComments_UserRating`, chỉ áp dụng top-level rating còn hoạt động.
- `PaymentOrders` có partial unique `(UserId, RequestId)` khi `RequestId` khác null.
- Voucher có check quota/amount và migration tạo thêm expression unique index `IX_Vouchers_Code_Normalized` trên `UPPER(BTRIM(Code))`; index này không nằm trong EF snapshot.
- `NotificationOutbox` có partial index lấy hàng chưa giao và trigger `TR_NotificationOutbox_Notify` phát PostgreSQL `NOTIFY` sau insert.
- AI có check status/dimension/source, partial unique active generation và unique in-progress reindex job.

## 6. Audit hiện trạng

| Mức        | Phát hiện                                                                                                                                   | Bằng chứng                                                                                                     |
| ---------- | ------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------- |
| Cao        | Migration đơn giản hóa campaign, tách rules sang bảng riêng và loại bỏ mô hình worker đã được tạo nhưng chưa áp dụng vào database thật. | `20261027031816_SimplifyVoucherGrantCampaignSchema` (SQL idempotent), `20261027075554_RefactorVoucherGrantRules`; cần review SQL và chạy theo quy trình release. |
| Trung bình | Overview cũ ghi 48 bảng/41 DbSet và thiếu AI, voucher grant, payment item, completion, outbox.                                              | Đối chiếu 54 `DbSet`, 55 entity EF và 61 bảng snapshot.                                                        |
| Trung bình | Một số tài liệu cũ ghi sai delete behavior/index, gồm `ExamQuestion`, `UserVoucher`, `Conversation.Course`, `ChatMessage`.                  | Đối chiếu Fluent API và snapshot hiện tại.                                                                     |
| Trung bình | Tài liệu cũ mô tả global query filter nhưng code hiện tại không có `HasQueryFilter`.                                                        | `ApplicationDbContext.cs` không chứa cấu hình query filter.                                                    |
| Thấp       | Một số index/trigger được tạo bằng SQL migration nên không thể suy ra chỉ từ EF snapshot.                                                   | `AddUniqueFeedbackRatings`, `AddNotificationOutboxWakeup`, `AddVoucherGrantSchema`.                            |

Migration mới chỉ được tạo trong repository; chưa áp dụng vào database thật. Trạng thái database triển khai thực tế chưa được xác nhận từ live database.

## 7. Migration và vận hành

```bash
dotnet ef migrations list \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API \
  --context ApplicationDbContext

dotnet ef migrations has-pending-model-changes \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API \
  --context ApplicationDbContext

dotnet ef database update \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API \
  --context ApplicationDbContext
```

Migration không được áp dụng tự động khi API khởi động. Trước khi cập nhật database thật, cần kiểm tra migration history, review SQL và backup.

## 8. Kiểm tra tài liệu

- 55 entity phải có đúng một `docs/database/<EntityName>/description.md`.
- Mỗi file phải có chức năng, cột, khóa, quan hệ/delete behavior, index, constraint và audit note.
- Khi model hoặc migration thay đổi, cập nhật đặc tả entity tương ứng và inventory trong file này.
