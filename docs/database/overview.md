# Database Operations - Entity Framework Core

> **Module:** SystemManagementModule
> **Phiên bản:** 1.5.0
> **ORM:** Entity Framework Core 8.0 + MySQL (Pomelo 8.0.2)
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

SystemManagementModule sử dụng **Entity Framework Core 8** với **MySQL** qua provider **Pomelo.EntityFrameworkCore.MySql 8.0.2**.

Kiến trúc database được chia làm 4 phần:

| Phần                         | Công nghệ             | Số bảng | Mục đích                                                  |
| ---------------------------- | --------------------- | ------- | --------------------------------------------------------- |
| **Identity tables**          | ASP.NET Core Identity | 7       | Quản lý user, role, login, claim, token                   |
| **Catalog tables (CAT\_\*)** | Entity Framework Core | 13      | Danh mục dùng chung cho toàn hệ thống                     |
| **Core business tables**     | Entity Framework Core | 19      | Khóa học, bài học, đề thi, câu hỏi, ghi danh, voucher,... |
| **Custom table**             | Entity Framework Core | 1       | `UserActionTokens` — token cho refresh/verify/reset       |

**Các project liên quan:**

| Project                   | Vai trò                                              |
| ------------------------- | ---------------------------------------------------- |
| `Presentation.Models`     | Entity models, BaseEntity, interfaces                |
| `Presentation.Context`    | DbContext (`ApplicationDbContext`), Migrations, DTOs |
| `Presentation.Repository` | Generic Repository + Custom Repositories             |
| `Presentation.Services`   | Generic EntityServices + Business Services           |
| `Presentation.Extensions` | Autofac modules đăng ký DI                           |

---

## 2. Cấu hình & Đăng ký DbContext

### 2.1 Connection String

File: `Presentation.SystemManagement.API/appsettings.json`

```json
{
    "ConnectionStrings": {
        "DbConnection": "Server=db.nhathungdev.site;Port=3306;Database=lxctpfwi_edumy_master;User=...;Password=...;SslMode=none;"
    }
}
```

### 2.2 Đăng ký trong Program.cs

```csharp
var connectionString = builder.Configuration.GetConnectionString("DbConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});
```

`ServerVersion.AutoDetect(connectionString)` tự động phát hiện phiên bản MySQL từ connection string.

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

    [Column(TypeName = "longtext")]
    public string? Description { get; set; }

    [Column(TypeName = "tinyint(1)")]
    public bool? IsDefault { get; set; } = false;

    public int? SortOrder { get; set; } = 0;

    [Column(TypeName = "datetime(6)")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "varchar(255)")]
    public string? CreatedBy { get; set; } = "";

    [Column(TypeName = "datetime(6)")]
    public DateTime? UpdatedAt { get; set; } = DateTime.UtcNow;

    public GeneralStatus Status { get; set; } = GeneralStatus.Active;
}
```

| Field         | Type            | Default           | Ghi chú                        |
| ------------- | --------------- | ----------------- | ------------------------------ |
| `Id`          | `int`           | Auto-increment    | Khóa chính                     |
| `Code`        | `string?`       | `""`              | Mã duy nhất (có unique index)  |
| `Name`        | `string?`       | `""`              | Tên danh mục                   |
| `Description` | `string?`       | `null`            | Mô tả                          |
| `IsDefault`   | `bool?`         | `false`           | Có phải giá trị mặc định không |
| `SortOrder`   | `int?`          | `0`               | Thứ tự sắp xếp                 |
| `CreatedAt`   | `DateTime`      | `DateTime.UtcNow` | Thời gian tạo                  |
| `CreatedBy`   | `string?`       | `""`              | Người tạo                      |
| `UpdatedAt`   | `DateTime?`     | `DateTime.UtcNow` | Thời gian cập nhật             |
| `Status`      | `GeneralStatus` | `Active`          | Soft delete enum               |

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
    public DateTime? LastLoginAt { get; set; }

    // Audit
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;

    // FK to Province (địa bàn hành chính)
    public int? ProvinceId { get; set; }
    public virtual CAT_Province? Province { get; set; }

    // FK to Occupation (ngành nghề)
    public int? OccupationId { get; set; }
    public virtual CAT_Occupation? Occupation { get; set; }

    // FK to Level (trình độ học vấn)
    public int? LevelId { get; set; }
    public virtual CAT_Level? Level { get; set; }

    // Navigation
    [InverseProperty("User")]
    public virtual ICollection<UserActionToken> ListUserActionToken { get; set; }
        = new List<UserActionToken>();

    // Khóa học/đề thi/câu hỏi do user tạo
    public virtual ICollection<Course> CreatedCourses { get; set; }
        = new List<Course>();
    public virtual ICollection<Exam> CreatedExams { get; set; }
        = new List<Exam>();
    public virtual ICollection<Question> CreatedQuestions { get; set; }
        = new List<Question>();

    // Ghi danh & lịch sử thi
    public virtual ICollection<Enrollment> Enrollments { get; set; }
        = new List<Enrollment>();
    public virtual ICollection<ExamEnrollment> ExamEnrollments { get; set; }
        = new List<ExamEnrollment>();
    public virtual ICollection<ExamAttempt> ExamAttempts { get; set; }
        = new List<ExamAttempt>();

    // Giảng viên
    public virtual ICollection<UserDocument> UserDocuments { get; set; }
        = new List<UserDocument>();
    public virtual ICollection<InstructorRequest> InstructorRequests { get; set; }
        = new List<InstructorRequest>();

    // Voucher
    public virtual ICollection<UserVoucher> UserVouchers { get; set; }
        = new List<UserVoucher>();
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
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;
}
```

### 3.4 Catalog Entities (CAT\_\*)

13 entity danh mục, tất cả đều kế thừa `BaseEntity`. Chia làm 2 loại:

#### Tree entities (có cấu trúc cây — self-referencing FK)

| Entity                 | Bảng                     | FK cha     | Ghi chú                                                             |
| ---------------------- | ------------------------ | ---------- | ------------------------------------------------------------------- |
| `CAT_CourseCategory`   | `CAT_CourseCategories`   | `ParentId` | Phân loại khóa học (Công nghệ thông tin → Lập trình backend → .NET) |
| `CAT_DocumentCategory` | `CAT_DocumentCategories` | `ParentId` | Phân loại tài liệu                                                  |
| `CAT_ExamCategory`     | `CAT_ExamCategories`     | `ParentId` | Phân loại đề thi                                                    |
| `CAT_SubjectCategory`  | `CAT_SubjectCategories`  | `ParentId` | Phân loại môn học                                                   |
| `CAT_Province`         | `CAT_Provinces`          | `ParentId` | Địa bàn hành chính (Tỉnh → Huyện → Xã)                              |
| `CAT_Occupation`       | `CAT_Occupations`        | `ParentId` | Ngành nghề (cấp cha → cấp con)                                      |

```csharp
// Ví dụ: CAT_CourseCategory
[Table("CAT_CourseCategories")]
public class CAT_CourseCategory : BaseEntity
{
    public int? ParentId { get; set; }

    [ForeignKey(nameof(ParentId))]
    public virtual CAT_CourseCategory? Parent { get; set; }

    [InverseProperty(nameof(Parent))]
    public virtual ICollection<CAT_CourseCategory> Children { get; set; }
        = new List<CAT_CourseCategory>();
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

```csharp
// Ví dụ: CAT_GradingRule (có check constraint)
[Table("CAT_GradingRules")]
public class CAT_GradingRule : BaseEntity
{
    public decimal MinScore { get; set; }
    public decimal MaxScore { get; set; }
    public bool IsPass { get; set; }
}
```

### 3.5 Core Business Entities

19 entity nghiệp vụ chính, định nghĩa trong `Presentation.Models/Models/Core/`. Chia thành các nhóm:

#### Khóa học (Course / Section / Lesson)

| Entity          | Bảng             | FK                                                                                      | Ghi chú                                              |
| --------------- | ---------------- | --------------------------------------------------------------------------------------- | ---------------------------------------------------- |
| `Course`        | `Courses`        | → `CAT_CourseTypes`, → `AspNetUsers` (Creator), → `CAT_Tags`, → `CAT_SubjectCategories` | Khóa học: Title, Price, PromotionPrice, ThumbnailUrl |
| `CourseSection` | `CourseSections` | → Courses (Cascade)                                                                     | Chương khóa học: Title, Order                        |
| `Lesson`        | `Lessons`        | → CourseSections (Cascade)                                                              | Bài học: Order, `Type` (`LessonType` enum)           |

#### Nội dung bài học (mỗi Lesson có tối đa 1 loại nội dung — quan hệ 1:1)

| Entity     | Bảng        | FK                                              | Ghi chú                                                        |
| ---------- | ----------- | ----------------------------------------------- | -------------------------------------------------------------- |
| `Video`    | `Videos`    | → Lessons (Cascade, 1:1)                        | Video/encode: Url, YoutubeEmbed, VideoStatus, các field encode |
| `Resource` | `Resources` | → Lessons (Cascade, 1:1), → `CAT_DocumentTypes` | Tài liệu tải về (pdf, word, excel)                             |
| `Article`  | `Articles`  | → Lessons (Cascade, 1:1)                        | Bài viết Markdown                                              |

#### Đề thi & Câu hỏi

| Entity           | Bảng              | FK                                            | Ghi chú                                                                                                                                     |
| ---------------- | ----------------- | --------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------- |
| `Exam`           | `Exams`           | → AspNetUsers (Creator), → Courses, → Lessons | Đề thi: 2 loại — đi kèm khóa học (`CourseId`/`LessonId` != null) hoặc bán lẻ (cả hai null). Có Price/PromotionPrice/ThumbnailUrl khi bán lẻ |
| `Question`       | `Questions`       | → AspNetUsers (Creator)                       | Câu hỏi trong ngân hàng đề: Content, Point                                                                                                  |
| `QuestionOption` | `QuestionOptions` | → Questions (Cascade)                         | Lựa chọn trả lời: Content, IsCorrect                                                                                                        |
| `ExamQuestion`   | `ExamQuestions`   | → Exams (Cascade), → Questions (Restrict)     | Bảng trung gian N:N, PK `(ExamId, QuestionId)`, ghi đè Point, SortOrder                                                                     |

#### Làm bài thi

| Entity            | Bảng               | FK                                                                            | Ghi chú                                                 |
| ----------------- | ------------------ | ----------------------------------------------------------------------------- | ------------------------------------------------------- |
| `ExamAttempt`     | `ExamAttempts`     | → Exams (Cascade), → AspNetUsers (Restrict)                                   | Lịch sử làm bài: StartAt, SubmitAt, Score, TotalCorrect |
| `AttemptQuestion` | `AttemptQuestions` | → ExamAttempts (Cascade), → Questions (Restrict)                              | Câu hỏi thực tế sau random: Order                       |
| `AttemptAnswer`   | `AttemptAnswers`   | → ExamAttempts (Cascade), → Questions (Restrict), → QuestionOptions (SetNull) | Đáp án đã chọn: SelectedOptionId                        |

> `AttemptQuestion` và `AttemptAnswer` đều có **unique index** `(AttemptId, QuestionId)` — mỗi câu hỏi chỉ xuất hiện 1 lần trong 1 bài làm.

#### Ghi danh & Voucher

| Entity           | Bảng              | FK                                             | Ghi chú                                            |
| ---------------- | ----------------- | ---------------------------------------------- | -------------------------------------------------- |
| `Enrollment`     | `Enrollments`     | → AspNetUsers (Restrict), → Courses (Cascade)  | Ghi danh khóa học, PK `(UserId, CourseId)`         |
| `ExamEnrollment` | `ExamEnrollments` | → AspNetUsers (Restrict), → Exams (Cascade)    | Ghi danh đề bán lẻ, PK `(UserId, ExamId)`          |
| `Voucher`        | `Vouchers`        | → `CAT_VoucherTypes` (Restrict)                | Mã giảm giá: DiscountType, DiscountValue, MaxUsage |
| `UserVoucher`    | `UserVouchers`    | → AspNetUsers (Restrict), → Vouchers (Cascade) | Voucher user nhận được, PK `(UserId, VoucherId)`   |

#### Giảng viên

| Entity              | Bảng                 | FK                                                                            | Ghi chú                                           |
| ------------------- | -------------------- | ----------------------------------------------------------------------------- | ------------------------------------------------- |
| `UserDocument`      | `UserDocuments`      | → AspNetUsers (Cascade), → `CAT_InstructorApplicationRequirements` (Restrict) | CV, bằng cấp khi đăng ký giảng viên               |
| `InstructorRequest` | `InstructorRequests` | → AspNetUsers (Cascade)                                                       | Yêu cầu trở thành giảng viên: RequestStatus, Note |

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
  └── 1──N  UserVouchers                  (FK: UserId, Restrict)

Courses (Course)
  ├── N──1  CAT_CourseTypes              (FK: CourseTypeId, Restrict)
  ├── N──1  CAT_Tags                      (FK: TagId, SetNull)
  ├── N──1  CAT_SubjectCategories        (FK: SubjectCategoryId, SetNull)
  ├── 1──N  CourseSections                (FK: CourseId, Cascade)
  ├── 1──N  Exams                         (FK: CourseId, SetNull)     — đề thi đi kèm khóa
  └── 1──N  Enrollments                   (FK: CourseId, Cascade)

CourseSections (CourseSection)
  └── 1──N  Lessons                       (FK: SectionId, Cascade)

Lessons (Lesson)
  ├── 1──1  Videos                        (FK: LessonId, Cascade)
  ├── 1──1  Resources                     (FK: LessonId, Cascade)
  ├── 1──1  Articles                      (FK: LessonId, Cascade)
  └── 1──1  Exams                         (FK: LessonId, SetNull)     — đề thi gắn bài học kiểu Quiz

Exams (Exam)
  ├── N──1  Courses                       (FK: CourseId, SetNull, nullable)
  ├── 1──1  Lessons                       (FK: LessonId, SetNull, nullable, unique)
  ├── 1──N  ExamQuestions                 (FK: ExamId, Cascade)
  ├── 1──N  ExamAttempts                  (FK: ExamId, Cascade)
  └── 1──N  ExamEnrollments               (FK: ExamId, Cascade)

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

Vouchers (Voucher)
  ├── N──1  CAT_VoucherTypes             (FK: VoucherTypeId, Restrict)
  └── 1──N  UserVouchers                  (FK: VoucherId, Cascade)

UserDocuments (FK: ApplicationTypeId → CAT_InstructorApplicationRequirements, Restrict)

CAT_CourseCategories / CAT_DocumentCategories / CAT_ExamCategories /
CAT_SubjectCategories / CAT_Provinces / CAT_Occupations
  └── 1──N  chính nó                      (FK: ParentId, NoAction) — tự tham chiếu
```

### 4.2 Chi tiết bảng

| Bảng                                    | PK                                  | FK                                                                            | Mục đích                         |
| --------------------------------------- | ----------------------------------- | ----------------------------------------------------------------------------- | -------------------------------- |
| `AspNetUsers`                           | `Id` (string)                       | → Provinces, Occupations, Levels                                              | Người dùng                       |
| `AspNetRoles`                           | `Id` (string)                       | —                                                                             | Danh sách Role                   |
| `AspNetUserRoles`                       | `UserId` + `RoleId`                 | → Users, → Roles                                                              | User-Role mapping                |
| `AspNetUserClaims`                      | `Id` (int)                          | → Users.Id                                                                    | Claims của user                  |
| `AspNetRoleClaims`                      | `Id` (int)                          | → Roles.Id                                                                    | Claims của role                  |
| `AspNetUserLogins`                      | `LoginProvider` + `ProviderKey`     | → Users.Id                                                                    | External logins (Google)         |
| `AspNetUserTokens`                      | `UserId` + `LoginProvider` + `Name` | → Users.Id                                                                    | External tokens                  |
| `UserActionTokens`                      | `Id` (int)                          | → Users.Id (Cascade)                                                          | Refresh/Verify/Reset tokens      |
| `CAT_CourseCategories`                  | `Id` (int)                          | → ParentId (self, NoAction)                                                   | Danh mục khóa học (cây)          |
| `CAT_CourseTypes`                       | `Id` (int)                          | —                                                                             | Loại khóa học                    |
| `CAT_DocumentCategories`                | `Id` (int)                          | → ParentId (self, NoAction)                                                   | Danh mục tài liệu (cây)          |
| `CAT_DocumentTypes`                     | `Id` (int)                          | —                                                                             | Loại tài liệu                    |
| `CAT_ExamCategories`                    | `Id` (int)                          | → ParentId (self, NoAction)                                                   | Danh mục đề thi (cây)            |
| `CAT_GradingRules`                      | `Id` (int)                          | — (CHECK: MinScore <= MaxScore)                                               | Thang điểm                       |
| `CAT_InstructorApplicationRequirements` | `Id` (int)                          | —                                                                             | Yêu cầu giảng viên               |
| `CAT_Levels`                            | `Id` (int)                          | —                                                                             | Trình độ học vấn                 |
| `CAT_Occupations`                       | `Id` (int)                          | → ParentId (self, NoAction)                                                   | Ngành nghề (cây)                 |
| `CAT_Provinces`                         | `Id` (int)                          | → ParentId (self, NoAction)                                                   | Địa bàn hành chính (cây)         |
| `CAT_SubjectCategories`                 | `Id` (int)                          | → ParentId (self, NoAction)                                                   | Danh mục môn học (cây)           |
| `CAT_Tags`                              | `Id` (int)                          | —                                                                             | Thẻ                              |
| `CAT_VoucherTypes`                      | `Id` (int)                          | —                                                                             | Loại voucher                     |
| `Courses`                               | `Id` (int)                          | → CourseTypes, Users (Creator), Tags, SubjectCategories                       | Khóa học                         |
| `CourseSections`                        | `Id` (int)                          | → Courses (Cascade)                                                           | Chương khóa học                  |
| `Lessons`                               | `Id` (int)                          | → CourseSections (Cascade)                                                    | Bài học (có `Type` = LessonType) |
| `Videos`                                | `Id` (int)                          | → Lessons (Cascade, 1:1)                                                      | Video bài học + metadata encode  |
| `Resources`                             | `Id` (int)                          | → Lessons (Cascade, 1:1), → CAT_DocumentTypes                                 | Tài liệu bài học                 |
| `Articles`                              | `Id` (int)                          | → Lessons (Cascade, 1:1)                                                      | Bài viết Markdown                |
| `Exams`                                 | `Id` (int)                          | → Users (Creator), → Courses, → Lessons                                       | Đề thi (2 loại: đi kèm/bán lẻ)   |
| `Questions`                             | `Id` (int)                          | → Users (Creator)                                                             | Câu hỏi ngân hàng đề             |
| `QuestionOptions`                       | `Id` (int)                          | → Questions (Cascade)                                                         | Lựa chọn trả lời                 |
| `ExamQuestions`                         | `ExamId` + `QuestionId`             | → Exams (Cascade), → Questions (Restrict)                                     | N:N đề thi — câu hỏi             |
| `ExamAttempts`                          | `Id` (int)                          | → Exams (Cascade), → Users (Restrict)                                         | Lịch sử làm bài                  |
| `AttemptQuestions`                      | `Id` (int)                          | → ExamAttempts (Cascade), → Questions (Restrict)                              | Câu hỏi thực tế trong bài làm    |
| `AttemptAnswers`                        | `Id` (int)                          | → ExamAttempts (Cascade), → Questions (Restrict), → QuestionOptions (SetNull) | Đáp án đã chọn                   |
| `Enrollments`                           | `UserId` + `CourseId`               | → Users (Restrict), → Courses (Cascade)                                       | Ghi danh khóa học                |
| `ExamEnrollments`                       | `UserId` + `ExamId`                 | → Users (Restrict), → Exams (Cascade)                                         | Ghi danh đề bán lẻ               |
| `Vouchers`                              | `Id` (int)                          | → CAT_VoucherTypes (Restrict)                                                 | Mã giảm giá                      |
| `UserVouchers`                          | `UserId` + `VoucherId`              | → Users (Restrict), → Vouchers (Cascade)                                      | Voucher của user                 |
| `UserDocuments`                         | `Id` (int)                          | → Users (Cascade), → CAT_InstructorApplicationRequirements (Restrict)         | Tài liệu giảng viên              |
| `InstructorRequests`                    | `Id` (int)                          | → Users (Cascade)                                                             | Yêu cầu trở thành giảng viên     |

### 4.3 Indexes

| Bảng                 | Index                                      | Unique |
| -------------------- | ------------------------------------------ | ------ |
| `AspNetUsers`        | `IX_AspNetUsers_GoogleId`                  | Yes    |
| `AspNetUsers`        | `IX_AspNetUsers_CreatedAt`                 | No     |
| `AspNetUsers`        | `UserNameIndex` (`NormalizedUserName`)     | Yes    |
| `AspNetUsers`        | `EmailIndex` (`NormalizedEmail`)           | No     |
| `AspNetUsers`        | `IX_AspNetUsers_LevelId`                   | No     |
| `AspNetUsers`        | `IX_AspNetUsers_OccupationId`              | No     |
| `AspNetUsers`        | `IX_AspNetUsers_ProvinceId`                | No     |
| `AspNetRoles`        | `RoleNameIndex` (`NormalizedName`)         | Yes    |
| `UserActionTokens`   | `IX_UserActionTokens_TokenHash`            | Yes    |
| `UserActionTokens`   | `IX_UserActionTokens_UserId`               | No     |
| `CAT_*` (mỗi entity) | `IX_CAT_{Entity}_Code`                     | Yes    |
| `CAT_*` (mỗi entity) | `IX_CAT_{Entity}_Name`                     | No     |
| `CAT_*` (mỗi entity) | `IX_CAT_{Entity}_Status`                   | No     |
| Tree entities        | `IX_CAT_{Entity}_ParentId`                 | No     |
| `Courses`            | `IX_Courses_CourseTypeId`                  | No     |
| `Courses`            | `IX_Courses_CreatorId`                     | No     |
| `Courses`            | `IX_Courses_TagId`                         | No     |
| `Courses`            | `IX_Courses_SubjectCategoryId`             | No     |
| `Courses`            | `IX_Courses_Status`                        | No     |
| `CourseSections`     | `IX_CourseSections_CourseId`               | No     |
| `Lessons`            | `IX_Lessons_SectionId`                     | No     |
| `Videos`             | `IX_Videos_LessonId`                       | Yes    |
| `Videos`             | `IX_Videos_VideoStatus`                    | No     |
| `Videos`             | `IX_Videos_JobId`                          | No     |
| `Resources`          | `IX_Resources_LessonId`                    | Yes    |
| `Resources`          | `IX_Resources_DocumentTypeId`              | No     |
| `Articles`           | `IX_Articles_LessonId`                     | Yes    |
| `Exams`              | `IX_Exams_CreatorId`                       | No     |
| `Exams`              | `IX_Exams_CourseId`                        | No     |
| `Exams`              | `IX_Exams_LessonId`                        | Yes    |
| `Exams`              | `IX_Exams_Status`                          | No     |
| `Questions`          | `IX_Questions_CreatorId`                   | No     |
| `Questions`          | `IX_Questions_Status`                      | No     |
| `QuestionOptions`    | `IX_QuestionOptions_QuestionId`            | No     |
| `ExamQuestions`      | PK (`ExamId` + `QuestionId`)               | Yes    |
| `ExamQuestions`      | `IX_ExamQuestions_QuestionId`              | No     |
| `ExamAttempts`       | `IX_ExamAttempts_ExamId`                   | No     |
| `ExamAttempts`       | `IX_ExamAttempts_UserId`                   | No     |
| `AttemptQuestions`   | `IX_AttemptQuestions_AttemptId_QuestionId` | Yes    |
| `AttemptQuestions`   | `IX_AttemptQuestions_QuestionId`           | No     |
| `AttemptAnswers`     | `IX_AttemptAnswers_AttemptId_QuestionId`   | Yes    |
| `AttemptAnswers`     | `IX_AttemptAnswers_QuestionId`             | No     |
| `AttemptAnswers`     | `IX_AttemptAnswers_SelectedOptionId`       | No     |
| `Enrollments`        | PK (`UserId` + `CourseId`)                 | Yes    |
| `Enrollments`        | `IX_Enrollments_CourseId`                  | No     |
| `Enrollments`        | `IX_Enrollments_Status`                    | No     |
| `ExamEnrollments`    | PK (`UserId` + `ExamId`)                   | Yes    |
| `ExamEnrollments`    | `IX_ExamEnrollments_ExamId`                | No     |
| `ExamEnrollments`    | `IX_ExamEnrollments_Status`                | No     |
| `Vouchers`           | `IX_Vouchers_Code`                         | Yes    |
| `Vouchers`           | `IX_Vouchers_VoucherTypeId`                | No     |
| `Vouchers`           | `IX_Vouchers_Status`                       | No     |
| `UserVouchers`       | PK (`UserId` + `VoucherId`)                | Yes    |
| `UserVouchers`       | `IX_UserVouchers_VoucherId`                | No     |
| `UserDocuments`      | `IX_UserDocuments_UserId`                  | No     |
| `UserDocuments`      | `IX_UserDocuments_ApplicationTypeId`       | No     |
| `UserDocuments`      | `IX_UserDocuments_Status`                  | No     |
| `InstructorRequests` | `IX_InstructorRequests_UserId`             | No     |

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
| ExamEnrollment → User                               | Restrict | Không xóa user đã mua đề                         |
| ExamEnrollment → Exam                               | Cascade  | Xóa đề bán lẻ → xóa ghi danh                     |
| UserDocument → User                                 | Cascade  | Xóa user → xóa tài liệu                          |
| UserDocument → CAT_InstructorApplicationRequirement | Restrict | Không xóa yêu cầu đang có tài liệu               |
| InstructorRequest → User                            | Cascade  | Xóa user → xóa yêu cầu                           |
| Voucher → CAT_VoucherType                           | Restrict | Không xóa loại voucher đang có voucher           |
| UserVoucher → User                                  | Restrict | Không xóa user đã nhận voucher                   |
| UserVoucher → Voucher                               | Cascade  | Xóa voucher → xóa bản ghi nhận voucher           |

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

    // Catalog tables (13)
    public DbSet<CAT_SubjectCategory> CAT_SubjectCategories { get; set; }
    public DbSet<CAT_Province> CAT_Provinces { get; set; }
    public DbSet<CAT_Occupation> CAT_Occupations { get; set; }
    public DbSet<CAT_DocumentCategory> CAT_DocumentCategories { get; set; }
    public DbSet<CAT_CourseCategory> CAT_CourseCategories { get; set; }
    public DbSet<CAT_ExamCategory> CAT_ExamCategories { get; set; }
    public DbSet<CAT_DocumentType> CAT_DocumentTypes { get; set; }
    public DbSet<CAT_CourseType> CAT_CourseTypes { get; set; }
    public DbSet<CAT_VoucherType> CAT_VoucherTypes { get; set; }
    public DbSet<CAT_InstructorApplicationRequirement> CAT_InstructorApplicationRequirements { get; set; }
    public DbSet<CAT_Level> CAT_Levels { get; set; }
    public DbSet<CAT_Tag> CAT_Tags { get; set; }
    public DbSet<CAT_GradingRule> CAT_GradingRules { get; set; }

    // Core business tables (19)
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
}
```

### 5.2 Fluent API Configurations

OnModelCreating thiết lập:

**1. ApplicationUser → Province/Occupation/Level** (SetNull)

```csharp
builder.Entity<ApplicationUser>()
    .HasOne(e => e.Province).WithMany().HasForeignKey(e => e.ProvinceId)
    .OnDelete(DeleteBehavior.SetNull);
```

**2. Tree entities — self-referencing FK** (NoAction, unique Code index)

```csharp
builder.Entity<CAT_CourseCategory>(entity =>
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
        "MinScore <= MaxScore"));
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

**7. Exam** (2 loại: đi kèm khóa `CourseId` / gắn lesson `LessonId` 1:1 — cả hai nullable)

```csharp
builder.Entity<Exam>(entity =>
{
    entity.HasIndex(e => e.CreatorId);
    entity.HasIndex(e => e.CourseId);
    entity.HasIndex(e => e.Status);

    entity.HasOne(e => e.Creator).WithMany(e => e.CreatedExams)
        .HasForeignKey(e => e.CreatorId).OnDelete(DeleteBehavior.Restrict);

    entity.HasOne(e => e.Course).WithMany(e => e.Exams)
        .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.SetNull);

    entity.HasOne(e => e.Lesson).WithOne()
        .HasForeignKey<Exam>(e => e.LessonId).OnDelete(DeleteBehavior.SetNull);
});
```

> Chú ý: `LessonId` được khai báo `HasOne(Lesson).WithOne()` — tạo **unique index** `IX_Exams_LessonId`, mỗi Lesson (loại Quiz) chỉ có tối đa 1 đề thi. Đề thi bán lẻ = `CourseId IS NULL AND LessonId IS NULL`.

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

**11. Enrollment / ExamEnrollment** (PK composite, User Restrict — Course/Exam Cascade)

```csharp
builder.Entity<Enrollment>(entity =>
{
    entity.HasKey(e => new { e.UserId, e.CourseId });
    entity.HasIndex(e => e.CourseId);
    entity.HasIndex(e => e.Status);

    entity.HasOne(e => e.User).WithMany(e => e.Enrollments)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Course).WithMany(e => e.Enrollments)
        .HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
});

builder.Entity<ExamEnrollment>(entity =>
{
    entity.HasKey(e => new { e.UserId, e.ExamId });
    entity.HasIndex(e => e.ExamId);
    entity.HasIndex(e => e.Status);

    entity.HasOne(e => e.User).WithMany(e => e.ExamEnrollments)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Exam).WithMany(e => e.Enrollments)
        .HasForeignKey(e => e.ExamId).OnDelete(DeleteBehavior.Cascade);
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

**14. Voucher / UserVoucher** (PK composite, User Restrict — Voucher Cascade)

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

    entity.HasOne(e => e.User).WithMany(e => e.UserVouchers)
        .HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Restrict);
    entity.HasOne(e => e.Voucher).WithMany(e => e.UserVouchers)
        .HasForeignKey(e => e.VoucherId).OnDelete(DeleteBehavior.Cascade);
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
| 33 DbSet                             | 13 CAT + 1 UserActionToken + 19 core business             |
| Fluent API                           | Indexes, delete behaviors, check constraint, PK composite |
| `HasQueryFilter`                     | Global filter: loại trừ user có `Status == Deleted`       |
| `SaveChangesAsync` override          | Auto-assign `CreatedAt`/`UpdatedAt` cho mọi entity        |

---

## 6. Migrations

### 6.1 Cấu trúc thư mục

```
Presentation.Context/                          # DbContext project
  Migrations/                                  # Thư mục migrations
    20260712074947_InitialCreate.cs                # Migration file
    20260712074947_InitialCreate.Designer.cs       # Snapshot của migration này (auto-gen)
    ApplicationDbContextModelSnapshot.cs           # Full snapshot của model hiện tại (auto-gen)
  initalization/                               # Seed data configurations
    RoleInitalization.cs                      # IEntityTypeConfiguration<IdentityRole>
```

**Giải thích file migration:**

- `{Timestamp}_{Name}.cs` — code Up/Down do developer viết + auto-gen
- `{Timestamp}_{Name}.Designer.cs` — EF tự sinh, **không sửa tay** (chứa metadata của migration)
- `ApplicationDbContextModelSnapshot.cs` — ảnh chụp toàn bộ model, **không sửa tay**, EF dùng để diff khi add migration mới

### 6.2 Migration hiện có

| Migration                                                     | Mô tả                                                                                                                                                                                                                                                                                                       |
| ------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `20260712074947_InitialCreate`                                | Tạo **toàn bộ** 21 bảng: 7 Identity + 13 CAT + UserActionTokens + \_\_EFMigrationsHistory                                                                                                                                                                                                                   |
| `20260721063530_AddCoreBusinessEntities`                      | Tạo 18 bảng nghiệp vụ: Courses, Exams, Questions, QuestionOptions, ExamQuestions, ExamAttempts, AttemptQuestions, AttemptAnswers, Enrollments, CourseSections, Lessons, Videos, Resources, Articles, UserDocuments, InstructorRequests, Vouchers, UserVouchers. Thêm cột `UpdatedAt` cho 14 bảng BaseEntity |
| `20260727084726_addFieldVideoManagementBuffer`                | Thêm các field encode video vào `Videos` (Duration, Codec, VideoStatus, JobId, OriginalFileName, EncodedFileName, StoragePath,...) + index `IX_Videos_JobId`, `IX_Videos_VideoStatus`                                                                                                                       |
| `20260803032834_AddUniqueAttemptIndexesAndRemoveQuestionType` | Xóa cột `QuestionType` khỏi `Questions`; thay index `IX_AttemptQuestions_AttemptId`/`IX_AttemptAnswers_AttemptId` bằng unique composite `IX_AttemptQuestions_AttemptId_QuestionId` và `IX_AttemptAnswers_AttemptId_QuestionId`                                                                              |
| `20260803034455_AddExamSellingFields`                         | Thêm vào `Exams`: `LessonId` (unique, 1:1 với Lesson, FK SetNull), `Price`, `PromotionPrice`, `ThumbnailUrl`. Tạo bảng `ExamEnrollments` (PK `UserId`+`ExamId`, FK User Restrict — Exam Cascade)                                                                                                            |

### 6.3 Cấu hình dự án (quan trọng)

| Yếu tố                   | Giá trị                                                                                |
| ------------------------ | -------------------------------------------------------------------------------------- |
| **DbContext project**    | `Presentation.Context`                                                                 |
| **Startup project**      | `Presentation.SystemManagement.API`                                                    |
| **Namespace migrations** | `Presentation.Context.Migrations`                                                      |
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
dotnet ef database update InitialCreate \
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

Khi migration chưa được `database update`, có thể xoá:

```bash
dotnet ef migrations remove \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API
```

Migration cuối cùng sẽ bị xoá. Có thể gọi nhiều lần để xoá nhiều migration.

#### 6.4.5 Tạo script SQL

```bash
# Script từ migration đầu đến cuối
dotnet ef migrations script \
  --project Presentation.Context \
  --startup-project Presentation.SystemManagement.API

# Script từ migration A đến migration B
dotnet ef migrations script InitialCreate \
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

#### 6.5.2 Khi nào cần migration mới cho seed data

| Tình huống    | Cách làm                                          |
| ------------- | ------------------------------------------------- |
| Thêm role mới | Thêm vào `HasData()`, tạo migration mới           |
| Sửa role name | Tạo migration tay `migrationBuilder.UpdateData()` |
| Xoá role      | Tạo migration tay `migrationBuilder.DeleteData()` |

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

Hiện tại chưa có custom repository riêng cho từng entity. Generic `Repository<T>` đủ dùng cho tất cả CAT entity, ApplicationUser, UserActionToken. Tạo custom repository khi cần thêm method đặc thù.

```csharp
// Ví dụ mẫu: CAT_CourseCategoryRepository (khi cần mở rộng)
public interface ICourseCategoryRepository : IRepository<CAT_CourseCategory> { }
public class CourseCategoryRepository : Repository<CAT_CourseCategory>, ICourseCategoryRepository { }
```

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

Hiện tại không có service riêng cho từng CAT entity. Generic `EntityServices<T>` đủ dùng cho CRUD cơ bản.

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
  → IEntityServices<CAT_CourseCategory> (EntityServices<CAT_CourseCategory>)
    → IRepository<CAT_CourseCategory> (Repository<CAT_CourseCategory>)
      → ApplicationDbContext
```

Generic service/repository cho phép inject trực tiếp `IEntityServices<T>` hoặc `IRepository<T>` cho bất kỳ entity nào.

---

## 13. Thao tác CRUD cơ bản

### 13.1 Tạo entity

```csharp
// Qua Service
var category = new CAT_CourseCategory
{
    Code = "IT",
    Name = "Công nghệ thông tin",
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
var cat = _categoryService.Get(x => x.Code == "IT");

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
category.Name = "Công nghệ thông tin & Truyền thông";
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
bool exists = await _categoryService.IsDuplicateCode("IT");

// Update: loại trừ chính nó
bool exists = await _categoryService.IsDuplicateCode("IT", currentId: 1);
```

---

## Phụ lục

### A. Cấu trúc database

```
Database: lxctpfwi_edumy_master
  Collation: utf8mb4
  Tables:
    ├── AspNetUsers                  (ApplicationUser)
    ├── AspNetRoles
    ├── AspNetUserRoles
    ├── AspNetUserClaims
    ├── AspNetRoleClaims
    ├── AspNetUserLogins
    ├── AspNetUserTokens
    ├── UserActionTokens
    ├── CAT_CourseCategories         (cây — ParentId)
    ├── CAT_CourseTypes
    ├── CAT_DocumentCategories       (cây — ParentId)
    ├── CAT_DocumentTypes
    ├── CAT_ExamCategories           (cây — ParentId)
    ├── CAT_GradingRules             (CHECK: MinScore <= MaxScore)
    ├── CAT_InstructorApplicationRequirements
    ├── CAT_Levels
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
    └── InstructorRequests           (InstructorRequest)
```

### B. Connection String

```json
{
    "ConnectionStrings": {
        "DbConnection": "Server=db.nhathungdev.site;Port=3306;Database=lxctpfwi_edumy_master;User=lxctpfwi_edumy_root;Password=...;SslMode=none;"
    }
}
```

### C. NuGet Packages

| Package                                             | Phiên bản |
| --------------------------------------------------- | --------- |
| `Microsoft.AspNetCore.Identity.EntityFrameworkCore` | 8.0.11    |
| `Pomelo.EntityFrameworkCore.MySql`                  | 8.0.2     |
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
