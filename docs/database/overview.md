# Database Operations - Entity Framework Core

> **Module:** SystemManagementModule
> **Phiên bản:** 2.1.0
> **ORM:** Entity Framework Core 8.0 + PostgreSQL (Npgsql.EntityFrameworkCore.PostgreSQL)
> **Identity:** ASP.NET Core Identity + Identity.EntityFrameworkCore 8.0.11

---

## Mục lục

1. [Tổng quan](#1-tổng-quan)
2. [Cấu hình & Đăng ký DbContext](#2-cấu-hình--đăng-ký-dbcontext)
3. [Entity Models](#3-entity-models)
4. [Relationships & Mapping](#4-relationships--mapping)
5. [ApplicationDbContext](#5-applicationdbcontext)
6. [Migrations](#6-migrations)
7. [Repository Pattern](#7-repository-pattern)
8. [Generic Service Pattern](#8-generic-service-pattern)
9. [Soft Delete](#9-soft-delete)
10. [Audit Trail (SaveChanges)](#10-audit-trail-savechanges)
11. [AutoMapper & Projection](#11-automapper--projection)
12. [Dependency Injection](#12-dependency-injection)
13. [Thao tác CRUD cơ bản](#13-thao-tác-crud-cơ-bản)

---

## 1. Tổng quan

SystemManagementModule sử dụng **Entity Framework Core 8** với **PostgreSQL** qua provider **Npgsql.EntityFrameworkCore.PostgreSQL**.

Kiến trúc database được chia làm 6 phần:

| Phần                         | Công nghệ             | Số bảng | Mục đích                                                                                                       |
| ---------------------------- | --------------------- | ------- | -------------------------------------------------------------------------------------------------------------- |
| **Identity tables**          | ASP.NET Core Identity | 7       | Quản lý user, role, login, claim, token                                                                        |
| **Catalog tables (CAT\_\*)** | Entity Framework Core | 12      | Danh mục dùng chung cho toàn hệ thống (bao gồm NotificationType)                                               |
| **Core business tables**     | Entity Framework Core | 28      | Khóa học, bài học, đề thi, câu hỏi, ghi danh, voucher, thanh toán, chứng chỉ, bình luận, thông báo, trò chuyện |
| **Custom table**             | Entity Framework Core | 1       | `UserActionTokens` — token cho refresh/verify/reset                                                            |

**Tổng cộng:** 48 bảng (7 Identity + 12 CAT + 28 core business + 1 UserActionToken + 1 `__EFMigrationsHistory`)

**Các project liên quan:**

| Project                   | Vai trò                                              |
| ------------------------- | ---------------------------------------------------- |
| `Presentation.Models`     | Entity models, BaseEntity, interfaces                |
| `Presentation.Context`    | DbContext (`ApplicationDbContext`), Migrations, DTOs |
| `Presentation.Repository` | Generic Repository + 17 Custom Repositories          |
| `Presentation.Services`   | Generic EntityServices + Business Services           |
| `Presentation.Common`     | Constants, Enums, Jobs, Utilities                    |
| `Presentation.Extensions` | Autofac modules, AutoMapper, Middlewares             |

---

## 2. Cấu hình & Đăng ký DbContext

### 2.1 Connection String

File: `Presentation.SystemManagement.API/appsettings.json`

```json
{
    "ConnectionStrings": {
        "DbConnection": "Host=db.nhathungdev.site;Port=5432;Database=lxctpfwi_edumy_master;Username=...;Password=...;"
    }
}
```

### 2.2 Đăng ký trong Program.cs

```csharp
var connectionString = builder.Configuration.GetConnectionString("DbConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});
```

### 2.3 Đăng ký Identity

```csharp
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();
```

---

## 3. Entity Models

### 3.1 BaseEntity

File: `Presentation.Models/BaseEntity.cs`

```csharp
public class BaseEntity : IBaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column(TypeName = "varchar(50)")]
    public string? Code { get; set; } = string.Empty;

    [Column(TypeName = "varchar(255)")]
    public string? Name { get; set; } = string.Empty;

    [Column(TypeName = "text")]
    public string? Description { get; set; }

    [Column(TypeName = "boolean")]
    public bool? IsDefault { get; set; } = false;

    public int? SortOrder { get; set; } = 0;

    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "varchar(255)")]
    public string? CreatedBy { get; set; } = "";

    [Column(TypeName = "timestamp with time zone")]
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

    public GeneralStatus Status { get; set; } = GeneralStatus.Active;
}
```

| Field         | Type            | Default           | Ghi chú                                    |
| ------------- | --------------- | ----------------- | ------------------------------------------ |
| `Id`          | `int`           | Auto-increment    | Khóa chính                                 |
| `Code`        | `string?`       | `""`              | Mã duy nhất (có unique index)              |
| `Name`        | `string?`       | `""`              | Tên danh mục                               |
| `Description` | `string?`       | `null`            | Mô tả (`text` trên PostgreSQL)             |
| `IsDefault`   | `bool?`         | `false`           | Có phải giá trị mặc định không             |
| `SortOrder`   | `int?`          | `0`               | Thứ tự sắp xếp                             |
| `CreatedAt`   | `DateTime`      | `DateTime.UtcNow` | Thời gian tạo (`timestamp with time zone`) |
| `CreatedBy`   | `string?`       | `""`              | Người tạo                                  |
| `UpdatedAt`   | `DateTime?`     | `DateTime.UtcNow` | Thời gian cập nhật                         |
| `Status`      | `GeneralStatus` | `Active`          | Soft delete enum                           |

### 3.2 ApplicationUser

File: `Presentation.Models/Models/ApplicationUser.cs`

Kế thừa từ `IdentityUser` — bảng `AspNetUsers`.

```csharp
[Index(nameof(GoogleId), IsUnique = true)]
[Index(nameof(CreatedAt))]
public class ApplicationUser : IdentityUser
{
    // Profile
    public string FullName { get; set; } = "Guest";
    public string? AvatarUrl { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public string? Address { get; set; }

    // Authentication
    public string? GoogleId { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? LastLoginAt { get; set; }

    // Audit
    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? UpdatedAt { get; set; }
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;

    // FK to Province, Occupation, Level
    public int? ProvinceId { get; set; }
    public int? OccupationId { get; set; }
    public int? LevelId { get; set; }

    // Navigation properties
    [InverseProperty("User")]
    public virtual ICollection<UserActionToken> ListUserActionToken { get; set; }
    [InverseProperty(nameof(Course.Creator))]
    public virtual ICollection<Course> CreatedCourses { get; set; }
    [InverseProperty(nameof(Exam.Creator))]
    public virtual ICollection<Exam> CreatedExams { get; set; }
    [InverseProperty(nameof(Question.Creator))]
    public virtual ICollection<Question> CreatedQuestions { get; set; }
    [InverseProperty(nameof(Enrollment.User))]
    public virtual ICollection<Enrollment> Enrollments { get; set; }
    [InverseProperty(nameof(ExamAttempt.User))]
    public virtual ICollection<ExamAttempt> ExamAttempts { get; set; }
    [InverseProperty(nameof(ExamEnrollment.User))]
    public virtual ICollection<ExamEnrollment> ExamEnrollments { get; set; }
    [InverseProperty(nameof(UserDocument.User))]
    public virtual ICollection<UserDocument> UserDocuments { get; set; }
    [InverseProperty(nameof(InstructorRequest.User))]
    public virtual ICollection<InstructorRequest> InstructorRequests { get; set; }
    [InverseProperty(nameof(UserVoucher.User))]
    public virtual ICollection<UserVoucher> UserVouchers { get; set; }
    [InverseProperty(nameof(Certificate.User))]
    public virtual ICollection<Certificate> Certificates { get; set; }
    [InverseProperty(nameof(CourseComment.User))]
    public virtual ICollection<CourseComment> CourseComments { get; set; }
    [InverseProperty(nameof(ExamComment.User))]
    public virtual ICollection<ExamComment> ExamComments { get; set; }
    [InverseProperty(nameof(UserNotification.User))]
    public virtual ICollection<UserNotification> UserNotifications { get; set; }
    [InverseProperty(nameof(Conversation.Student))]
    public virtual ICollection<Conversation> StudentConversations { get; set; }
    [InverseProperty(nameof(Conversation.Instructor))]
    public virtual ICollection<Conversation> InstructorConversations { get; set; }
    [InverseProperty(nameof(ChatMessage.Sender))]
    public virtual ICollection<ChatMessage> SentMessages { get; set; }
}
```

### 3.3 UserActionToken

File: `Presentation.Models/Models/UserActionToken.cs`

Kế thừa từ `BaseEntity` — bảng `UserActionTokens`.

```csharp
[Table("UserActionTokens")]
[Index(nameof(TokenHash), IsUnique = true)]
public class UserActionToken : BaseEntity
{
    public string UserId { get; set; } = null!;
    public string TokenHash { get; set; } = null!;
    public string Email { get; set; } = null!;
    public TokenType Type { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime ExpiresAt { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? UsedAt { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;
}
```

### 3.4 Catalog Entities (CAT\_\*)

12 entity danh mục, tất cả đều kế thừa `BaseEntity`. Chia làm 2 loại:

#### Tree entities (có cấu trúc cây — self-referencing FK)

| Entity                | Bảng                    | FK cha     | Ghi chú                                  |
| --------------------- | ----------------------- | ---------- | ---------------------------------------- |
| `CAT_ExamCategory`    | `CAT_ExamCategories`    | `ParentId` | Phân loại đề thi (kết nối N:1 với Exams) |
| `CAT_SubjectCategory` | `CAT_SubjectCategories` | `ParentId` | Phân loại môn học                        |
| `CAT_Province`        | `CAT_Provinces`         | `ParentId` | Địa bàn hành chính (Tỉnh → Huyện → Xã)   |
| `CAT_Occupation`      | `CAT_Occupations`       | `ParentId` | Ngành nghề (cấp cha → cấp con)           |

```csharp
// Ví dụ: CAT_ExamCategory
[Table("CAT_ExamCategories")]
public class CAT_ExamCategory : BaseEntity
{
    public int? ParentId { get; set; }

    [ForeignKey(nameof(ParentId))]
    public virtual CAT_ExamCategory? Parent { get; set; }

    [InverseProperty(nameof(Parent))]
    public virtual ICollection<CAT_ExamCategory> Children { get; set; }
        = new List<CAT_ExamCategory>();

    [InverseProperty(nameof(Exam.ExamCategory))]
    public virtual ICollection<Exam> Exams { get; set; } = new List<Exam>();
}
```

#### Flat entities (không phân cấp)

| Entity                                 | Bảng                                    | Ghi chú                                                  |
| -------------------------------------- | --------------------------------------- | -------------------------------------------------------- |
| `CAT_CourseType`                       | `CAT_CourseTypes`                       | Loại khóa học (Online, Offline, Hybrid)                  |
| `CAT_DocumentType`                     | `CAT_DocumentTypes`                     | Loại tài liệu (PDF, Video, Link)                         |
| `CAT_VoucherType`                      | `CAT_VoucherTypes`                      | Loại voucher (Giảm giá, Tặng kèm)                        |
| `CAT_Tag`                              | `CAT_Tags`                              | Thẻ gắn cho khóa học/bài viết                            |
| `CAT_InstructorApplicationRequirement` | `CAT_InstructorApplicationRequirements` | Yêu cầu khi đăng ký giảng viên                           |
| `CAT_Level`                            | `CAT_Levels`                            | Trình độ học vấn (Cử nhân, Thạc sĩ, ...)                 |
| `CAT_GradingRule`                      | `CAT_GradingRules`                      | Thang điểm (kèm check constraint `MinScore <= MaxScore`) |
| `CAT_NotificationType`                 | `CAT_NotificationTypes`                 | Loại thông báo (Icon, Color)                             |

```csharp
// Ví dụ: CAT_GradingRule (có check constraint)
[Table("CAT_GradingRules")]
public class CAT_GradingRule : BaseEntity
{
    [Column(TypeName = "decimal(5,2)")]
    public decimal MinScore { get; set; } = 0;

    [Column(TypeName = "decimal(5,2)")]
    public decimal MaxScore { get; set; } = 10;

    [Column(TypeName = "boolean")]
    public bool IsPass { get; set; } = false;
}
```

### 3.5 Core Business Entities

28 entity nghiệp vụ chính, định nghĩa trong `Presentation.Models/Models/Core/`. Chia thành các nhóm:

#### Khóa học (Course / Section / Lesson)

| Entity          | Bảng             | FK                                                                                      | Ghi chú                                                                                           |
| --------------- | ---------------- | --------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------- |
| `Course`        | `Courses`        | → `CAT_CourseTypes`, → `AspNetUsers` (Creator), → `CAT_Tags`, → `CAT_SubjectCategories` | Khóa học: Title, Price, PromotionPrice, ThumbnailUrl, `BusinessStatus`                            |
| `CourseSection` | `CourseSections` | → Courses (Cascade)                                                                     | Chương khóa học: Title, Order, `IsRequired`, `TotalLessons`, `CompletedLessons`, `BusinessStatus` |
| `Lesson`        | `Lessons`        | → CourseSections (Cascade)                                                              | Bài học: Order, `Type` (`LessonType` enum), `BusinessStatus`                                      |

```csharp
// Course
[Table("Courses")]
public class Course : BaseEntity
{
    [Column(TypeName = "varchar(255)")]
    public string Title { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; } = 0;

    public decimal? PromotionPrice { get; set; }

    [Column(TypeName = "varchar(500)")]
    public string? ThumbnailUrl { get; set; }

    public int CourseTypeId { get; set; }

    [Column(TypeName = "varchar(36)")]
    public string CreatorId { get; set; } = string.Empty;

    public int? TagId { get; set; }
    public int? SubjectCategoryId { get; set; }

    public BusinessStatus BusinessStatus { get; set; } = BusinessStatus.Draft;

    // Navigation: CourseType, Creator, Tag, SubjectCategory
    // Navigation collections: Exams, Enrollments, Sections, Comments, Certificates
}

// CourseSection
[Table("CourseSections")]
public class CourseSection : BaseEntity
{
    public int CourseId { get; set; }
    [Column(TypeName = "varchar(255)")]
    public string Title { get; set; } = string.Empty;
    public int Order { get; set; } = 0;
    [Column(TypeName = "boolean")]
    public bool IsRequired { get; set; } = true;
    public int TotalLessons { get; set; } = 0;
    public int CompletedLessons { get; set; } = 0;
    public BusinessStatus BusinessStatus { get; set; } = BusinessStatus.Draft;

    // Navigation: Course
    // Navigation collection: Lessons
}

// Lesson
[Table("Lessons")]
public class Lesson : BaseEntity
{
    public int SectionId { get; set; }
    public int Order { get; set; } = 0;
    public LessonType Type { get; set; } = LessonType.Video;
    public BusinessStatus BusinessStatus { get; set; } = BusinessStatus.Draft;

    // Navigation: Section
}
```

#### Nội dung bài học (mỗi Lesson có tối đa 1 loại nội dung — quan hệ 1:1)

| Entity     | Bảng        | FK                                              | Ghi chú                                                        |
| ---------- | ----------- | ----------------------------------------------- | -------------------------------------------------------------- |
| `Video`    | `Videos`    | → Lessons (Cascade, 1:1)                        | Video/encode: Url, YoutubeEmbed, VideoStatus, các field encode |
| `Resource` | `Resources` | → Lessons (Cascade, 1:1), → `CAT_DocumentTypes` | Tài liệu tải về (pdf, word, excel)                             |
| `Article`  | `Articles`  | → Lessons (Cascade, 1:1)                        | Bài viết Markdown                                              |

```csharp
// Video
[Table("Videos")]
public class Video : BaseEntity
{
    public bool? HasStorage { get; set; } = false;
    public int LessonId { get; set; }

    [Column(TypeName = "varchar(1000)")]
    public string? Url { get; set; } = string.Empty;

    [Column(TypeName = "varchar(1000)")]
    public string? YoutubeEmbed { get; set; } = string.Empty;

    [Column(TypeName = "varchar(255)")]
    public string Title { get; set; } = string.Empty;

    // Processing / Encode fields
    [Column(TypeName = "varchar(500)")]
    public string? OriginalFileName { get; set; }
    public long? OriginalFileSize { get; set; }
    [Column(TypeName = "varchar(1000)")]
    public string? TempFilePath { get; set; }
    [Column(TypeName = "varchar(500)")]
    public string? EncodedFileName { get; set; }
    public long? EncodedFileSize { get; set; }
    [Column(TypeName = "varchar(1000)")]
    public string? StoragePath { get; set; }
    public double? Duration { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    [Column(TypeName = "varchar(50)")]
    public string? Codec { get; set; }
    public double? FPS { get; set; }
    public long? Bitrate { get; set; }
    [Column(TypeName = "varchar(50)")]
    public string? AudioCodec { get; set; }
    public int? AudioBitrate { get; set; }

    public VideoStatus VideoStatus { get; set; } = VideoStatus.Pending;

    [Column(TypeName = "varchar(2000)")]
    public string? ErrorMessage { get; set; }
    public int RetryCount { get; set; }
    public int MaxRetries { get; set; } = 3;

    [Column(TypeName = "varchar(100)")]
    public string? JobId { get; set; }

    [Column(TypeName = "varchar(50)")]
    public string? EncoderPreset { get; set; }
}

// Resource
[Table("Resources")]
public class Resource : BaseEntity
{
    public int LessonId { get; set; }
    [Column(TypeName = "varchar(1000)")]
    public string Url { get; set; } = string.Empty;
    [Column(TypeName = "varchar(255)")]
    public string Title { get; set; } = string.Empty;
    public int? DocumentTypeId { get; set; }

    // Navigation: Lesson, DocumentType
}

// Article
[Table("Articles")]
public class Article : BaseEntity
{
    public int LessonId { get; set; }
    [Column(TypeName = "text")]
    public string Content { get; set; } = string.Empty;

    // Navigation: Lesson
}
```

#### Đề thi & Câu hỏi

| Entity           | Bảng              | FK                                                                  | Ghi chú                                                                                                                                                                                          |
| ---------------- | ----------------- | ------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| `Exam`           | `Exams`           | → AspNetUsers (Creator), → Courses, → Lessons, → CAT_ExamCategories | Đề thi: 2 loại — đi kèm khóa học (`CourseId`/`LessonId` != null) hoặc bán lẻ (cả hai null). Có Price/PromotionPrice/ThumbnailUrl/`DurationMinutes`/`TotalPoints`/`PassingScore`/`BusinessStatus` |
| `Question`       | `Questions`       | → AspNetUsers (Creator)                                             | Câu hỏi trong ngân hàng đề: Content, Point                                                                                                                                                       |
| `QuestionOption` | `QuestionOptions` | → Questions (Cascade)                                               | Lựa chọn trả lời: Content, IsCorrect                                                                                                                                                             |
| `ExamQuestion`   | `ExamQuestions`   | → Exams (Cascade), → Questions (Restrict)                           | Bảng trung gian N:N, PK `(ExamId, QuestionId)`, ghi đè Point, SortOrder                                                                                                                          |

```csharp
// Exam
[Table("Exams")]
public class Exam : BaseEntity
{
    [Column(TypeName = "varchar(255)")]
    public string Title { get; set; } = string.Empty;

    [Column(TypeName = "varchar(36)")]
    public string CreatorId { get; set; } = string.Empty;

    public int? CourseId { get; set; }
    public int? LessonId { get; set; }
    public int? ExamCategoryId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal? PromotionPrice { get; set; }

    [Column(TypeName = "varchar(500)")]
    public string? ThumbnailUrl { get; set; }

    public int DurationMinutes { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPoints { get; set; } = 0;

    [Column(TypeName = "decimal(18,2)")]
    public decimal? PassingScore { get; set; }

    public BusinessStatus BusinessStatus { get; set; } = BusinessStatus.Draft;

    // Navigation: Creator, Course, Lesson, ExamCategory
    // Navigation collections: ExamQuestions, Attempts, Enrollments, Comments, Certificates
}

// Question
[Table("Questions")]
public class Question : BaseEntity
{
    [Column(TypeName = "text")]
    public string Content { get; set; } = string.Empty;

    [Column(TypeName = "varchar(36)")]
    public string CreatorId { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Point { get; set; } = 1;

    // Navigation: Creator
    // Navigation collections: Options, ExamQuestions
}

// QuestionOption
[Table("QuestionOptions")]
public class QuestionOption : BaseEntity
{
    public int QuestionId { get; set; }
    [Column(TypeName = "text")]
    public string Content { get; set; } = string.Empty;
    [Column(TypeName = "boolean")]
    public bool IsCorrect { get; set; } = false;

    // Navigation: Question
}

// ExamQuestion (PK composite: ExamId + QuestionId)
[Table("ExamQuestions")]
public class ExamQuestion
{
    public int ExamId { get; set; }
    public int QuestionId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Point { get; set; }
    public int SortOrder { get; set; } = 0;

    // Navigation: Exam, Question
}
```

#### Làm bài thi

| Entity            | Bảng               | FK                                                                            | Ghi chú                                                                 |
| ----------------- | ------------------ | ----------------------------------------------------------------------------- | ----------------------------------------------------------------------- |
| `ExamAttempt`     | `ExamAttempts`     | → Exams (Cascade), → AspNetUsers (Restrict)                                   | Lịch sử làm bài: StartAt, SubmitAt, Score, TotalCorrect, TotalQuestions |
| `AttemptQuestion` | `AttemptQuestions` | → ExamAttempts (Cascade), → Questions (Restrict)                              | Câu hỏi thực tế sau random: Order                                       |
| `AttemptAnswer`   | `AttemptAnswers`   | → ExamAttempts (Cascade), → Questions (Restrict), → QuestionOptions (SetNull) | Đáp án đã chọn: SelectedOptionId                                        |

> `AttemptQuestion` và `AttemptAnswer` đều có **unique index** `(AttemptId, QuestionId)` — mỗi câu hỏi chỉ xuất hiện 1 lần trong 1 bài làm.

```csharp
// ExamAttempt
[Table("ExamAttempts")]
public class ExamAttempt : BaseEntity
{
    public int ExamId { get; set; }
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;
    [Column(TypeName = "timestamp with time zone")]
    public DateTime StartAt { get; set; } = DateTime.UtcNow;
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? SubmitAt { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal? Score { get; set; }
    public int? TotalCorrect { get; set; }
    public int? TotalQuestions { get; set; }

    // Navigation: Exam, User
    // Navigation collections: AttemptQuestions, AttemptAnswers
}

// AttemptQuestion
[Table("AttemptQuestions")]
public class AttemptQuestion : BaseEntity
{
    public int AttemptId { get; set; }
    public int QuestionId { get; set; }
    public int Order { get; set; }

    // Navigation: Attempt, Question
}

// AttemptAnswer
[Table("AttemptAnswers")]
public class AttemptAnswer : BaseEntity
{
    public int AttemptId { get; set; }
    public int QuestionId { get; set; }
    public int? SelectedOptionId { get; set; }

    // Navigation: Attempt, Question, SelectedOption
}
```

#### Ghi danh & Voucher

| Entity           | Bảng              | FK                                                                        | Ghi chú                                                                                                   |
| ---------------- | ----------------- | ------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------- |
| `Enrollment`     | `Enrollments`     | → AspNetUsers (Restrict), → Courses (Cascade), → PaymentOrders (SetNull)  | Ghi danh khóa học, PK `(UserId, CourseId)`, có Progress, CompletedAt, IsCertificateIssued, PaymentOrderId |
| `ExamEnrollment` | `ExamEnrollments` | → AspNetUsers (Restrict), → Exams (Cascade), → PaymentOrders (SetNull)    | Ghi danh đề bán lẻ, PK `(UserId, ExamId)`, có PaymentOrderId                                              |
| `Voucher`        | `Vouchers`        | → `CAT_VoucherTypes` (Restrict)                                           | Mã giảm giá: DiscountType, DiscountValue, MaxUsage, Condition, StartDate, EndDate                         |
| `UserVoucher`    | `UserVouchers`    | → AspNetUsers (Restrict), → Vouchers (Cascade), → PaymentOrders (SetNull) | Voucher user nhận được, PK `(UserId, VoucherId)`, có ExpireAt, IsUsed, UsedAt, PaymentOrderId             |

```csharp
// Enrollment
[Table("Enrollments")]
public class Enrollment
{
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;
    public int CourseId { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? CompletedAt { get; set; }
    [Column(TypeName = "decimal(5,2)")]
    public decimal Progress { get; set; } = 0;
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;
    [Column(TypeName = "boolean")]
    public bool IsCertificateIssued { get; set; } = false;
    public int? PaymentOrderId { get; set; }

    // Navigation: User, Course, PaymentOrder
}

// ExamEnrollment
[Table("ExamEnrollments")]
public class ExamEnrollment
{
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;
    public int ExamId { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;
    public int? PaymentOrderId { get; set; }

    // Navigation: User, Exam, PaymentOrder
}

// Voucher
[Table("Vouchers")]
public class Voucher : BaseEntity
{
    public int VoucherTypeId { get; set; }
    public int DiscountType { get; set; } = 0;
    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountValue { get; set; } = 0;
    [Column(TypeName = "text")]
    public string? Condition { get; set; }
    public int MaxUsage { get; set; } = 0;
    public int CurrentUsage { get; set; } = 0;
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? StartDate { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? EndDate { get; set; }

    // Navigation: VoucherType
    // Navigation collection: UserVouchers
}

// UserVoucher
[Table("UserVouchers")]
public class UserVoucher
{
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;
    public int VoucherId { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? ExpireAt { get; set; }
    [Column(TypeName = "boolean")]
    public bool IsUsed { get; set; } = false;
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? UsedAt { get; set; }
    public int? PaymentOrderId { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation: User, Voucher, PaymentOrder
}
```

#### Giảng viên

| Entity              | Bảng                 | FK                                                                            | Ghi chú                                           |
| ------------------- | -------------------- | ----------------------------------------------------------------------------- | ------------------------------------------------- |
| `UserDocument`      | `UserDocuments`      | → AspNetUsers (Cascade), → `CAT_InstructorApplicationRequirements` (Restrict) | CV, bằng cấp khi đăng ký giảng viên               |
| `InstructorRequest` | `InstructorRequests` | → AspNetUsers (Cascade)                                                       | Yêu cầu trở thành giảng viên: RequestStatus, Note |

```csharp
// UserDocument
[Table("UserDocuments")]
public class UserDocument : BaseEntity
{
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;
    public int ApplicationTypeId { get; set; }
    [Column(TypeName = "varchar(1000)")]
    public string? FileUrl { get; set; }
    [Column(TypeName = "varchar(255)")]
    public string? FileName { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    // Navigation: User, ApplicationType
}

// InstructorRequest
[Table("InstructorRequests")]
public class InstructorRequest : BaseEntity
{
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;
    public int RequestStatus { get; set; } = 0;
    [Column(TypeName = "text")]
    public string? Note { get; set; }

    // Navigation: User
}
```

#### Thanh toán (Payment)

| Entity               | Bảng                  | FK                                             | Ghi chú                                                                    |
| -------------------- | --------------------- | ---------------------------------------------- | -------------------------------------------------------------------------- |
| `PaymentOrder`       | `PaymentOrders`       | → AspNetUsers (Restrict), → Vouchers (SetNull) | Đơn thanh toán: SubTotal, DiscountAmount, TotalAmount, QR, OrderStatus     |
| `PaymentTransaction` | `PaymentTransactions` | → PaymentOrders (SetNull)                      | Nhật ký webhook SePay: GatewayTransactionId, TransferAmount, ProcessStatus |

```csharp
// PaymentOrder
[Table("PaymentOrders")]
public class PaymentOrder : BaseEntity
{
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;
    [Column(TypeName = "decimal(18,2)")]
    public decimal SubTotal { get; set; } = 0;
    [Column(TypeName = "decimal(18,2)")]
    public decimal DiscountAmount { get; set; } = 0;
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; } = 0;
    public int? VoucherId { get; set; }
    public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;

    [Column(TypeName = "varchar(50)")]
    public string? AccountNumber { get; set; }
    [Column(TypeName = "varchar(50)")]
    public string? BankName { get; set; }
    [Column(TypeName = "varchar(1000)")]
    public string? QrUrl { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? ExpiredAt { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? PaidAt { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? CancelledAt { get; set; }

    // Navigation: User, Voucher
    // Navigation collections: Transactions, Enrollments, ExamEnrollments
}

// PaymentTransaction
[Table("PaymentTransactions")]
public class PaymentTransaction : BaseEntity
{
    public int? PaymentOrderId { get; set; }
    [Column(TypeName = "varchar(50)")]
    public string GatewayTransactionId { get; set; } = string.Empty;
    [Column(TypeName = "varchar(50)")]
    public string? Gateway { get; set; }
    [Column(TypeName = "varchar(50)")]
    public string? AccountNumber { get; set; }
    [Column(TypeName = "varchar(50)")]
    public string? SubAccount { get; set; }
    [Column(TypeName = "varchar(100)")]
    public string? PaymentCode { get; set; }
    [Column(TypeName = "varchar(500)")]
    public string? Content { get; set; }
    [Column(TypeName = "varchar(10)")]
    public string? TransferType { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal TransferAmount { get; set; } = 0;
    [Column(TypeName = "varchar(100)")]
    public string? ReferenceCode { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? TransactionDate { get; set; }
    [Column(TypeName = "text")]
    public string? RawPayload { get; set; }
    public TransactionProcessStatus ProcessStatus { get; set; } = TransactionProcessStatus.Pending;
    [Column(TypeName = "timestamp with time zone")]
    public DateTime? ProcessedAt { get; set; }

    // Navigation: PaymentOrder
}
```

#### Chứng chỉ & Bình luận

| Entity          | Bảng             | FK                                                              | Ghi chú                                                                   |
| --------------- | ---------------- | --------------------------------------------------------------- | ------------------------------------------------------------------------- |
| `Certificate`   | `Certificates`   | → AspNetUsers (Cascade), → Courses (SetNull), → Exams (SetNull) | Bằng cấp/chứng chỉ: CertificateNumber (unique), CertificateUrl, IssuedAt  |
| `CourseComment` | `CourseComments` | → AspNetUsers (Cascade), → Courses (Cascade), → self (Restrict) | Bình luận khóa học: Content, Rating (1-5), ParentCommentId (nested reply) |
| `ExamComment`   | `ExamComments`   | → AspNetUsers (Cascade), → Exams (Cascade), → self (Restrict)   | Bình luận đề thi: Content, Rating (1-5), ParentCommentId (nested reply)   |

```csharp
// Certificate
[Table("Certificates")]
public class Certificate : BaseEntity
{
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;
    public int? CourseId { get; set; }
    public int? ExamId { get; set; }
    [Column(TypeName = "varchar(50)")]
    public string? CertificateNumber { get; set; }
    [Column(TypeName = "varchar(1000)")]
    public string? CertificateUrl { get; set; }
    [Column(TypeName = "timestamp with time zone")]
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    // Navigation: User, Course, Exam
}

// CourseComment
[Table("CourseComments")]
public class CourseComment : BaseEntity
{
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;
    public int CourseId { get; set; }
    [Column(TypeName = "text")]
    public string Content { get; set; } = string.Empty;
    public int? ParentCommentId { get; set; }
    public int? Rating { get; set; }

    // Navigation: User, Course, ParentComment
    // Navigation collection: Replies
}

// ExamComment
[Table("ExamComments")]
public class ExamComment : BaseEntity
{
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;
    public int ExamId { get; set; }
    [Column(TypeName = "text")]
    public string Content { get; set; } = string.Empty;
    public int? ParentCommentId { get; set; }
    public int? Rating { get; set; }

    // Navigation: User, Exam, ParentComment
    // Navigation collection: Replies
}
```

#### Thông báo (Notification)

| Entity                 | Bảng                    | FK                                                     | Ghi chú                                                                       |
| ---------------------- | ----------------------- | ------------------------------------------------------ | ----------------------------------------------------------------------------- |
| `CAT_NotificationType` | `CAT_NotificationTypes` | —                                                      | Loại thông báo: Code, Name, Icon, Color                                       |
| `Notification`         | `Notifications`         | → `CAT_NotificationTypes` (Restrict)                   | Nội dung thông báo: Title, Content, ActionUrl, EntityType, EntityId, IsGlobal |
| `UserNotification`     | `UserNotifications`     | → `Notifications` (Cascade), → `AspNetUsers` (Cascade) | Trạng thái đọc: IsRead, ReadAt. PK `(NotificationId, UserId)`                 |

```csharp
// CAT_NotificationType
[Table("CAT_NotificationTypes")]
public class CAT_NotificationType : BaseEntity
{
    [Column(TypeName = "varchar(50)")]
    public string? Icon { get; set; }

    [Column(TypeName = "varchar(50)")]
    public string? Color { get; set; }

    // Navigation collection: Notifications
}

// Notification
[Table("Notifications")]
public class Notification : BaseEntity
{
    public int NotificationTypeId { get; set; }

    [Column(TypeName = "varchar(500)")]
    public string Title { get; set; } = string.Empty;

    [Column(TypeName = "text")]
    public string Content { get; set; } = string.Empty;

    [Column(TypeName = "varchar(1000)")]
    public string? ActionUrl { get; set; }

    [Column(TypeName = "varchar(50)")]
    public string? EntityType { get; set; }

    public int? EntityId { get; set; }

    [Column(TypeName = "boolean")]
    public bool IsGlobal { get; set; } = false;

    // Navigation: NotificationType
    // Navigation collection: UserNotifications
}

// UserNotification (không kế thừa BaseEntity — tránh bloated audit)
[Table("UserNotifications")]
public class UserNotification
{
    public int NotificationId { get; set; }

    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = string.Empty;

    [Column(TypeName = "boolean")]
    public bool IsRead { get; set; } = false;

    [Column(TypeName = "timestamp with time zone")]
    public DateTime? ReadAt { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation: Notification, User
}
```

#### Trò chuyện (Conversation & ChatMessage)

| Entity         | Bảng            | FK                                                                                               | Ghi chú                                                                                         |
| -------------- | --------------- | ------------------------------------------------------------------------------------------------ | ----------------------------------------------------------------------------------------------- |
| `Conversation` | `Conversations` | → `AspNetUsers` Student (Restrict), → `AspNetUsers` Instructor (Restrict), → `Courses` (SetNull) | Phòng chat Q&A: LastMessageAt, LastMessageSnippet. Unique `(StudentId, InstructorId, CourseId)` |
| `ChatMessage`  | `ChatMessages`  | → `Conversations` (Cascade), → `AspNetUsers` Sender (Restrict)                                   | Tin nhắn: Content, IsRead. PK `long Id` (bigint). **Không kế thừa BaseEntity**                  |

```csharp
// Conversation
[Table("Conversations")]
public class Conversation : BaseEntity
{
    [Column(TypeName = "varchar(36)")]
    public string StudentId { get; set; } = string.Empty;

    [Column(TypeName = "varchar(36)")]
    public string InstructorId { get; set; } = string.Empty;

    public int CourseId { get; set; }

    [Column(TypeName = "timestamp with time zone")]
    public DateTime? LastMessageAt { get; set; }

    [Column(TypeName = "varchar(500)")]
    public string? LastMessageSnippet { get; set; }

    // Navigation: Student, Instructor, Course
    // Navigation collection: Messages
}

// ChatMessage (không kế thừa BaseEntity — tối ưu cho bảng volume cao)
[Table("ChatMessages")]
public class ChatMessage
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    public int ConversationId { get; set; }

    [Column(TypeName = "varchar(36)")]
    public string SenderId { get; set; } = string.Empty;

    [Column(TypeName = "text")]
    public string Content { get; set; } = string.Empty;

    [Column(TypeName = "boolean")]
    public bool IsRead { get; set; } = false;

    [Column(TypeName = "timestamp with time zone")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "timestamp with time zone")]
    public DateTime? UpdatedAt { get; set; }

    // Navigation: Conversation, Sender
}
```

### 3.6 Enums

File: `Presentation.Common/Constants/GeneralConstant.cs`

```csharp
public enum Gender : byte { Other = 0, Male = 1, Female = 2 }

public enum GeneralStatus
{
    Deleted = -1,
    InActive = 0,
    Active = 1
}

public enum BusinessStatus
{
    Draft = 0,
    Published = 1,
    Archived = 2
}

public enum TokenType : byte
{
    RefreshToken = 0,
    EmailVerification = 1,
    PasswordReset = 2
}

public enum SystemRole { Admin, Maintainer, Instructor, User }

public enum MediaType
{
    Video = 0,      // video
    Document = 1,   // tài liệu
    Article = 2,    // bài viết markdown
    Other = 3       // khác
}

public enum LessonType
{
    Video = 0,      // Video
    Document = 1,   // Tài liệu (PDF, Slide)
    Article = 2,    // Bài viết (Markdown)
    Quiz = 3        // Bài kiểm tra
}

public enum VideoStatus : byte
{
    Pending = 0,     // Chờ xử lý — vừa upload
    Processing = 1,  // Đang encode (FFmpeg)
    Ready = 2,       // Hoàn thành — sẵn sàng phát
    Failed = 3       // Thất bại
}

public enum JobProgressStatus { Pending, Processing, Completed, Failed }
public enum JobType { Email, AvatarUpload }

public enum OrderStatus
{
    Pending = 0,
    Paid = 1,
    Failed = 2,
    Cancelled = 3,
    Expired = 4
}

public enum TransactionProcessStatus
{
    Pending = 0,
    Matched = 1,
    Unmatched = 2,
    AmountMismatch = 3,
    Duplicate = 4,
    Ignored = 5
}
```

---

## 4. Relationships & Mapping

### 4.1 Sơ đồ quan hệ

```
AspNetUsers (ApplicationUser)
  ├── 1──N  UserActionTokens              (FK: UserId, Cascade)
  ├── 1──N  AspNetUserRoles               (M:N với AspNetRoles)
  ├── 1──N  AspNetUserClaims
  ├── 1──N  AspNetUserLogins
  ├── 1──N  AspNetUserTokens
  ├── N──1  CAT_Provinces                 (FK: ProvinceId, SetNull)
  ├── N──1  CAT_Occupations              (FK: OccupationId, SetNull)
  ├── N──1  CAT_Levels                    (FK: LevelId, SetNull)
  ├── 1──N  Courses                       (FK: CreatorId, Restrict)
  ├── 1──N  Exams                         (FK: CreatorId, Restrict)
  ├── 1──N  Questions                     (FK: CreatorId, Restrict)
  ├── 1──N  Enrollments                   (FK: UserId, Restrict)
  ├── 1──N  ExamEnrollments               (FK: UserId, Restrict)
  ├── 1──N  ExamAttempts                  (FK: UserId, Restrict)
  ├── 1──N  UserDocuments                 (FK: UserId, Cascade)
  ├── 1──N  InstructorRequests            (FK: UserId, Cascade)
  ├── 1──N  UserVouchers                  (FK: UserId, Restrict)
  ├── 1──N  Certificates                  (FK: UserId, Cascade)
  ├── 1──N  CourseComments                (FK: UserId, Cascade)
  ├── 1──N  ExamComments                  (FK: UserId, Cascade)
  ├── 1──N  UserNotifications             (FK: UserId, Cascade)
  ├── 1──N  Conversations (Student)       (FK: StudentId, Restrict)
  ├── 1──N  Conversations (Instructor)    (FK: InstructorId, Restrict)
  └── 1──N  ChatMessages (Sent)           (FK: SenderId, Restrict)

Courses (Course)
  ├── N──1  CAT_CourseTypes              (FK: CourseTypeId, Restrict)
  ├── N──1  CAT_Tags                      (FK: TagId, SetNull)
  ├── N──1  CAT_SubjectCategories        (FK: SubjectCategoryId, SetNull)
  ├── 1──N  CourseSections                (FK: CourseId, Cascade)
  ├── 1──N  Exams                         (FK: CourseId, SetNull)     — đề thi đi kèm khóa
  ├── 1──N  Enrollments                   (FK: CourseId, Cascade)
  ├── 1──N  Certificates                  (FK: CourseId, SetNull)
  ├── 1──N  CourseComments                (FK: CourseId, Cascade)
  └── 1──N  Conversations                 (FK: CourseId, SetNull)

CourseSections (CourseSection)
  └── 1──N  Lessons                       (FK: SectionId, Cascade)

Lessons (Lesson)
  ├── 1──1  Videos                        (FK: LessonId, Cascade)
  ├── 1──1  Resources                     (FK: LessonId, Cascade)
  ├── 1──1  Articles                      (FK: LessonId, Cascade)
  └── 1──1  Exams                         (FK: LessonId, SetNull)     — đề thi gắn bài học kiểu Quiz

Exams (Exam)
  ├── N──1  CAT_ExamCategories             (FK: ExamCategoryId, SetNull, nullable)
  ├── N──1  Courses                       (FK: CourseId, SetNull, nullable)
  ├── 1──1  Lessons                       (FK: LessonId, SetNull, nullable, unique)
  ├── 1──N  ExamQuestions                 (FK: ExamId, Cascade)
  ├── 1──N  ExamAttempts                  (FK: ExamId, Cascade)
  ├── 1──N  ExamEnrollments               (FK: ExamId, Cascade)
  ├── 1──N  Certificates                  (FK: ExamId, SetNull)
  └── 1──N  ExamComments                  (FK: ExamId, Cascade)

Questions (Question)
  ├── 1──N  QuestionOptions               (FK: QuestionId, Cascade)
  └── 1──N  ExamQuestions                 (FK: QuestionId, Restrict)

ExamQuestions (N:N giữa Exams và Questions, PK composite)
ExamAttempts (ExamAttempt)
  ├── N──1  Exams                         (FK: ExamId, Cascade)
  ├── 1──N  AttemptQuestions              (FK: AttemptId, Cascade)
  └── 1──N  AttemptAnswers                (FK: AttemptId, Cascade)

AttemptQuestions (FK: QuestionId → Questions, Restrict)
AttemptAnswers (FK: QuestionId → Questions Restrict, SelectedOptionId → QuestionOptions SetNull)

PaymentOrders (PaymentOrder)
  ├── N──1  Users                         (FK: UserId, Restrict)
  ├── N──1  Vouchers                      (FK: VoucherId, SetNull)
  ├── 1──N  PaymentTransactions           (FK: PaymentOrderId, SetNull)
  ├── 1──N  Enrollments                   (FK: PaymentOrderId, SetNull)
  ├── 1──N  ExamEnrollments               (FK: PaymentOrderId, SetNull)
  └── 1──N  UserVouchers                  (FK: PaymentOrderId, SetNull — UserVoucher.PaymentOrderId → PaymentOrder)

Vouchers (Voucher)
  ├── N──1  CAT_VoucherTypes             (FK: VoucherTypeId, Restrict)
  └── 1──N  UserVouchers                  (FK: VoucherId, Cascade)

Certificates (FK: UserId → Users Cascade, CourseId → Courses SetNull, ExamId → Exams SetNull)
CourseComments (FK: UserId → Users Cascade, CourseId → Courses Cascade, ParentCommentId → self Restrict)
ExamComments (FK: UserId → Users Cascade, ExamId → Exams Cascade, ParentCommentId → self Restrict)

CAT_NotificationTypes
  └── 1──N  Notifications                (FK: NotificationTypeId, Restrict)

Notifications (Notification)
  ├── N──1  CAT_NotificationTypes        (FK: NotificationTypeId, Restrict)
  └── 1──N  UserNotifications            (FK: NotificationId, Cascade)

UserNotifications (N:N giữa Notifications và Users, PK composite: NotificationId + UserId)
  ├── N──1  Notifications                (FK: NotificationId, Cascade)
  └── N──1  Users                        (FK: UserId, Cascade)

Conversations (Conversation)
  ├── N──1  Users (Student)              (FK: StudentId, Restrict)
  ├── N──1  Users (Instructor)           (FK: InstructorId, Restrict)
  ├── N──1  Courses                      (FK: CourseId, SetNull)
  └── 1──N  ChatMessages                 (FK: ConversationId, Cascade)

ChatMessages (ChatMessage)
  ├── N──1  Conversations                (FK: ConversationId, Cascade)
  └── N──1  Users (Sender)               (FK: SenderId, Restrict)

CAT_ExamCategories /
CAT_SubjectCategories / CAT_Provinces / CAT_Occupations
  └── 1──N  chính nó                      (FK: ParentId, NoAction) — tự tham chiếu
```

### 4.2 Chi tiết bảng

| Bảng                                    | PK                                  | FK                                                                               | Mục đích                         |
| --------------------------------------- | ----------------------------------- | -------------------------------------------------------------------------------- | -------------------------------- |
| `AspNetUsers`                           | `Id` (string)                       | → Provinces, Occupations, Levels                                                 | Người dùng                       |
| `AspNetRoles`                           | `Id` (string)                       | —                                                                                | Danh sách Role                   |
| `AspNetUserRoles`                       | `UserId` + `RoleId`                 | → Users, → Roles                                                                 | User-Role mapping                |
| `AspNetUserClaims`                      | `Id` (int)                          | → Users.Id                                                                       | Claims của user                  |
| `AspNetRoleClaims`                      | `Id` (int)                          | → Roles.Id                                                                       | Claims của role                  |
| `AspNetUserLogins`                      | `LoginProvider` + `ProviderKey`     | → Users.Id                                                                       | External logins (Google)         |
| `AspNetUserTokens`                      | `UserId` + `LoginProvider` + `Name` | → Users.Id                                                                       | External tokens                  |
| `UserActionTokens`                      | `Id` (int)                          | → Users.Id (Cascade)                                                             | Refresh/Verify/Reset tokens      |
| `CAT_ExamCategories`                    | `Id` (int)                          | → ParentId (self, NoAction)                                                      | Danh mục đề thi (cây)            |
| `CAT_GradingRules`                      | `Id` (int)                          | — (CHECK: MinScore <= MaxScore)                                                  | Thang điểm                       |
| `CAT_InstructorApplicationRequirements` | `Id` (int)                          | —                                                                                | Yêu cầu giảng viên               |
| `CAT_Levels`                            | `Id` (int)                          | —                                                                                | Trình độ học vấn                 |
| `CAT_Occupations`                       | `Id` (int)                          | → ParentId (self, NoAction)                                                      | Ngành nghề (cây)                 |
| `CAT_Provinces`                         | `Id` (int)                          | → ParentId (self, NoAction)                                                      | Địa bàn hành chính (cây)         |
| `CAT_SubjectCategories`                 | `Id` (int)                          | → ParentId (self, NoAction)                                                      | Danh mục môn học (cây)           |
| `CAT_Tags`                              | `Id` (int)                          | —                                                                                | Thẻ                              |
| `CAT_VoucherTypes`                      | `Id` (int)                          | —                                                                                | Loại voucher                     |
| `Courses`                               | `Id` (int)                          | → CourseTypes, Users (Creator), Tags, SubjectCategories                          | Khóa học                         |
| `CourseSections`                        | `Id` (int)                          | → Courses (Cascade)                                                              | Chương khóa học                  |
| `Lessons`                               | `Id` (int)                          | → CourseSections (Cascade)                                                       | Bài học (có `Type` = LessonType) |
| `Videos`                                | `Id` (int)                          | → Lessons (Cascade, 1:1)                                                         | Video bài học + metadata encode  |
| `Resources`                             | `Id` (int)                          | → Lessons (Cascade, 1:1), → CAT_DocumentTypes                                    | Tài liệu bài học                 |
| `Articles`                              | `Id` (int)                          | → Lessons (Cascade, 1:1)                                                         | Bài viết Markdown                |
| `Exams`                                 | `Id` (int)                          | → Users (Creator), → Courses, → Lessons, → CAT_ExamCategories                    | Đề thi (2 loại: đi kèm/bán lẻ)   |
| `Questions`                             | `Id` (int)                          | → Users (Creator)                                                                | Câu hỏi ngân hàng đề             |
| `QuestionOptions`                       | `Id` (int)                          | → Questions (Cascade)                                                            | Lựa chọn trả lời                 |
| `ExamQuestions`                         | `ExamId` + `QuestionId`             | → Exams (Cascade), → Questions (Restrict)                                        | N:N đề thi — câu hỏi             |
| `ExamAttempts`                          | `Id` (int)                          | → Exams (Cascade), → Users (Restrict)                                            | Lịch sử làm bài                  |
| `AttemptQuestions`                      | `Id` (int)                          | → ExamAttempts (Cascade), → Questions (Restrict)                                 | Câu hỏi thực tế trong bài làm    |
| `AttemptAnswers`                        | `Id` (int)                          | → ExamAttempts (Cascade), → Questions (Restrict), → QuestionOptions (SetNull)    | Đáp án đã chọn                   |
| `Enrollments`                           | `UserId` + `CourseId`               | → Users (Restrict), → Courses (Cascade), → PaymentOrders (SetNull)               | Ghi danh khóa học                |
| `ExamEnrollments`                       | `UserId` + `ExamId`                 | → Users (Restrict), → Exams (Cascade), → PaymentOrders (SetNull)                 | Ghi danh đề bán lẻ               |
| `Vouchers`                              | `Id` (int)                          | → CAT_VoucherTypes (Restrict)                                                    | Mã giảm giá                      |
| `UserVouchers`                          | `UserId` + `VoucherId`              | → Users (Restrict), → Vouchers (Cascade), → PaymentOrders (SetNull)              | Voucher của user                 |
| `UserDocuments`                         | `Id` (int)                          | → Users (Cascade), → CAT_InstructorApplicationRequirements (Restrict)            | Tài liệu giảng viên              |
| `InstructorRequests`                    | `Id` (int)                          | → Users (Cascade)                                                                | Yêu cầu trở thành giảng viên     |
| `PaymentOrders`                         | `Id` (int)                          | → Users (Restrict), → Vouchers (SetNull)                                         | Đơn thanh toán                   |
| `PaymentTransactions`                   | `Id` (int)                          | → PaymentOrders (SetNull)                                                        | Nhật ký webhook SePay            |
| `Certificates`                          | `Id` (int)                          | → Users (Cascade), → Courses (SetNull), → Exams (SetNull)                        | Bằng cấp/chứng chỉ               |
| `CourseComments`                        | `Id` (int)                          | → Users (Cascade), → Courses (Cascade), → self (Restrict: ParentCommentId)       | Bình luận khóa học               |
| `ExamComments`                          | `Id` (int)                          | → Users (Cascade), → Exams (Cascade), → self (Restrict: ParentCommentId)         | Bình luận đề thi                 |
| `CAT_NotificationTypes`                 | `Id` (int)                          | —                                                                                | Loại thông báo                   |
| `Notifications`                         | `Id` (int)                          | → CAT_NotificationTypes (Restrict)                                               | Nội dung thông báo               |
| `UserNotifications`                     | `NotificationId` + `UserId`         | → Notifications (Cascade), → Users (Cascade)                                     | Trạng thái đọc thông báo         |
| `Conversations`                         | `Id` (int)                          | → Users (Student, Restrict), → Users (Instructor, Restrict), → Courses (SetNull) | Phòng chat Q&A                   |
| `ChatMessages`                          | `Id` (long)                         | → Conversations (Cascade), → Users (Sender, Restrict)                            | Tin nhắn chat                    |

### 4.3 Indexes

| Bảng                   | Index                                          | Unique |
| ---------------------- | ---------------------------------------------- | ------ |
| `AspNetUsers`          | `IX_AspNetUsers_GoogleId`                      | Yes    |
| `AspNetUsers`          | `IX_AspNetUsers_CreatedAt`                     | No     |
| `AspNetUsers`          | `UserNameIndex` (`NormalizedUserName`)         | Yes    |
| `AspNetUsers`          | `EmailIndex` (`NormalizedEmail`)               | No     |
| `AspNetUsers`          | `IX_AspNetUsers_LevelId`                       | No     |
| `AspNetUsers`          | `IX_AspNetUsers_OccupationId`                  | No     |
| `AspNetUsers`          | `IX_AspNetUsers_ProvinceId`                    | No     |
| `AspNetRoles`          | `RoleNameIndex` (`NormalizedName`)             | Yes    |
| `UserActionTokens`     | `IX_UserActionTokens_TokenHash`                | Yes    |
| `UserActionTokens`     | `IX_UserActionTokens_UserId`                   | No     |
| `CAT_*` (mỗi entity)   | `IX_CAT_{Entity}_Code`                         | Yes    |
| `CAT_*` (mỗi entity)   | `IX_CAT_{Entity}_Name`                         | No     |
| `CAT_*` (mỗi entity)   | `IX_CAT_{Entity}_Status`                       | No     |
| Tree entities          | `IX_CAT_{Entity}_ParentId`                     | No     |
| `Courses`              | `IX_Courses_CourseTypeId`                      | No     |
| `Courses`              | `IX_Courses_CreatorId`                         | No     |
| `Courses`              | `IX_Courses_TagId`                             | No     |
| `Courses`              | `IX_Courses_SubjectCategoryId`                 | No     |
| `Courses`              | `IX_Courses_Status`                            | No     |
| `CourseSections`       | `IX_CourseSections_CourseId`                   | No     |
| `Lessons`              | `IX_Lessons_SectionId`                         | No     |
| `Videos`               | `IX_Videos_LessonId`                           | Yes    |
| `Videos`               | `IX_Videos_VideoStatus`                        | No     |
| `Videos`               | `IX_Videos_JobId`                              | No     |
| `Resources`            | `IX_Resources_LessonId`                        | Yes    |
| `Resources`            | `IX_Resources_DocumentTypeId`                  | No     |
| `Articles`             | `IX_Articles_LessonId`                         | Yes    |
| `Exams`                | `IX_Exams_CreatorId`                           | No     |
| `Exams`                | `IX_Exams_CourseId`                            | No     |
| `Exams`                | `IX_Exams_ExamCategoryId`                      | No     |
| `Exams`                | `IX_Exams_LessonId`                            | Yes    |
| `Exams`                | `IX_Exams_Status`                              | No     |
| `Questions`            | `IX_Questions_CreatorId`                       | No     |
| `Questions`            | `IX_Questions_Status`                          | No     |
| `QuestionOptions`      | `IX_QuestionOptions_QuestionId`                | No     |
| `ExamQuestions`        | PK (`ExamId` + `QuestionId`)                   | Yes    |
| `ExamQuestions`        | `IX_ExamQuestions_QuestionId`                  | No     |
| `ExamAttempts`         | `IX_ExamAttempts_ExamId`                       | No     |
| `ExamAttempts`         | `IX_ExamAttempts_UserId`                       | No     |
| `AttemptQuestions`     | `IX_AttemptQuestions_AttemptId_QuestionId`     | Yes    |
| `AttemptQuestions`     | `IX_AttemptQuestions_QuestionId`               | No     |
| `AttemptAnswers`       | `IX_AttemptAnswers_AttemptId_QuestionId`       | Yes    |
| `AttemptAnswers`       | `IX_AttemptAnswers_QuestionId`                 | No     |
| `AttemptAnswers`       | `IX_AttemptAnswers_SelectedOptionId`           | No     |
| `Enrollments`          | PK (`UserId` + `CourseId`)                     | Yes    |
| `Enrollments`          | `IX_Enrollments_CourseId`                      | No     |
| `Enrollments`          | `IX_Enrollments_Status`                        | No     |
| `Enrollments`          | `IX_Enrollments_PaymentOrderId`                | No     |
| `ExamEnrollments`      | PK (`UserId` + `ExamId`)                       | Yes    |
| `ExamEnrollments`      | `IX_ExamEnrollments_ExamId`                    | No     |
| `ExamEnrollments`      | `IX_ExamEnrollments_Status`                    | No     |
| `ExamEnrollments`      | `IX_ExamEnrollments_PaymentOrderId`            | No     |
| `Vouchers`             | `IX_Vouchers_Code`                             | Yes    |
| `Vouchers`             | `IX_Vouchers_VoucherTypeId`                    | No     |
| `Vouchers`             | `IX_Vouchers_Status`                           | No     |
| `UserVouchers`         | PK (`UserId` + `VoucherId`)                    | Yes    |
| `UserVouchers`         | `IX_UserVouchers_VoucherId`                    | No     |
| `UserVouchers`         | `IX_UserVouchers_PaymentOrderId`               | No     |
| `UserDocuments`        | `IX_UserDocuments_UserId`                      | No     |
| `UserDocuments`        | `IX_UserDocuments_ApplicationTypeId`           | No     |
| `UserDocuments`        | `IX_UserDocuments_Status`                      | No     |
| `InstructorRequests`   | `IX_InstructorRequests_UserId`                 | No     |
| `PaymentOrders`        | `IX_PaymentOrders_Code`                        | Yes    |
| `PaymentOrders`        | `IX_PaymentOrders_UserId`                      | No     |
| `PaymentOrders`        | `IX_PaymentOrders_VoucherId`                   | No     |
| `PaymentOrders`        | `IX_PaymentOrders_OrderStatus`                 | No     |
| `PaymentTransactions`  | `IX_PaymentTransactions_GatewayTransactionId`  | Yes    |
| `PaymentTransactions`  | `IX_PaymentTransactions_PaymentOrderId`        | No     |
| `PaymentTransactions`  | `IX_PaymentTransactions_PaymentCode`           | No     |
| `PaymentTransactions`  | `IX_PaymentTransactions_ProcessStatus`         | No     |
| `Certificates`         | `IX_Certificates_UserId`                       | No     |
| `Certificates`         | `IX_Certificates_CourseId`                     | No     |
| `Certificates`         | `IX_Certificates_ExamId`                       | No     |
| `Certificates`         | `IX_Certificates_CertificateNumber`            | Yes    |
| `CourseComments`       | `IX_CourseComments_UserId`                     | No     |
| `CourseComments`       | `IX_CourseComments_CourseId`                   | No     |
| `ExamComments`         | `IX_ExamComments_UserId`                       | No     |
| `ExamComments`         | `IX_ExamComments_ExamId`                       | No     |
| `CAT_NotificationType` | `IX_CAT_NotificationType_Code`                 | Yes    |
| `CAT_NotificationType` | `IX_CAT_NotificationType_Name`                 | No     |
| `CAT_NotificationType` | `IX_CAT_NotificationType_Status`               | No     |
| `Notifications`        | `IX_Notifications_NotificationTypeId`          | No     |
| `Notifications`        | `IX_Notifications_CreatedAt`                   | No     |
| `Notifications`        | `IX_Notifications_EntityType_EntityId`         | No     |
| `UserNotifications`    | PK (`NotificationId` + `UserId`)               | Yes    |
| `UserNotifications`    | `IX_UserNotifications_NotificationId`          | No     |
| `UserNotifications`    | `IX_UserNotifications_IsRead`                  | No     |
| `Conversations`        | PK (`StudentId` + `InstructorId` + `CourseId`) | Yes    |
| `Conversations`        | `IX_Conversations_LastMessageAt`               | No     |
| `ChatMessages`         | `IX_ChatMessages_ConversationId_CreatedAt`     | No     |
| `ChatMessages`         | `IX_ChatMessages_IsRead`                       | No     |

### 4.4 Delete Behaviors

| Relationship                                        | Behavior | Ghi chú                                          |
| --------------------------------------------------- | -------- | ------------------------------------------------ |
| UserActionToken → ApplicationUser                   | Cascade  | Xóa user → xóa token                             |
| ApplicationUser → Province/Occupation/Level         | SetNull  | Xóa danh mục → user giữ nguyên, FK về null       |
| Tree entity → Parent (self)                         | NoAction | Không tự động xóa cha khi xóa con                |
| Course → CourseType                                 | Restrict | Không xóa loại khóa học đang có khóa học         |
| Course → Creator (User)                             | Restrict | Không xóa user đang là tác giả khóa học          |
| Course → Tag / SubjectCategory                      | SetNull  | Xóa tag/danh mục → khóa học giữ nguyên           |
| CourseSection → Course                              | Cascade  | Xóa khóa học → xóa các chương                    |
| Lesson → CourseSection                              | Cascade  | Xóa chương → xóa bài học                         |
| Video / Resource / Article → Lesson                 | Cascade  | Xóa bài học → xóa nội dung (1:1)                 |
| Exam → Creator (User)                               | Restrict | Không xóa user đang là tác giả đề thi            |
| Exam → ExamCategory                                 | SetNull  | Xóa danh mục → đề thi vẫn còn                    |
| Exam → Course                                       | SetNull  | Xóa khóa học → đề thi vẫn còn (chuyển về bán lẻ) |
| Exam → Lesson                                       | SetNull  | Xóa bài học → đề thi vẫn còn                     |
| Question → Creator (User)                           | Restrict | Không xóa user đang là tác giả câu hỏi           |
| QuestionOption → Question                           | Cascade  | Xóa câu hỏi → xóa lựa chọn                       |
| ExamQuestion → Exam                                 | Cascade  | Xóa đề thi → xóa liên kết câu hỏi                |
| ExamQuestion → Question                             | Restrict | Không xóa câu hỏi đang được dùng trong đề thi    |
| ExamAttempt → Exam                                  | Cascade  | Xóa đề thi → xóa lịch sử làm bài                 |
| ExamAttempt → User                                  | Restrict | Không xóa user có lịch sử thi                    |
| AttemptQuestion / AttemptAnswer → ExamAttempt       | Cascade  | Xóa bài làm → xóa chi tiết                       |
| AttemptQuestion / AttemptAnswer → Question          | Restrict | Không xóa câu hỏi đang có trong bài làm          |
| AttemptAnswer → QuestionOption                      | SetNull  | Xóa lựa chọn → đáp án giữ nguyên                 |
| Enrollment → User                                   | Restrict | Không xóa user đã ghi danh                       |
| Enrollment → Course                                 | Cascade  | Xóa khóa học → xóa ghi danh                      |
| Enrollment → PaymentOrder                           | SetNull  | Xóa đơn thanh toán → ghi danh vẫn còn            |
| ExamEnrollment → User                               | Restrict | Không xóa user đã mua đề                         |
| ExamEnrollment → Exam                               | Cascade  | Xóa đề bán lẻ → xóa ghi danh                     |
| ExamEnrollment → PaymentOrder                       | SetNull  | Xóa đơn thanh toán → ghi danh vẫn còn            |
| UserDocument → User                                 | Cascade  | Xóa user → xóa tài liệu                          |
| UserDocument → CAT_InstructorApplicationRequirement | Restrict | Không xóa yêu cầu đang có tài liệu               |
| InstructorRequest → User                            | Cascade  | Xóa user → xóa yêu cầu                           |
| Voucher → CAT_VoucherType                           | Restrict | Không xóa loại voucher đang có voucher           |
| UserVoucher → User                                  | Restrict | Không xóa user đã nhận voucher                   |
| UserVoucher → Voucher                               | Cascade  | Xóa voucher → xóa bản ghi nhận voucher           |
| UserVoucher → PaymentOrder                          | SetNull  | Xóa đơn thanh toán → voucher vẫn còn             |
| PaymentOrder → User                                 | Restrict | Không xóa user có đơn thanh toán                 |
| PaymentOrder → Voucher                              | SetNull  | Xóa voucher → đơn thanh toán vẫn còn             |
| PaymentTransaction → PaymentOrder                   | SetNull  | Xóa đơn → giao dịch vẫn còn (audit trail)        |
| Certificate → User                                  | Cascade  | Xóa user → xóa chứng chỉ                         |
| Certificate → Course                                | SetNull  | Xóa khóa học → chứng chỉ vẫn còn                 |
| Certificate → Exam                                  | SetNull  | Xóa đề thi → chứng chỉ vẫn còn                   |
| CourseComment → User                                | Cascade  | Xóa user → xóa bình luận                         |
| CourseComment → Course                              | Cascade  | Xóa khóa học → xóa bình luận                     |
| CourseComment → ParentComment (self)                | Restrict | Không xóa bình luận cha nếu có bình luận con     |
| ExamComment → User                                  | Cascade  | Xóa user → xóa bình luận                         |
| ExamComment → Exam                                  | Cascade  | Xóa đề thi → xóa bình luận                       |
| ExamComment → ParentComment (self)                  | Restrict | Không xóa bình luận cha nếu có bình luận con     |
| Notification → CAT_NotificationType                 | Restrict | Không xóa loại thông báo đang có thông báo       |
| UserNotification → Notification                     | Cascade  | Xóa thông báo → xóa trạng thái đọc               |
| UserNotification → User                             | Cascade  | Xóa user → xóa thông báo đã nhận                 |
| Conversation → Student (User)                       | Restrict | Không xóa student có phòng chat                  |
| Conversation → Instructor (User)                    | Restrict | Không xóa instructor có phòng chat               |
| Conversation → Course                               | SetNull  | Xóa khóa học → phòng chat vẫn còn                |
| ChatMessage → Conversation                          | Cascade  | Xóa phòng chat → xóa tin nhắn                    |
| ChatMessage → Sender (User)                         | Restrict | Không xóa user đã gửi tin nhắn                   |

---

## 5. ApplicationDbContext

File: `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`

### 5.1 Định nghĩa

```csharp
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Identity tables: tự động qua IdentityDbContext

    // Custom tables
    public DbSet<UserActionToken> UserActionTokens { get; set; }

    // Catalog tables (12)
    public DbSet<CAT_SubjectCategory> CAT_SubjectCategories { get; set; }
    public DbSet<CAT_Province> CAT_Provinces { get; set; }
    public DbSet<CAT_Occupation> CAT_Occupations { get; set; }
    public DbSet<CAT_ExamCategory> CAT_ExamCategories { get; set; }
    public DbSet<CAT_DocumentType> CAT_DocumentTypes { get; set; }
    public DbSet<CAT_CourseType> CAT_CourseTypes { get; set; }
    public DbSet<CAT_VoucherType> CAT_VoucherTypes { get; set; }
    public DbSet<CAT_InstructorApplicationRequirement> CAT_InstructorApplicationRequirements { get; set; }
    public DbSet<CAT_Level> CAT_Levels { get; set; }
    public DbSet<CAT_Tag> CAT_Tags { get; set; }
    public DbSet<CAT_GradingRule> CAT_GradingRules { get; set; }
    public DbSet<CAT_NotificationType> CAT_NotificationTypes { get; set; }

    // Core business tables (28)
    public DbSet<Course> Courses { get; set; }
    public DbSet<Exam> Exams { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<QuestionOption> QuestionOptions { get; set; }
    public DbSet<ExamQuestion> ExamQuestions { get; set; }
    public DbSet<ExamAttempt> ExamAttempts { get; set; }
    public DbSet<AttemptQuestion> AttemptQuestions { get; set; }
    public DbSet<AttemptAnswer> AttemptAnswers { get; set; }
    public DbSet<Enrollment> Enrollments { get; set; }
    public DbSet<ExamEnrollment> ExamEnrollments { get; set; }
    public DbSet<CourseSection> CourseSections { get; set; }
    public DbSet<Lesson> Lessons { get; set; }
    public DbSet<Video> Videos { get; set; }
    public DbSet<Resource> Resources { get; set; }
    public DbSet<Article> Articles { get; set; }
    public DbSet<UserDocument> UserDocuments { get; set; }
    public DbSet<InstructorRequest> InstructorRequests { get; set; }
    public DbSet<Voucher> Vouchers { get; set; }
    public DbSet<UserVoucher> UserVouchers { get; set; }
    public DbSet<PaymentOrder> PaymentOrders { get; set; }
    public DbSet<PaymentTransaction> PaymentTransactions { get; set; }
    public DbSet<Certificate> Certificates { get; set; }
    public DbSet<CourseComment> CourseComments { get; set; }
    public DbSet<ExamComment> ExamComments { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<UserNotification> UserNotifications { get; set; }
    public DbSet<Conversation> Conversations { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
}
```

### 5.2 Fluent API Configurations

OnModelCreating thiết lập:

**1. ApplicationUser → Province/Occupation/Level** (SetNull)

```csharp
builder.Entity<ApplicationUser>(entity =>
{
    entity.HasOne(e => e.Province).WithMany().HasForeignKey(e => e.ProvinceId)
        .OnDelete(DeleteBehavior.SetNull);
    entity.HasOne(e => e.Occupation).WithMany().HasForeignKey(e => e.OccupationId)
        .OnDelete(DeleteBehavior.SetNull);
    entity.HasOne(e => e.Level).WithMany().HasForeignKey(e => e.LevelId)
        .OnDelete(DeleteBehavior.SetNull);
});
```

**2. Tree entities — self-referencing FK** (NoAction, unique Code index)

```csharp
// Áp dụng cho: CAT_ExamCategory, CAT_SubjectCategory, CAT_Province, CAT_Occupation
builder.Entity<CAT_ExamCategory>(entity =>
{
    entity.HasIndex(e => e.Code).IsUnique();
    entity.HasIndex(e => e.Name);
    entity.HasIndex(e => e.ParentId);
    entity.HasIndex(e => e.Status);

    entity.HasOne(e => e.Parent)
        .WithMany(e => e.Children)
        .HasForeignKey(e => e.ParentId)
        .OnDelete(DeleteBehavior.NoAction);
});
```

**3. Flat entities** (unique Code + Name/Status indexes)

```csharp
// Áp dụng cho: CAT_CourseType, CAT_DocumentType, CAT_VoucherType,
// CAT_Tag, CAT_InstructorApplicationRequirement, CAT_Level
builder.Entity<CAT_CourseType>(entity =>
{
    entity.HasIndex(e => e.Code).IsUnique();
    entity.HasIndex(e => e.Name);
    entity.HasIndex(e => e.Status);
});
```

**4. CAT_GradingRule** (thêm check constraint)

```csharp
builder.Entity<CAT_GradingRule>(entity =>
{
    entity.HasIndex(e => e.Code).IsUnique();
    entity.HasIndex(e => e.Name);
    entity.HasIndex(e => e.Status);
    entity.ToTable(t => t.HasCheckConstraint("CK_CAT_GradingRules_ScoreRange",
        "\"MinScore\" <= \"MaxScore\""));
});
```

**5. UserActionToken → ApplicationUser** (Cascade)

```csharp
builder.Entity<UserActionToken>(entity =>
{
    entity.HasIndex(e => e.TokenHash).IsUnique();
    entity.HasOne(e => e.User)
        .WithMany(u => u.ListUserActionToken)
        .HasForeignKey(e => e.UserId)
        .OnDelete(DeleteBehavior.Cascade);
});
```

**6. Course** (FKs: CourseType Restrict, Creator Restrict, Tag/SubjectCategory SetNull)

```csharp
builder.Entity<Course>(entity =>
{
    entity.HasIndex(e => e.CourseTypeId);
    entity.HasIndex(e => e.CreatorId);
    entity.HasIndex(e => e.TagId);
    entity.HasIndex(e => e.SubjectCategoryId);
    entity.HasIndex(e => e.Status);

    entity.HasOne(e => e.CourseType).WithMany(e => e.Courses)
        .HasForeignKey(e => e.CourseTypeId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Creator).WithMany(e => e.CreatedCourses)
        .HasForeignKey(e => e.CreatorId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Tag).WithMany(e => e.Courses)
        .HasForeignKey(e => e.TagId).OnDelete(DeleteBehavior.SetNull);
    entity.HasOne(e => e.SubjectCategory).WithMany(e => e.Courses)
        .HasForeignKey(e => e.SubjectCategoryId).OnDelete(DeleteBehavior.SetNull);
});
```

**7. Exam** (FK: Creator Restrict, Course SetNull, ExamCategory SetNull, Lesson 1:1 SetNull)

```csharp
builder.Entity<Exam>(entity =>
{
    entity.HasIndex(e => e.CreatorId);
    entity.HasIndex(e => e.CourseId);
    entity.HasIndex(e => e.ExamCategoryId);
    entity.HasIndex(e => e.Status);

    entity.HasOne(e => e.Creator).WithMany(e => e.CreatedExams)
        .HasForeignKey(e => e.CreatorId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Course).WithMany(e => e.Exams)
        .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.SetNull);
    entity.HasOne(e => e.ExamCategory).WithMany(e => e.Exams)
        .HasForeignKey(e => e.ExamCategoryId).OnDelete(DeleteBehavior.SetNull);
    entity.HasOne(e => e.Lesson).WithOne()
        .HasForeignKey<Exam>(e => e.LessonId).OnDelete(DeleteBehavior.SetNull);
});
```

**8. Question → QuestionOption** (Cascade)

```csharp
builder.Entity<Question>(entity =>
{
    entity.HasIndex(e => e.CreatorId);
    entity.HasIndex(e => e.Status);
    entity.HasOne(e => e.Creator).WithMany(e => e.CreatedQuestions)
        .HasForeignKey(e => e.CreatorId).OnDelete(DeleteBehavior.Restrict);
});

builder.Entity<QuestionOption>(entity =>
{
    entity.HasIndex(e => e.QuestionId);
    entity.HasOne(e => e.Question).WithMany(e => e.Options)
        .HasForeignKey(e => e.QuestionId).OnDelete(DeleteBehavior.Cascade);
});
```

**9. ExamQuestion** (N:N, PK composite, Cascade theo Exam — Restrict theo Question)

```csharp
builder.Entity<ExamQuestion>(entity =>
{
    entity.HasKey(e => new { e.ExamId, e.QuestionId });
    entity.HasIndex(e => e.QuestionId);

    entity.HasOne(e => e.Exam).WithMany(e => e.ExamQuestions)
        .HasForeignKey(e => e.ExamId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.Question).WithMany(e => e.ExamQuestions)
        .HasForeignKey(e => e.QuestionId).OnDelete(DeleteBehavior.Restrict);
});
```

**10. ExamAttempt → AttemptQuestion / AttemptAnswer** (Cascade + unique `(AttemptId, QuestionId)`)

```csharp
builder.Entity<ExamAttempt>(entity =>
{
    entity.HasIndex(e => e.ExamId);
    entity.HasIndex(e => e.UserId);

    entity.HasOne(e => e.Exam).WithMany(e => e.Attempts)
        .HasForeignKey(e => e.ExamId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.User).WithMany(e => e.ExamAttempts)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
});

builder.Entity<AttemptQuestion>(entity =>
{
    entity.HasIndex(e => new { e.AttemptId, e.QuestionId }).IsUnique();
    entity.HasIndex(e => e.QuestionId);

    entity.HasOne(e => e.Attempt).WithMany(e => e.AttemptQuestions)
        .HasForeignKey(e => e.AttemptId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.Question).WithMany()
        .HasForeignKey(e => e.QuestionId).OnDelete(DeleteBehavior.Restrict);
});

builder.Entity<AttemptAnswer>(entity =>
{
    entity.HasIndex(e => new { e.AttemptId, e.QuestionId }).IsUnique();
    entity.HasIndex(e => e.QuestionId);
    entity.HasIndex(e => e.SelectedOptionId);

    entity.HasOne(e => e.Attempt).WithMany(e => e.AttemptAnswers)
        .HasForeignKey(e => e.AttemptId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.Question).WithMany()
        .HasForeignKey(e => e.QuestionId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.SelectedOption).WithMany()
        .HasForeignKey(e => e.SelectedOptionId).OnDelete(DeleteBehavior.SetNull);
});
```

**11. Enrollment / ExamEnrollment** (PK composite, User Restrict — Course/Exam Cascade, PaymentOrder SetNull)

```csharp
builder.Entity<Enrollment>(entity =>
{
    entity.HasKey(e => new { e.UserId, e.CourseId });
    entity.HasIndex(e => e.CourseId);
    entity.HasIndex(e => e.Status);
    entity.HasIndex(e => e.PaymentOrderId);

    entity.HasOne(e => e.User).WithMany(e => e.Enrollments)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Course).WithMany(e => e.Enrollments)
        .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.PaymentOrder).WithMany(e => e.Enrollments)
        .HasForeignKey(e => e.PaymentOrderId).OnDelete(DeleteBehavior.SetNull);
});

builder.Entity<ExamEnrollment>(entity =>
{
    entity.HasKey(e => new { e.UserId, e.ExamId });
    entity.HasIndex(e => e.ExamId);
    entity.HasIndex(e => e.Status);
    entity.HasIndex(e => e.PaymentOrderId);

    entity.HasOne(e => e.User).WithMany(e => e.ExamEnrollments)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Exam).WithMany(e => e.Enrollments)
        .HasForeignKey(e => e.ExamId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.PaymentOrder).WithMany(e => e.ExamEnrollments)
        .HasForeignKey(e => e.PaymentOrderId).OnDelete(DeleteBehavior.SetNull);
});
```

**12. CourseSection → Lesson → Video/Resource/Article** (Cascade dọc theo cây)

```csharp
builder.Entity<CourseSection>(entity =>
{
    entity.HasIndex(e => e.CourseId);
    entity.HasOne(e => e.Course).WithMany(e => e.Sections)
        .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
});

builder.Entity<Lesson>(entity =>
{
    entity.HasIndex(e => e.SectionId);
    entity.HasOne(e => e.Section).WithMany(e => e.Lessons)
        .HasForeignKey(e => e.SectionId).OnDelete(DeleteBehavior.Cascade);
});

builder.Entity<Video>(entity =>
{
    entity.HasIndex(e => e.LessonId).IsUnique();
    entity.HasIndex(e => e.VideoStatus);
    entity.HasIndex(e => e.JobId);

    entity.HasOne(e => e.Lesson).WithOne()
        .HasForeignKey<Video>(e => e.LessonId).OnDelete(DeleteBehavior.Cascade);
});

builder.Entity<Resource>(entity =>
{
    entity.HasIndex(e => e.LessonId).IsUnique();
    entity.HasIndex(e => e.DocumentTypeId);

    entity.HasOne(e => e.Lesson).WithOne()
        .HasForeignKey<Resource>(e => e.LessonId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.DocumentType).WithMany(e => e.Resources)
        .HasForeignKey(e => e.DocumentTypeId).OnDelete(DeleteBehavior.SetNull);
});

builder.Entity<Article>(entity =>
{
    entity.HasIndex(e => e.LessonId).IsUnique();

    entity.HasOne(e => e.Lesson).WithOne()
        .HasForeignKey<Article>(e => e.LessonId).OnDelete(DeleteBehavior.Cascade);
});
```

**13. UserDocument / InstructorRequest** (User Cascade, ApplicationType Restrict)

```csharp
builder.Entity<UserDocument>(entity =>
{
    entity.HasIndex(e => e.UserId);
    entity.HasIndex(e => e.ApplicationTypeId);
    entity.HasIndex(e => e.Status);

    entity.HasOne(e => e.User).WithMany(e => e.UserDocuments)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.ApplicationType).WithMany(e => e.UserDocuments)
        .HasForeignKey(e => e.ApplicationTypeId).OnDelete(DeleteBehavior.Restrict);
});

builder.Entity<InstructorRequest>(entity =>
{
    entity.HasIndex(e => e.UserId);
    entity.HasOne(e => e.User).WithMany(e => e.InstructorRequests)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
});
```

**14. Voucher / UserVoucher** (PK composite, User Restrict — Voucher Cascade, PaymentOrder SetNull)

```csharp
builder.Entity<Voucher>(entity =>
{
    entity.HasIndex(e => e.Code).IsUnique();
    entity.HasIndex(e => e.VoucherTypeId);
    entity.HasIndex(e => e.Status);

    entity.HasOne(e => e.VoucherType).WithMany(e => e.Vouchers)
        .HasForeignKey(e => e.VoucherTypeId).OnDelete(DeleteBehavior.Restrict);
});

builder.Entity<UserVoucher>(entity =>
{
    entity.HasKey(e => new { e.UserId, e.VoucherId });
    entity.HasIndex(e => e.VoucherId);
    entity.HasIndex(e => e.PaymentOrderId);

    entity.HasOne(e => e.User).WithMany(e => e.UserVouchers)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Voucher).WithMany(e => e.UserVouchers)
        .HasForeignKey(e => e.VoucherId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.PaymentOrder).WithMany()
        .HasForeignKey(e => e.PaymentOrderId).OnDelete(DeleteBehavior.SetNull);
});
```

**15. PaymentOrder / PaymentTransaction** (User Restrict, Voucher SetNull, Transaction SetNull)

```csharp
builder.Entity<PaymentOrder>(entity =>
{
    entity.HasIndex(e => e.Code).IsUnique();
    entity.HasIndex(e => e.UserId);
    entity.HasIndex(e => e.VoucherId);
    entity.HasIndex(e => e.OrderStatus);

    entity.HasOne(e => e.User).WithMany()
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Voucher).WithMany()
        .HasForeignKey(e => e.VoucherId).OnDelete(DeleteBehavior.SetNull);
});

builder.Entity<PaymentTransaction>(entity =>
{
    entity.HasIndex(e => e.GatewayTransactionId).IsUnique();
    entity.HasIndex(e => e.PaymentOrderId);
    entity.HasIndex(e => e.PaymentCode);
    entity.HasIndex(e => e.ProcessStatus);

    entity.HasOne(e => e.PaymentOrder).WithMany(e => e.Transactions)
        .HasForeignKey(e => e.PaymentOrderId).OnDelete(DeleteBehavior.SetNull);
});
```

**16. Certificate** (User Cascade, Course/Exam SetNull, CertificateNumber unique)

```csharp
builder.Entity<Certificate>(entity =>
{
    entity.HasIndex(e => e.UserId);
    entity.HasIndex(e => e.CourseId);
    entity.HasIndex(e => e.ExamId);
    entity.HasIndex(e => e.CertificateNumber).IsUnique();

    entity.HasOne(e => e.User).WithMany(e => e.Certificates)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.Course).WithMany(e => e.Certificates)
        .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.SetNull);
    entity.HasOne(e => e.Exam).WithMany(e => e.Certificates)
        .HasForeignKey(e => e.ExamId).OnDelete(DeleteBehavior.SetNull);
});
```

**17. CourseComment / ExamComment** (User Cascade, Course/Exam Cascade, ParentComment Restrict)

```csharp
builder.Entity<CourseComment>(entity =>
{
    entity.HasIndex(e => e.UserId);
    entity.HasIndex(e => e.CourseId);

    entity.HasOne(e => e.User).WithMany(e => e.CourseComments)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.Course).WithMany(e => e.Comments)
        .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.ParentComment).WithMany(e => e.Replies)
        .HasForeignKey(e => e.ParentCommentId).OnDelete(DeleteBehavior.Restrict);
});

builder.Entity<ExamComment>(entity =>
{
    entity.HasIndex(e => e.UserId);
    entity.HasIndex(e => e.ExamId);

    entity.HasOne(e => e.User).WithMany(e => e.ExamComments)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.Exam).WithMany(e => e.Comments)
        .HasForeignKey(e => e.ExamId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.ParentComment).WithMany(e => e.Replies)
        .HasForeignKey(e => e.ParentCommentId).OnDelete(DeleteBehavior.Restrict);
});
```

**18. CAT_NotificationType** (unique Code + Name/Status indexes)

```csharp
builder.Entity<CAT_NotificationType>(entity =>
{
    entity.HasIndex(e => e.Code).IsUnique();
    entity.HasIndex(e => e.Name);
    entity.HasIndex(e => e.Status);
});
```

**19. Notification → CAT_NotificationType** (Restrict)

```csharp
builder.Entity<Notification>(entity =>
{
    entity.HasIndex(e => e.NotificationTypeId);
    entity.HasIndex(e => e.CreatedAt);
    entity.HasIndex(e => new { e.EntityType, e.EntityId });

    entity.HasOne(e => e.NotificationType).WithMany(e => e.Notifications)
        .HasForeignKey(e => e.NotificationTypeId).OnDelete(DeleteBehavior.Restrict);
});
```

**20. UserNotification** (PK composite: NotificationId + UserId, Cascade both)

```csharp
builder.Entity<UserNotification>(entity =>
{
    entity.HasKey(e => new { e.NotificationId, e.UserId });
    entity.HasIndex(e => e.NotificationId);
    entity.HasIndex(e => e.IsRead);

    entity.HasOne(e => e.Notification).WithMany(e => e.UserNotifications)
        .HasForeignKey(e => e.NotificationId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.User).WithMany(e => e.UserNotifications)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
});
```

**21. Conversation** (unique composite: StudentId + InstructorId + CourseId)

```csharp
builder.Entity<Conversation>(entity =>
{
    entity.HasIndex(e => new { e.StudentId, e.InstructorId, e.CourseId }).IsUnique();
    entity.HasIndex(e => e.LastMessageAt);

    entity.HasOne(e => e.Student).WithMany(e => e.StudentConversations)
        .HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Instructor).WithMany(e => e.InstructorConversations)
        .HasForeignKey(e => e.InstructorId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Course).WithMany(e => e.Conversations)
        .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.SetNull);
});
```

**22. ChatMessage** (index: ConversationId + CreatedAt, IsRead)

```csharp
builder.Entity<ChatMessage>(entity =>
{
    entity.HasIndex(e => new { e.ConversationId, e.CreatedAt });
    entity.HasIndex(e => e.IsRead);

    entity.HasOne(e => e.Conversation).WithMany(e => e.Messages)
        .HasForeignKey(e => e.ConversationId).OnDelete(DeleteBehavior.Cascade);
    entity.HasOne(e => e.Sender).WithMany(e => e.SentMessages)
        .HasForeignKey(e => e.SenderId).OnDelete(DeleteBehavior.Restrict);
});
```

### 5.3 Global Query Filter

```csharp
builder.Entity<ApplicationUser>()
    .HasQueryFilter(x => x.Status != GeneralStatus.Deleted);
```

Các entity CAT\_\* mặc định không có global filter — soft delete do repository xử lý qua `IsDuplicateCode`.

### 5.4 SaveChangesAsync override

```csharp
public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    var entries = ChangeTracker.Entries()
        .Where(e => e.Entity is ApplicationUser || e.Entity is BaseEntity)
        .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

    foreach (var entry in entries)
    {
        var now = DateTime.UtcNow;

        if (entry.Property("UpdatedAt") != null)
            entry.Property("UpdatedAt").CurrentValue = now;

        if (entry.State == EntityState.Added && entry.Property("CreatedAt") != null)
            entry.Property("CreatedAt").CurrentValue = now;
    }

    return base.SaveChangesAsync(cancellationToken);
}
```

Xử lý tự động cho **tất cả entity kế thừa BaseEntity** (13 CAT + UserActionToken + các entity Core kế thừa BaseEntity) + ApplicationUser.

### 5.5 Các điểm quan trọng

| Thành phần                           | Mô tả                                                     |
| ------------------------------------ | --------------------------------------------------------- |
| `IdentityDbContext<ApplicationUser>` | Kế thừa Identity, tự động tạo 7 bảng AspNet\*             |
| 41 DbSet                             | 12 CAT + 1 UserActionToken + 28 core business             |
| Fluent API                           | Indexes, delete behaviors, check constraint, PK composite |
| `HasQueryFilter`                     | Global filter: loại trừ user có `Status == Deleted`       |
| `SaveChangesAsync` override          | Auto-assign `CreatedAt`/`UpdatedAt` cho mọi entity        |

---

## 6. Migrations

### 6.1 Cấu trúc thư mục

```
Presentation.Context/                          # DbContext project
  Migrations/                                  # Thư mục migrations
    20260829062243_InitialCreatePostgres.cs     # Migration PostgreSQL (toàn bộ schema)
    20260829062243_InitialCreatePostgres.Designer.cs
    20260829135128_FixTimestampWithTimeZone.cs   # Fix column types for PostgreSQL
    20260829135128_FixTimestampWithTimeZone.Designer.cs
    20260831135837_AddNotificationSeedRolesAndAdmin.cs  # Thêm Notification, seed Roles + Admin
    20260831135837_AddNotificationSeedRolesAndAdmin.Designer.cs
    20260831142520_AddConversationAndChatMessage.cs     # Thêm Conversation, ChatMessage
    20260831142520_AddConversationAndChatMessage.Designer.cs
    20260906095955_AddExamCategoryToExamAndRemoveCourseDocumentCategory.cs  # Thêm FK ExamCategoryId, xóa 2 bảng CAT
    20260906095955_AddExamCategoryToExamAndRemoveCourseDocumentCategory.Designer.cs
    ApplicationDbContextModelSnapshot.cs        # Full snapshot của model hiện tại (auto-gen)
  initalization/                               # Seed data configurations
    RoleInitalization.cs                       # IEntityTypeConfiguration<IdentityRole>
    UserInitalization.cs                       # IEntityTypeConfiguration<ApplicationUser>
```

**Giải thích file migration:**

- `{Timestamp}_{Name}.cs` — code Up/Down do developer viết + auto-gen
- `{Timestamp}_{Name}.Designer.cs` — EF tự sinh, **không sửa tay** (chứa metadata của migration)
- `ApplicationDbContextModelSnapshot.cs` — ảnh chụp toàn bộ model, **không sửa tay**, EF dùng để diff khi add migration mới

### 6.2 Migration hiện có

| Migration                                                             | Mô tả                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |
| --------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `20260829062243_InitialCreatePostgres`                                | Tạo **toàn bộ** schema PostgreSQL: 7 Identity + 13 CAT + 24 core business + UserActionTokens + \_\_EFMigrationsHistory. Bao gồm: Courses, CourseSections, Lessons, Videos, Resources, Articles, Exams, Questions, QuestionOptions, ExamQuestions, ExamAttempts, AttemptQuestions, AttemptAnswers, Enrollments, ExamEnrollments, Vouchers, UserVouchers, UserDocuments, InstructorRequests, PaymentOrders, PaymentTransactions, Certificates, CourseComments, ExamComments |
| `20260829135128_FixTimestampWithTimeZone`                             | Fix column types: chuyển `datetime(6)` → `timestamp with time zone` cho tất cả DateTime fields, `longtext` → `text` cho Description, `tinyint(1)` → `boolean` cho IsDefault/IsPass. Áp dụng cho: BaseEntity, ApplicationUser, UserActionToken, ExamAttempt, Enrollment, ExamEnrollment, Voucher, UserVoucher, PaymentOrder, PaymentTransaction, Certificate, UserDocument                                                                                                 |
| `20260831135837_AddNotificationSeedRolesAndAdmin`                     | Thêm bảng `CAT_NotificationTypes`, `Notifications`, `UserNotifications`. Seed 4 roles (Admin, Maintainer, Instructor, User) và admin user (admin@edumy.com)                                                                                                                                                                                                                                                                                                               |
| `20260831142520_AddConversationAndChatMessage`                        | Thêm bảng `Conversations` và `ChatMessages` cho tính năng Q&A chat giữa Student và Instructor                                                                                                                                                                                                                                                                                                                                                                             |
| `20260906095955_AddExamCategoryToExamAndRemoveCourseDocumentCategory` | Thêm cột `ExamCategoryId` (FK → CAT_ExamCategories) vào bảng Exams. Xóa bảng `CAT_CourseCategories` và `CAT_DocumentCategories`                                                                                                                                                                                                                                                                                                                                           |

### 6.3 Cấu hình dự án (quan trọng)

| Yếu tố                   | Giá trị                                                                                |
| ------------------------ | -------------------------------------------------------------------------------------- |
| **DbContext project**    | `Presentation.Context`                                                                 |
| **Startup project**      | `Presentation.SystemManagement.API`                                                    |
| **Namespace migrations** | `Presentation.Context.Migrations`                                                      |
| **Database provider**    | `Npgsql.EntityFrameworkCore.PostgreSQL` (PostgreSQL)                                   |
| **Design package**       | `Microsoft.EntityFrameworkCore.Design 8.0.14` (trong API project, `PrivateAssets=all`) |
| **Output migrations**    | Mặc định: thư mục `Migrations/` trong DbContext project                                |

### 6.4 Các thao tác Migration

#### 6.4.1 Tạo migration mới

```bash
dotnet ef migrations add {MigrationName} \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

Ví dụ:

```bash
dotnet ef migrations add AddNewCatalogField \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

**Quy tắc đặt tên Migration:**

- PascalCase, mô tả rõ hành động + đối tượng
- Ví dụ: `AddEmailIndex`, `UpdateUserTable`, `SeedDefaultRoles`, `AddUserActionTokenStatusColumn`

#### 6.4.2 Áp dụng migration vào database

```bash
# Áp dụng tất cả migration chưa chạy
dotnet ef database update \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API

# Áp dụng đến một migration cụ thể (roll-forward)
dotnet ef database update InitialCreatePostgres \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

#### 6.4.3 Rollback migration

```bash
# Rollback về migration cụ thể (hủy các migration sau nó)
dotnet ef database update {TargetMigrationName} \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API

# Rollback về 0 (xóa hết bảng)
dotnet ef database update 0 \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

#### 6.4.4 Xoá migration (chưa apply)

```bash
dotnet ef migrations remove \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

#### 6.4.5 Tạo script SQL

```bash
# Script từ migration đầu đến cuối
dotnet ef migrations script \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API

# Script từ migration A đến migration B
dotnet ef migrations script InitialCreatePostgres \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API

# Script idempotent (kiểm tra trước khi chạy)
dotnet ef migrations script --idempotent \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

#### 6.4.6 Liệt kê migrations

```bash
dotnet ef migrations list \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

### 6.5 Seed Data Migration

#### 6.5.1 Cách triển khai (đúng dự án)

Dùng `IEntityTypeConfiguration<T>` — EF Core tự động phát hiện qua `base.OnModelCreating(builder)`:

File: `Presentation.Context/initalization/RoleInitalization.cs`

```csharp
public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole
            {
                Id = "12e2cfc7-0105-4f40-af8f-d65fa9dd4c01",
                Name = SystemRole.Admin.ToRoleName(),
                NormalizedName = SystemRole.Admin.ToRoleName().ToUpperInvariant()
            },
            new IdentityRole
            {
                Id = "7a41c19b-c36b-4e6a-a28d-1926c0c21db3",
                Name = SystemRole.Maintainer.ToRoleName(),
                NormalizedName = SystemRole.Maintainer.ToRoleName().ToUpperInvariant()
            },
            new IdentityRole
            {
                Id = "55e2deae-4f70-4e8c-8f15-38b81db6a2a0",
                Name = SystemRole.Instructor.ToRoleName(),
                NormalizedName = SystemRole.Instructor.ToRoleName().ToUpperInvariant()
            },
            new IdentityRole
            {
                Id = "d7c8fc38-4e59-4d6d-b873-1df25f826359",
                Name = SystemRole.User.ToRoleName(),
                NormalizedName = SystemRole.User.ToRoleName().ToUpperInvariant()
            }
        );
    }
}
```

### 6.6 Migration và Git

#### 6.6.1 Quy tắc commit

- **Luôn commit cả 3 file** của migration: `{name}.cs` + `{name}.Designer.cs` + `ModelSnapshot.cs`
- **Không sửa tay** file Designer.cs và ModelSnapshot.cs
- **Rebase nhánh cẩn thận**: nếu hai nhánh cùng thêm migration, sẽ xung đột số thứ tự

#### 6.6.2 Kiểm tra trước khi commit

```bash
# 1. Kiểm tra migration mới có sinh ra đúng không
dotnet ef migrations list

# 2. Kiểm tra model có đồng bộ với snapshot không
dotnet ef migrations has-missing-model-changes

# 3. Build toàn solution
dotnet build

# 4. Xem xét file migration trước khi commit
git diff --cached
```

### 6.7 Migration trong CI/CD

Với môi trường production, **không dùng** `dotnet ef database update` tự động. Thay vào đó:

1. **Tạo script SQL** từ migration:

    ```bash
    dotnet ef migrations script --idempotent -o deploy/migration.sql
    ```

2. **Chạy script thủ công** hoặc qua công cụ database migration (Flyway, Liquibase, GitHub Actions)

3. Hoặc dùng **code-first** với `context.Database.Migrate()` trong startup (chỉ development):
    ```csharp
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.Migrate();
    }
    ```

### 6.8 Xử lý lỗi thường gặp

| Lỗi                                              | Nguyên nhân                                                | Cách xử lý                                                     |
| ------------------------------------------------ | ---------------------------------------------------------- | -------------------------------------------------------------- |
| `No project was found`                           | Sai `--project` path                                       | Kiểm tra đường dẫn đến `.csproj`                               |
| `No DbContext found`                             | Sai `--startup-project` hoặc DbContext không được register | Kiểm tra `AddDbContext<>()` trong Program.cs                   |
| `Cannot remove migration '{name}'`               | Migration đã được apply vào DB                             | `dotnet ef database update {PreviousMigration}` rồi mới remove |
| `An error occurred while accessing the database` | Connection string sai hoặc DB offline                      | Kiểm tra `ConnectionStrings:DbConnection`                      |
| `There is no __EFMigrationsHistory table`        | Chưa apply migration nào                                   | Chạy `dotnet ef database update`                               |

---

## 7. Repository Pattern

### 7.1 Generic Repository Interface

File: `Presentation.Repository/IRepository.cs`

```csharp
public interface IRepository<T> where T : class
{
    void Add(T entity);
    void AddRange(IEnumerable<T> entities);
    void Update(T entity);
    void Update(IEnumerable<T> entities);
    void Delete(T entity);
    void Delete(Expression<Func<T, bool>> where);

    T GetById(int id);
    T Get(Expression<Func<T, bool>> where, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    TDestination Get<TDestination>(Expression<Func<T, bool>> where,
        Expression<Func<T, TDestination>> selector,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);

    IEnumerable<T> GetAll(Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    IEnumerable<T> GetMany(Expression<Func<T, bool>> where,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    IEnumerable<TDestination> GetMany<TDestination>(Expression<Func<T, bool>> where,
        Expression<Func<T, TDestination>> selector,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    IEnumerable<TDestination> GetMany<TDestination>(Expression<Func<T, bool>> where,
        Func<T, TDestination> selector);

    IQueryable<T> AsQueryable();
    void SaveChanges();
}
```

### 7.2 Generic Repository Implementation

File: `Presentation.Repository/Repository.cs`

```csharp
public class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context) { ... }

    public void Add(T entity) { _dbSet.Add(entity); }
    public void AddRange(IEnumerable<T> entities) { _dbSet.AddRange(entities); }
    public void Update(T entity) { _dbSet.Update(entity); }
    public void Delete(T entity) { _dbSet.Remove(entity); }

    public void Delete(Expression<Func<T, bool>> where)
    {
        var entities = _dbSet.Where(where).ToList();
        if (entities.Count == 0) return;
        _dbSet.RemoveRange(entities);
    }

    public T GetById(int id)
    {
        return _dbSet.Find(id)!;
    }

    public T Get(Expression<Func<T, bool>> where,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
    {
        var query = ApplyOrder(_dbSet.Where(where), orderBy);
        return query.FirstOrDefault()!;
    }

    public IEnumerable<T> GetAll(
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
    {
        return ApplyOrder(_dbSet, orderBy).ToList();
    }

    public IQueryable<T> AsQueryable() => _dbSet.AsQueryable();
    public void SaveChanges() => _context.SaveChanges();
}
```

### 7.3 Custom Repositories

Hiện có 17 custom repository riêng cho từng entity domain chính:

| Repository                                   | Entity                                 |
| -------------------------------------------- | -------------------------------------- |
| `CourseRepository`                           | `Course`                               |
| `CourseSectionRepository`                    | `CourseSection`                        |
| `LessonRepository`                           | `Lesson`                               |
| `ExamRepository`                             | `Exam`                                 |
| `ExamCategoryRepository`                     | `CAT_ExamCategory`                     |
| `ResourceRepository`                         | `Resource`                             |
| `NotificationTypeRepository`                 | `CAT_NotificationType`                 |
| `VoucherRepository`                          | `Voucher`                              |
| `VoucherTypeRepository`                      | `CAT_VoucherType`                      |
| `TagRepository`                              | `CAT_Tag`                              |
| `SubjectCategoryRepository`                  | `CAT_SubjectCategory`                  |
| `ProvinceRepository`                         | `CAT_Province`                         |
| `OccupationRepository`                       | `CAT_Occupation`                       |
| `InstructorApplicationRequirementRepository` | `CAT_InstructorApplicationRequirement` |
| `GradingRuleRepository`                      | `CAT_GradingRule`                      |
| `DocumentTypeRepository`                     | `CAT_DocumentType`                     |
| `CourseTypeRepository`                       | `CAT_CourseType`                       |

Generic `Repository<T>` vẫn dùng được cho tất cả entity. Custom repository thêm method đặc thù khi cần.

---

## 8. Generic Service Pattern

File: `Presentation.Services/EntityServices.cs`

### 8.1 Interface

```csharp
public interface IEntityServices<T> where T : class
{
    void Add(T entity);
    void AddRange(IEnumerable<T> entities);
    void Update(T entity);
    void Update(IEnumerable<T> entities);
    void Delete(T entity);
    T GetById(int id);
    T Get(Expression<Func<T, bool>> where);
    IEnumerable<T> GetMany(Expression<Func<T, bool>> where,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
    IEnumerable<T> GetAll();
    Task<bool> IsDuplicateCode(string code, int? id = null);
    void SaveChanges();
}
```

### 8.2 Implementation

```csharp
public class EntityServices<T> : IEntityServices<T> where T : class
{
    private readonly IRepository<T> _repository;

    public EntityServices(IRepository<T> repository) { ... }

    public virtual void Add(T entity) { _repository.Add(entity); }
    public virtual T GetById(int id) { return _repository.GetById(id); }

    // IsDuplicateCode:
    // - reflection để lấy property Code
    // - So sánh case-insensitive: entity.Code.ToLower() == code.ToLower()
    // - Loại trừ entity có Status == Deleted
    // - Loại trừ entity hiện tại nếu id != null
    public virtual Task<bool> IsDuplicateCode(string code, int? id = null) { ... }
}
```

### 8.3 Custom Services

Hiện có các business services chuyên biệt ngoài generic `EntityServices<T>`:

- **CourseService** — Xử lý business logic cho khóa học (tạo, cập nhật, publish)
- **ExamService** — Quản lý đề thi, gán câu hỏi, tính điểm
- **PaymentService** — Xử lý thanh toán SePay webhook, cập nhật trạng thái đơn
- **EnrollmentService** — Quản lý ghi danh, progress tracking
- **CertificateService** — Cấp chứng chỉ sau khi hoàn thành
- **NotificationService** — Gửi thông báo real-time qua SignalR
- **ChatService** — Quản lý tin nhắn Q&A, cập nhật last message

Generic `EntityServices<T>` vẫn dùng cho CRUD cơ bản của CAT entities.

---

## 9. Soft Delete

### 9.1 Cơ chế

Dùng `GeneralStatus` enum thay vì xóa vật lý:

```csharp
public enum GeneralStatus
{
    Deleted = -1,   // Đã xóa
    InActive = 0,   // Vô hiệu hóa
    Active = 1      // Đang hoạt động
}
```

### 9.2 Global Query Filter

```csharp
builder.Entity<ApplicationUser>()
    .HasQueryFilter(x => x.Status != GeneralStatus.Deleted);
```

Chỉ áp dụng cho `ApplicationUser`. Các entity CAT\_\* hiện không có global filter.

### 9.3 IsDuplicateCode

Trong `EntityServices.IsDuplicateCode`, tự động loại trừ entity có `Status == Deleted`, ngăn conflict với dữ liệu đã xóa.

### 9.4 Khi cần lấy entity đã xóa

```csharp
_context.Set<T>()
    .IgnoreQueryFilters()
    .Where(x => x.Status == GeneralStatus.Deleted)
    .ToList();
```

---

## 10. Audit Trail (SaveChanges)

### 10.1 Auto-assign CreatedAt / UpdatedAt

ApplicationDbContext override `SaveChangesAsync`:

```csharp
public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    var entries = ChangeTracker.Entries()
        .Where(e => e.Entity is ApplicationUser || e.Entity is BaseEntity)
        .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

    foreach (var entry in entries)
    {
        var now = DateTime.UtcNow;

        if (entry.Property("UpdatedAt") != null)
            entry.Property("UpdatedAt").CurrentValue = now;

        if (entry.State == EntityState.Added && entry.Property("CreatedAt") != null)
            entry.Property("CreatedAt").CurrentValue = now;
    }

    return base.SaveChangesAsync(cancellationToken);
}
```

### 10.2 Behavior

| Hành động       | CreatedAt             | UpdatedAt             |
| --------------- | --------------------- | --------------------- |
| `Add`           | Set `DateTime.UtcNow` | Set `DateTime.UtcNow` |
| `Modify`        | Không đổi             | Set `DateTime.UtcNow` |
| `Delete` (soft) | Không đổi             | Set `DateTime.UtcNow` |

---

## 11. AutoMapper & Projection

### 11.1 AutoMapper Profile

File: `Presentation.Extensions/AutoMapper/AutoMapperConfiguration.cs`

```csharp
public class AutoMapperConfiguration : Profile
{
    public AutoMapperConfiguration()
    {
        CreateMap<ApplicationUser, UserVM>();
        CreateMap<ApplicationUser, UserProfileResponse>();
    }
}
```

### 11.2 Đăng ký

```csharp
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddMaps(typeof(AutoMapperConfiguration).Assembly);
});
```

### 11.3 Sử dụng với Repository Projection

```csharp
var userDto = _userRepository.Get(
    x => x.Id == userId,
    x => new UserProfileResponse
    {
        UserId = x.Id,
        Email = x.Email,
        FullName = x.FullName
    });
```

Hoặc dùng AutoMapper trong service:

```csharp
var user = _userService.GetById(id);
var vm = _mapper.Map<UserProfileResponse>(user);
```

---

## 12. Dependency Injection

### 12.1 Autofac Modules

File: `Presentation.Extensions/AutofacDependencies/`

```csharp
// EFModule
public class EFModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<HttpContextAccessor>()
            .As<IHttpContextAccessor>().InstancePerLifetimeScope();
        builder.RegisterType<MemoryCache>()
            .As<IMemoryCache>().SingleInstance();
    }
}

// RepositoryModule — auto-scan Presentation.Repository
public class RepositoryModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Repository"))
            .AsImplementedInterfaces().InstancePerLifetimeScope();
    }
}

// ServicesModule — auto-scan Presentation.Services
public class ServicesModule : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.Load("Presentation.Services"))
            .AsImplementedInterfaces().InstancePerLifetimeScope();
    }
}
```

### 12.2 Đăng ký trong Program.cs

```csharp
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(build =>
{
    build.RegisterModule(new EFModule());
    build.RegisterModule(new RepositoryModule());
    build.RegisterModule(new ServicesModule());
});
```

**Cơ chế hoạt động:** Repository và Service được auto-register theo convention — interface `I{Name}Repository` / implementation `{Name}Repository` trong cùng assembly.

### 12.3 DI Chain hoàn chỉnh

```
Controller
  → IEntityServices<CAT_CourseType> (EntityServices<CAT_CourseType>)
    → IRepository<CAT_CourseType> (Repository<CAT_CourseType>)
      → ApplicationDbContext
```

Generic service/repository cho phép inject trực tiếp `IEntityServices<T>` hoặc `IRepository<T>` cho bất kỳ entity nào.

---

## 13. Thao tác CRUD cơ bản

### 13.1 Tạo entity

```csharp
// Qua Service
var category = new CAT_CourseType
{
    Code = "ONL",
    Name = "Online",
    SortOrder = 1
};
_categoryService.Add(category);
_categoryService.SaveChanges();

// Qua Repository (trực tiếp)
_categoryRepository.Add(category);
_categoryRepository.SaveChanges();
```

### 13.2 Đọc entity

```csharp
// By Id
var category = _categoryService.GetById(1);

// Single with condition
var cat = _categoryService.Get(x => x.Code == "ONL");

// Multiple with ordering
var activeCategories = _categoryService.GetMany(
    x => x.Status == GeneralStatus.Active,
    q => q.OrderBy(x => x.SortOrder));

// Projection (chỉ lấy field cần)
var codes = _categoryRepository.GetMany(
    x => x.Status == GeneralStatus.Active,
    x => x.Code);
```

### 13.3 Cập nhật entity

```csharp
var category = _categoryService.GetById(1);
category.Name = "Online (Trực tuyến)";
_categoryService.Update(category);
_categoryService.SaveChanges();
```

### 13.4 Xoá entity (Physical)

```csharp
// Single
_categoryService.Delete(category);

// By condition
_categoryRepository.Delete(x => x.Code == "OBSOLETE");
_categoryRepository.SaveChanges();
```

### 13.5 Soft delete

```csharp
var user = _userService.GetById(userId);
user.Status = GeneralStatus.Deleted;
_userService.Update(user);
_userService.SaveChanges();
```

### 13.6 Kiểm tra duplicate Code

```csharp
// Create: kiểm tra code chưa tồn tại
bool exists = await _categoryService.IsDuplicateCode("ONL");

// Update: loại trừ chính nó
bool exists = await _categoryService.IsDuplicateCode("ONL", currentId: 1);
```

---

## Phụ lục

### A. Cấu trúc database

```
Database: lxctpfwi_edumy_master
  Provider: PostgreSQL
  Tables:
    ├── AspNetUsers                  (ApplicationUser)
    ├── AspNetRoles
    ├── AspNetUserRoles
    ├── AspNetUserClaims
    ├── AspNetRoleClaims
    ├── AspNetUserLogins
    ├── AspNetUserTokens
    ├── UserActionTokens
    ├── CAT_CourseTypes
    ├── CAT_DocumentTypes
    ├── CAT_ExamCategories           (cây — ParentId)
    ├── CAT_GradingRules             (CHECK: MinScore <= MaxScore)
    ├── CAT_InstructorApplicationRequirements
    ├── CAT_Levels
    ├── CAT_NotificationTypes        (Icon, Color)
    ├── CAT_Occupations              (cây — ParentId)
    ├── CAT_Provinces                (cây — ParentId)
    ├── CAT_SubjectCategories        (cây — ParentId)
    ├── CAT_Tags
    ├── CAT_VoucherTypes
    ├── Courses                      (Course)
    ├── CourseSections               (CourseSection)
    ├── Lessons                      (Lesson — LessonType)
    ├── Videos                       (Video)
    ├── Resources                    (Resource)
    ├── Articles                     (Article)
    ├── Exams                        (Exam)
    ├── Questions                    (Question)
    ├── QuestionOptions              (QuestionOption)
    ├── ExamQuestions                (ExamQuestion — PK ExamId+QuestionId)
    ├── ExamAttempts                 (ExamAttempt)
    ├── AttemptQuestions             (AttemptQuestion)
    ├── AttemptAnswers               (AttemptAnswer)
    ├── Enrollments                  (Enrollment — PK UserId+CourseId)
    ├── ExamEnrollments              (ExamEnrollment — PK UserId+ExamId)
    ├── Vouchers                     (Voucher)
    ├── UserVouchers                 (UserVoucher — PK UserId+VoucherId)
    ├── UserDocuments                (UserDocument)
    ├── InstructorRequests           (InstructorRequest)
    ├── PaymentOrders                (PaymentOrder)
    ├── PaymentTransactions          (PaymentTransaction)
    ├── Certificates                 (Certificate)
    ├── CourseComments               (CourseComment)
    ├── ExamComments                 (ExamComment)
    ├── Notifications                (Notification)
    ├── UserNotifications            (UserNotification — PK NotificationId+UserId)
    ├── Conversations                (Conversation)
    └── ChatMessages                 (ChatMessage)
```

### B. Connection String

```json
{
    "ConnectionStrings": {
        "DbConnection": "Host=db.nhathungdev.site;Port=5432;Database=lxctpfwi_edumy_master;Username=...;Password=...;"
    }
}
```

### C. NuGet Packages

| Package                                             | Phiên bản |
| --------------------------------------------------- | --------- |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 8.0.11    |
| `Npgsql.EntityFrameworkCore.PostgreSQL`             | 8.0.x     |
| `Microsoft.EntityFrameworkCore.Design`              | 8.0.14    |
| `AutoMapper`                                        | 16.1.1    |
| `Autofac`                                           | 8.3.0     |

---

> **Tài liệu tham khảo:**
>
> - [Entity Standards](docs/rules/EntityStandards.md)
> - [Database Standards](docs/rules/Database.md)
> - [Patterns (Repository, Unit of Work)](docs/rules/Patterns.md)
> - [Dependency Injection](docs/rules/DependencyInjection.md)
