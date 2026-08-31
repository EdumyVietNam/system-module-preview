# Phân Quyền (Authorization) — Edumy System

> **Module:** SystemManagementModule (áp dụng chung cho toàn hệ thống Edumy)
> **Phiên bản:** 1.0.0
> **Tham chiếu:** AuthenticationModule — cấu hình role/policy theo enum

## 1. Tổng quan

Hệ thống Edumy dùng **JWT Bearer + Role-based Authorization**. Toàn bộ endpoint yêu cầu xác thực
(`FallbackPolicy` = `RequireAuthenticatedUser`) và được giới hạn theo vai trò thông qua **policy**.

Cấu trúc phân quyền gồm 3 tầng:

| Tầng         | Vị trí                                               | Mô tả                                                       |
| ------------ | ---------------------------------------------------- | ----------------------------------------------------------- |
| **Role**     | `Presentation.Common/Constants/GeneralConstant.cs`   | Enum `SystemRole` khai báo các vai trò hệ thống             |
| **Policy**   | `Presentation.Common/Constants/AuthorizePolicies.cs` | Hằng tên policy dùng trong `[Authorize]` và `AddPolicy`     |
| **Gán role** | `Program.cs`                                         | Đăng ký policy với `RequireRole(SystemRole.X.ToRoleName())` |

## 2. Danh sách vai trò (SystemRole)

Khai báo trong `Presentation.Common/Constants/GeneralConstant.cs`:

```csharp
public enum SystemRole
{
    Admin,       // Quản trị viên hệ thống - toàn quyền
    Maintainer,  // Người vận hành - quản lý danh mục, dữ liệu vận hành
    Instructor,  // Giảng viên - quản lý nội dung khóa học/đề thi của mình
    User         // Người dùng cuối - học, thi, mua khóa học
}
```

Extension lấy tên role (giá trị lưu trong `AspNetRoles.Name`):

```csharp
// Presentation.Common/Constants/EnumExtension.cs
public static string ToRoleName(this SystemRole role)
    => role.ToString();
```

| SystemRole | Name (DB)    | NormalizedName |
| ---------- | ------------ | -------------- |
| Admin      | `Admin`      | `ADMIN`        |
| Maintainer | `Maintainer` | `MAINTAINER`   |
| Instructor | `Instructor` | `INSTRUCTOR`   |
| User       | `User`       | `USER`         |

## 3. Danh sách Policy (AuthorizePolicies)

Khai báo trong `Presentation.Common/Constants/AuthorizePolicies.cs` (giống AuthenticationModule):

```csharp
public static class AuthorizePolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string AdminOrMaintainer = "AdminOrMaintainer";
    public const string InstructorOnly = "InstructorOnly";
    public const string AdminOrInstructor = "AdminOrInstructor";
}
```

Ma trận role của từng policy:

| Policy              | Cho phép              | Mục đích                                      |
| ------------------- | --------------------- | --------------------------------------------- |
| `AdminOnly`         | `Admin`               | Thao tác nhạy cảm cấp hệ thống                |
| `AdminOrMaintainer` | `Admin`, `Maintainer` | Quản lý danh mục, vận hành dữ liệu            |
| `InstructorOnly`    | `Instructor`          | Quản lý nội dung của giảng viên               |
| `AdminOrInstructor` | `Admin`, `Instructor` | Nội dung khóa học/đề thi (admin + giảng viên) |

## 4. Đăng ký Policy trong Program.cs

Vùng `#region Authorization Configuration`:

```csharp
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();

    options.AddPolicy(AuthorizePolicies.AdminOnly,
        policy => policy.RequireRole(SystemRole.Admin.ToRoleName()));

    options.AddPolicy(AuthorizePolicies.AdminOrMaintainer,
        policy => policy.RequireRole(
            SystemRole.Admin.ToRoleName(),
            SystemRole.Maintainer.ToRoleName()));

    options.AddPolicy(AuthorizePolicies.InstructorOnly,
        policy => policy.RequireRole(SystemRole.Instructor.ToRoleName()));

    options.AddPolicy(AuthorizePolicies.AdminOrInstructor,
        policy => policy.RequireRole(
            SystemRole.Admin.ToRoleName(),
            SystemRole.Instructor.ToRoleName()));
});
```

> [!] **Bắt buộc dùng hằng `AuthorizePolicies.*`** — tuyệt đối không dùng chuỗi literal
> (`"AdminOnly"`) vì dễ sai chính tả và khó refactor. Chưa có policy phù hợp thì bổ sung
> hằng vào `AuthorizePolicies` và đăng ký tương ứng.

## 5. Cách áp dụng trên Controller/Action

```csharp
[ApiController]
[Route("api/[controller]")]
public class CatCourseCategoryController : ControllerBase
{
    // Toàn bộ endpoint mặc định yêu cầu xác thực (FallbackPolicy)

    [HttpGet]
    public IActionResult GetActive() { ... } // mọi user đã đăng nhập

    [HttpPost]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public async Task<IActionResult> Create([FromBody] CatCourseCategoryVM request) { ... }

    [HttpPut("{id}")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public async Task<IActionResult> Update(int id, ...) { ... }

    [HttpDelete("{id}")]
    [Authorize(Policy = AuthorizePolicies.AdminOnly)]
    public async Task<IActionResult> Delete(int id) { ... }
}
```

Quy tắc:

- **Không ghi `[Authorize]` khi chỉ cần đăng nhập** — `FallbackPolicy` đã lo.
- **Ghi `[Authorize(Policy = AuthorizePolicies.X)]`** khi cần giới hạn vai trò.
- `GET` (đọc) cho user đã đăng nhập; `POST/PUT/DELETE` (ghi/xóa) giới hạn theo nghiệp vụ.

## 6. Ma trận phân quyền theo Module

### 6.1 SystemManagementModule

| Nhóm endpoint                                                                                                                                                                                              | Đọc (GET)                 | Ghi (POST/PUT)            | Xóa (DELETE) |
| ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------- | ------------------------- | ------------ |
| `Cat*` (danh mục: SubjectCategory, CourseCategory, ExamCategory, CourseType, DocumentCategory, DocumentType, Province, Occupation, Level, Tag, GradingRule, InstructorApplicationRequirement, VoucherType) | đã đăng nhập              | `AdminOrMaintainer`       | `AdminOnly`  |
| `Course`, `Exam`                                                                                                                                                                                           | đã đăng nhập              | `AdminOrInstructor`       | `AdminOnly`  |
| `Profile`                                                                                                                                                                                                  | đã đăng nhập (chính user) | đã đăng nhập (chính user) | —            |
| `WeatherForecast` (demo)                                                                                                                                                                                   | đã đăng nhập              | —                         | —            |

### 6.2 CourseManagementModule

| Nhóm endpoint                                  | Đọc (GET)           | Ghi (POST/PUT)                                                     | Xóa (DELETE)        |
| ---------------------------------------------- | ------------------- | ------------------------------------------------------------------ | ------------------- |
| `Course`, `Section`, `Lesson`, `Video`, `Exam` | đã đăng nhập        | `InstructorOnly` (nội dung do giảng viên) hoặc `AdminOrInstructor` | `AdminOrInstructor` |
| `Job` (xử lý video)                            | `AdminOrMaintainer` | `AdminOrMaintainer`                                                | —                   |

### 6.3 PaymentModule

| Nhóm endpoint                        | Đọc (GET)                 | Ghi (POST/PUT)                                           | Xóa (DELETE) |
| ------------------------------------ | ------------------------- | -------------------------------------------------------- | ------------ |
| Thanh toán (tạo đơn, trạng thái đơn) | đã đăng nhập (chính user) | đã đăng nhập                                             | —            |
| Quản lý đơn / đối soát               | `AdminOrMaintainer`       | `AdminOrMaintainer`                                      | `AdminOnly`  |
| Webhook (SePay)                      | —                         | `[AllowAnonymous]` (không cần JWT, xác thực bằng chữ ký) | —            |

### 6.4 AuthenticationModule (tham chiếu)

| Nhóm endpoint               | Quyền               |
| --------------------------- | ------------------- |
| `Auth` (login, refresh)     | `[AllowAnonymous]`  |
| `Google` (OAuth)            | `[AllowAnonymous]`  |
| `User` (quản lý người dùng) | `AdminOrMaintainer` |
| `Permission` (quản lý role) | `AdminOrMaintainer` |

## 7. Gán role cho người dùng

- Role tồn tại trong bảng `AspNetRoles`; gán người dùng vào role qua bảng `AspNetUserRoles`.
- **Roles seed**: 4 role (Admin, Maintainer, Instructor, User) đã được seed qua migration
  `20260831135837_AddNotificationSeedRolesAndAdmin` trong SystemManagementModule.
- **Admin seed**: Tài khoản admin@edumy.com (GUID: a1b2c3d4-e5f6-7890-abcd-ef1234567890)
  đã được seed qua cùng migration với password hash từ PasswordHasher.
- **AuthenticationModule** chịu trách nhiệm quản lý user + gán role khi đăng ký
  (`_userManager.AddToRoleAsync(user, SystemRole.User.ToRoleName())`) và quản lý role
  (`PermissionController` / `RoleManager`).
- Các module còn lại **không tạo role** — chỉ đọc `AspNetRoles` thông qua policy.
- `Admin`, `Maintainer`, `Instructor` được gán thủ công bởi Admin qua giao diện/AuthenticationModule.

## 8. Trạng thái hiện tại & Ghi chú

- Đã cấu hình: `SystemRole` enum, `AuthorizePolicies`, đăng ký 4 policy trong `Program.cs`
  của cả 4 module (dùng hằng `AuthorizePolicies.*`).
- **Roles seed**: 4 role (Admin, Maintainer, Instructor, User) đã được seed qua migration
  `20260831135837_AddNotificationSeedRolesAndAdmin` trong SystemManagementModule.
- **Admin seed**: Tài khoản admin@edumy.com (GUID: a1b2c3d4-e5f6-7890-abcd-ef1234567890)
  đã được seed qua cùng migration.
- Hiện **chưa có controller nào gắn `[Authorize(Policy = ...)]`** — toàn bộ endpoint mới chỉ
  yêu cầu xác thực. Việc gắn policy cho từng endpoint được thực hiện khi triển khai nghiệp vụ
  tương ứng theo ma trận mục 6.
- Khi thêm role mới: cập nhật enum `SystemRole` → thêm hằng `AuthorizePolicies` → đăng ký
  policy trong `Program.cs` → dùng trong controller.
