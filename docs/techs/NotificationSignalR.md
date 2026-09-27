# Notification SignalR System

- [1. Introduction](#1-introduction)
- [2. Technology Stack](#2-technology-stack)
- [3. Architecture Overview](#3-architecture-overview)
  - [3.1 Component Diagram](#31-component-diagram)
  - [3.2 Data Flow](#32-data-flow)
- [4. Directory Structure](#4-directory-structure)
- [5. Detailed Component Breakdown](#5-detailed-component-breakdown)
  - [5.1 SignalR Hub — NotificationHub](#51-signalr-hub--notificationhub)
  - [5.2 Custom UserIdProvider](#52-custom-useridprovider)
  - [5.3 NotificationService](#53-notificationservice)
  - [5.4 Internal REST API — InternalNotificationController](#54-internal-rest-api--internalnotificationcontroller)
  - [5.5 InternalNotificationClient (Business Module)](#55-internalnotificationclient-business-module)
- [6. Configuration Reference](#6-configuration-reference)
  - [6.1 System Module — appsettings.json](#61-system-module--appsettingsjson)
  - [6.2 Business Module — appsettings.json](#62-business-module--appsettingsjson)
  - [6.3 Environment Variables (.env) — Nguồn chính](#63-environment-variables-env--nguồn-chính)
  - [6.4 Program.cs Registration](#64-programcs-registration)
- [7. DTO Reference](#7-dto-reference)
  - [7.1 PushNotificationRequest (Input)](#71-pushnotificationrequest-input)
  - [7.2 NotificationResponse (SignalR Payload)](#72-notificationresponse-signalr-payload)
- [8. Hướng dẫn sử dụng](#8-hướng-dẫn-sử-dụng)
  - [8.1 Quản lý Notification Types (CRUD API)](#81-quản-lý-notification-types-crud-api)
  - [8.2 Gửi notification từ Business Module](#82-gửi-notification-từ-business-module)
  - [8.3 Kết nối Client](#83-kết-nối-client)
  - [8.4 Test & Debug](#84-test--debug)
  - [8.5 Danh sách Notification Types hiện có](#85-danh-sách-notification-types-hiện-có)
- [9. SignalR Client Usage (cũ)](#9-signalr-client-usage-cũ)
- [10. Adding Notification to a New Business Module](#10-adding-notification-to-a-new-business-module)
- [11. Troubleshooting](#11-troubleshooting)
- [12. Future Enhancements](#12-future-enhancements)

---

# 1. Introduction

Hệ thống **Realtime Notification** sử dụng **SignalR** để push thông báo real-time đến client (Web/Mobile) trong kiến trúc modular của Edumy. System Module đóng vai trò là **trung tâm hub** — host SignalR Hub và Internal REST API, trong khi các Business Module (Course, Payment, Authentication) gọi qua HTTP nội bộ để yêu cầu gửi notification.

## Luồng hiện hành

Triển khai migration `AddNotificationOutboxAndTemplates` trước khi khởi động các module phát thông báo. Bảng `NotificationOutbox` do System Module sở hữu, dùng khóa `Id` tự tăng và `EventKey` duy nhất. Auth, Course và Payment ghi yêu cầu vào cùng bảng trong transaction nghiệp vụ; worker của mỗi module đọc các hàng có `SourceModule` tương ứng và gửi bằng `InternalNotificationClient` hiện có. Worker System xử lý tin nhắn chat. Khi gửi lỗi, worker lưu số lần thử, lỗi và thời điểm thử lại; `EventKey` bảo vệ việc tạo bản ghi `Notifications` trùng. `NotificationOutbox` không kế thừa `BaseEntity` vì hàng đợi cần khóa `long` và không dùng các trường danh mục/soft delete của `BaseEntity`.

Migration `AddNotificationOutboxWakeup` tạo trigger phát PostgreSQL `NOTIFY` sau khi insert outbox được commit. Mỗi worker giữ một kết nối `LISTEN edumy_notification_{SourceModule}`, quét hàng tồn sau khi đăng ký kênh, rồi xử lý ngay khi được đánh thức. Một lần quét dự phòng mỗi 60 giây xử lý tín hiệu bị lỡ và các retry đến hạn. Khi kết nối lắng nghe lỗi, worker tự nối lại với thời gian chờ tăng dần tới 60 giây. Index một phần trên `(SourceModule, NextAttemptAt, Id)` phục vụ truy vấn lấy hàng đến hạn. Phải áp dụng **cả hai migration** trước khi chạy phiên bản worker này.

Để theo dõi sau triển khai, kiểm tra số lần gọi truy vấn claim trong PostgreSQL, các hàng có `DeliveredAt IS NULL` và `NextAttemptAt <= NOW()`, cùng log `Notification listener failed; reconnecting`. Khi hàng đợi rỗng và kết nối ổn định, mỗi worker chỉ chạy một truy vấn claim mỗi phút.

Gọi `POST /system-module/api/v2/CatNotificationType/Seed` với JWT có policy `AdminOrMaintainer` để đồng bộ tất cả mã từ `NotificationType` vào `CAT_NotificationTypes`. Endpoint có thể gọi lại, giữ ID và trạng thái của bản ghi cũ. Bản ghi mới ở trạng thái Active. Notification được lưu với khóa ngoại `NotificationTypeId` trỏ đến danh mục này; mã chưa được seed hoặc inactive sẽ tiếp tục nằm trong hàng đợi để thử lại.

FE kết nối `/system-module/hubs/notification` bằng JWT, nghe `NotificationReceived`, lấy danh sách qua `POST /api/v2/UserNotification/Pagination`, lấy số chưa đọc qua `GET /api/v2/UserNotification/unread-count` và đánh dấu từng mục bằng `PUT /api/v2/UserNotification/read`. `PUT /api/v2/UserNotification/read-all` không cần body, chỉ đánh dấu các mục chưa đọc của người dùng đang đăng nhập và trả về số mục đã cập nhật. `TemplateData` là chuỗi JSON dùng để dựng nội dung theo ngôn ngữ của FE.

Các ví dụ `Task.Run` ở các mục bên dưới mô tả cách gửi cũ và không còn là mẫu để thêm sự kiện nghiệp vụ; dùng hàng đợi trong transaction như luồng hiện hành.

**Vấn đề giải quyết:**

- Mỗi Business Module cần gửi thông báo khi có sự kiện (đăng ký khóa học, thanh toán thành công, xác thực, etc.)
- Không thể import trực tiếp giữa các module do kiến trúc modular
- Cần một cơ chế tập trung xử lý notification, lưu DB và push real-time đồng thời

**Giải pháp:**

- System Module expose Internal REST API (`POST /internal/notifications`) với xác thực token nội bộ (`X-Internal-Token`)
- Mỗi Business Module có `InternalNotificationClient` (Typed HttpClient) gọi sang System Module
- `NotificationService` xử lý lưu DB (Notification + UserNotification) và push qua `IHubContext<NotificationHub>`
- Client kết nối với Hub endpoint `/system-module/hubs/notification` qua JWT

---

# 2. Technology Stack

| Thành phần             | Công nghệ                         | Phiên bản               |
| ---------------------- | --------------------------------- | ----------------------- |
| Real-time transport    | SignalR                           | ASP.NET Core 8 built-in |
| HTTP Client            | IHttpClientFactory + Typed Client | ASP.NET Core 8          |
| ORM / DB               | EF Core + PostgreSQL              | 8.x                     |
| Configuration          | IOptions\<T\>                     | ASP.NET Core 8          |
| DI Container           | Autofac                           | Assembly scanning       |
| Auth (Client → Hub)    | JWT Bearer                        | ASP.NET Core 8          |
| Auth (Module → Module) | X-Internal-Token header           | Custom                  |
| Web Server             | Kestrel + Nginx reverse proxy     | Production: Nginx       |
| TLS                    | Cloudflare                        | Production              |

---

# 3. Architecture Overview

## 3.1 Component Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                        Client (Web/Mobile)                  │
│                                                             │
│   SignalR Connection: /system-module/hubs/notification      │
│   Auth: JWT Bearer Token                                    │
│                                                             │
│   On "NotificationReceived" → Hiển thị notification popup   │
└──────────────────────────┬──────────────────────────────────┘
                           │ SignalR WebSocket
                           ▼
┌─────────────────────────────────────────────────────────────┐
│                    System Module                             │
│                                                             │
│  ┌──────────────────────┐    ┌────────────────────────────┐ │
│  │   NotificationHub    │    │ InternalNotificationCtrl   │ │
│  │   [Authorize]        │    │ [AllowAnonymous]           │ │
│  │   - OnConnectedAsync │    │ - X-Internal-Token check   │ │
│  │   - OnDisconnected   │    │ - Validate request body    │ │
│  └──────────┬───────────┘    └────────────┬───────────────┘ │
│             │                             │                  │
│             │ IHubContext                  │                  │
│             ▼                             ▼                  │
│  ┌──────────────────────────────────────────────────────┐   │
│  │              NotificationService                      │   │
│  │  1. Lookup CAT_NotificationTypes by Code              │   │
│  │  2. Create Notification entity → Save DB              │   │
│  │  3. Create UserNotification (IsRead=false) → Save DB  │   │
│  │  4. Push via IHubContext → "NotificationReceived"      │   │
│  └──────────────────────────────────────────────────────┘   │
│             │                                                │
│             ▼                                                │
│  ┌──────────────────────────┐                               │
│  │  PostgreSQL Database      │                               │
│  │  - CAT_NotificationTypes  │                               │
│  │  - Notifications          │                               │
│  │  - UserNotifications      │                               │
│  └──────────────────────────┘                               │
└─────────────────────────────────────────────────────────────┘
         ▲                                      ▲
         │ HTTP POST                            │ HTTP POST
         │ X-Internal-Token                     │ X-Internal-Token
         │                                      │
┌────────┴──────────┐  ┌───────────────────────┴─────────────┐
│  Course Module     │  │         Payment Module               │
│                    │  │                                      │
│ InternalNotif...   │  │  InternalNotif...                    │
│ (Typed HttpClient) │  │  (Typed HttpClient)                  │
│                    │  │                                      │
│ Fire-and-forget:   │  │  Fire-and-forget:                    │
│ _ = Task.Run(...)  │  │  _ = Task.Run(...)                   │
└────────────────────┘  └──────────────────────────────────────┘
         ▲
         │ HTTP POST
         │ X-Internal-Token
         │
┌────────┴──────────┐
│ Auth Module        │
│                    │
│ InternalNotif...   │
│ (Typed HttpClient) │
└────────────────────┘
```

## 3.2 Data Flow

```
Business Event (Course Enrolled, Payment Success, etc.)
    │
    ▼
Business Module calls InternalNotificationClient.PushNotificationAsync()
    │
    ▼ (HTTP POST, fire-and-forget, 3s timeout)
System Module: InternalNotificationController.PushNotification()
    │
    ├── Validate X-Internal-Token
    ├── Validate request body
    │
    ▼
NotificationService.PushNotificationAsync()
    │
    ├── 1. Lookup CAT_NotificationTypes by Code → Get notification type info
    ├── 2. Create Notification entity → Save to DB
    ├── 3. Create UserNotification (IsRead=false) → Save to DB
    ├── 4. Build NotificationResponse payload
    │
    ▼
IHubContext<NotificationHub>.Clients.User(userId).SendAsync("NotificationReceived", payload)
    │
    ▼
Client receives "NotificationReceived" event → Display notification
```

---

# 4. Directory Structure

```
SystemManagementModule/
├── Presentation.Services/
│   ├── Hubs/
│   │   ├── NotificationHub.cs              # SignalR Hub trung tâm
│   │   └── CustomUserIdProvider.cs         # Maps JWT claim → SignalR UserId
│   ├── Interfaces/
│   │   └── INotificationService.cs         # Interface dịch vụ notification
│   └── Services/
│       └── NotificationService.cs          # Core logic: lookup type → save DB → push SignalR
│
├── Presentation.Context/
│   └── dto/Notification/
│       ├── PushNotificationRequest.cs      # DTO đầu vào (input)
│       └── NotificationResponse.cs         # DTO đầu ra (SignalR payload)
│
├── Presentation.Models/
│   └── Configurations/
│       └── InternalApiConfiguration.cs     # Typed config (Token, BaseUrl)
│
├── Presentation.SystemManagement.API/
│   ├── Controllers/
│   │   └── InternalNotificationController.cs  # Internal REST API endpoint
│   ├── Program.cs                          # AddSignalR() + MapHub() + Config binding
│   └── appsettings.json                    # InternalApi.Token configuration
│
CourseManagementModule/  (replicated across Business Modules)
├── Presentation.Services/
│   └── Clients/
│       └── InternalNotificationClient.cs   # Typed HttpClient wrapper
├── Presentation.CourseManagement.API/
│   ├── Program.cs                          # AddHttpClient<InternalNotificationClient>()
│   └── appsettings.json                    # InternalApi.Token + BaseUrl
```

---

# 5. Detailed Component Breakdown

## 5.1 SignalR Hub — NotificationHub

**File:** `Presentation.Services/Hubs/NotificationHub.cs`

```csharp
[Authorize]
public class NotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
```

- Attribute `[Authorize]` — yêu cầu JWT token hợp lệ khi kết nối
- Endpoint: `/system-module/hubs/notification`
- Hub không có method nào được gọi bởi client — chỉ nhận push từ server
- `OnConnectedAsync` / `OnDisconnectedAsync` có thể mở rộng để quản lý group, online status, v.v.

## 5.2 Custom UserIdProvider

**File:** `Presentation.Services/Hubs/CustomUserIdProvider.cs`

```csharp
public class CustomUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
    {
        return connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? connection.User?.FindFirst("sub")?.Value;
    }
}
```

- Maps JWT claim sang User ID để `Clients.User(userId)` hoạt động đúng
- Ưu tiên `ClaimTypes.NameIdentifier`, fallback `"sub"`
- **Không cần đăng ký thủ công** — Autofac assembly scanning tự động detect và register

## 5.3 NotificationService

**File:** `Presentation.Services/Services/NotificationService.cs`

```csharp
public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;

    public async Task PushNotificationAsync(PushNotificationRequest request)
    {
        // 1. Lookup NotificationType theo Code
        var notificationType = await _context.CAT_NotificationTypes
            .FirstOrDefaultAsync(x => x.Code == request.NotificationTypeCode
                                   && x.Status == GeneralStatus.Active);

        if (notificationType == null)
            throw new InvalidOperationException(
                $"NotificationType with code '{request.NotificationTypeCode}' not found or inactive.");

        // 2. Tạo Notification entity → Lưu DB
        var notification = new Notification { ... };
        _context.Notifications.Add(notification);
        await _context.SaveChangesAsync();

        // 3. Tạo UserNotification (IsRead = false) → Lưu DB
        var userNotification = new UserNotification { ... };
        _context.UserNotifications.Add(userNotification);
        await _context.SaveChangesAsync();

        // 4. Push qua SignalR Hub
        var payload = new NotificationResponse { ... };
        await _hubContext.Clients.User(request.UserId)
            .SendAsync("NotificationReceived", payload);
    }
}
```

- **Lookup → Save → Push** pattern
- `CAT_NotificationTypes` chứa các loại notification đã được seed trong DB
- `UserNotification` lưu trạng thái đã đọc/chưa đọc
- Exception `InvalidOperationException` khi notification type không tồn tại hoặc inactive
- Tự động đăng ký bởi Autofac qua assembly scanning

## 5.4 Internal REST API — InternalNotificationController

**File:** `Presentation.SystemManagement.API/Controllers/InternalNotificationController.cs`

```csharp
[ApiController]
[AllowAnonymous]
[Route("internal/notifications")]
public class InternalNotificationController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> PushNotification(
        [FromHeader(Name = "X-Internal-Token")] string? token,
        [FromBody] PushNotificationRequest request)
    {
        // 1. Validate X-Internal-Token
        // 2. Validate request body
        // 3. Call NotificationService.PushNotificationAsync()
    }
}
```

**Quan trọng:**

- `[AllowAnonymous]` — bypass global `[Authorize]` filter, cho phép Business Module gọi mà không cần JWT
- Token xác thực thủ công từ `IOptions<InternalApiConfiguration>`
- Route: `POST /system-module/api/v2/internal/notifications`
- Header yêu cầu: `X-Internal-Token: {token}`

## 5.5 InternalNotificationClient (Business Module)

**File:** `Presentation.Services/Clients/InternalNotificationClient.cs`

```csharp
public class InternalNotificationClient
{
    private readonly HttpClient _httpClient;

    public async Task PushNotificationAsync(PushNotificationRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "system-module/api/v2/internal/notifications", request);
        response.EnsureSuccessStatusCode();
    }
}
```

**Fire-and-forget pattern trong Business Module:**

```csharp
_ = Task.Run(async () =>
{
    try
    {
        await _internalNotificationClient.PushNotificationAsync(new PushNotificationRequest
        {
            UserId = userId,
            NotificationTypeCode = "COURSE_ENROLLED",
            Title = "Đăng ký khóa học thành công",
            Message = "Bạn đã đăng ký khóa học ABC thành công.",
            ActionUrl = "/courses/123",
            EntityId = 123,
            EntityType = "Course"
        });
    }
    catch { /* Log error, don't block business logic */ }
});
```

---

# 6. Configuration Reference

## 6.1 System Module — appsettings.json

```json
{
    "InternalApi": {
        "Token": "{YOUR_INTERNAL_API_TOKEN}"
    }
}
```

**Bind:** `builder.Configuration.GetSection("InternalApi")` → `InternalApiConfiguration`

> **Lưu ý:** Token phải là UUID ngẫu nhiên. **KHÔNG** hardcode token thật trong `appsettings.json`. Token thực tế được quản lý qua environment variables (xem section 6.3). Dùng `dotnet user-secrets` hoặc `.env` khi phát triển local.

## 6.2 Business Module — appsettings.json

```json
{
    "InternalApi": {
        "Token": "{YOUR_INTERNAL_API_TOKEN}",
        "BaseUrl": "http://system-module:5243"
    }
}
```

**Bind:** `builder.Configuration.GetSection("InternalApi")` → `InternalApiConfiguration`
**Docker:** BaseUrl dùng Docker service name (`http://system-module:5243`)
**Local:** BaseUrl dùng `http://localhost:5243`

> **Lưu ý:** Token phải khớp với System Module. managed qua environment variables.

## 6.3 Environment Variables (.env) — Nguồn chính

Đây là **nguồn duy nhất** chứa secret. `appsettings.json` chỉ chứa placeholder.

```env
# Internal API Token for inter-module communication
# Tạo token mới: uuidgen (Linux/Mac) hoặc [guid]::NewGuid() (PowerShell)
InternalApi__Token={YOUR_INTERNAL_API_TOKEN}

# Internal API BaseUrl for each Business Module (points to System Module)
InternalApi__BaseUrl=http://system-module:5243
```

**Quy trình cập nhật token:**
1. Tạo token mới: `uuidgen` (hoặc `python3 -c "import uuid; print(uuid.uuid4())"`)
2. Cập nhật `.env` ở tất cả các module
3. Deploy lại các module

## 6.4 Program.cs Registration

**System Module (Host):**

```csharp
// SignalR
builder.Services.AddSignalR();
// Config binding
builder.Services.Configure<InternalApiConfiguration>(
    builder.Configuration.GetSection("InternalApi"));
// Mapping
app.MapHub<NotificationHub>("/system-module/hubs/notification");
```

**Business Module (Caller):**

```csharp
// Config binding
builder.Services.Configure<InternalApiConfiguration>(
    builder.Configuration.GetSection("InternalApi"));
// Typed HttpClient
builder.Services.AddHttpClient<InternalNotificationClient>((sp, client) =>
{
    var config = sp.GetRequiredService<IOptions<InternalApiConfiguration>>().Value;
    client.BaseAddress = new Uri(config.BaseUrl);
    client.DefaultRequestHeaders.Add("X-Internal-Token", config.Token);
    client.Timeout = TimeSpan.FromSeconds(3);
});
```

---

# 7. DTO Reference

## 7.1 PushNotificationRequest (Input)

| Field                  | Type      | Required | Mô tả                                          |
| ---------------------- | --------- | -------- | ---------------------------------------------- |
| `UserId`               | `string`  | Yes      | ID người dùng nhận notification                |
| `NotificationTypeCode` | `string`  | Yes      | Code loại notification (VD: `COURSE_ENROLLED`) |
| `Title`                | `string`  | Yes      | Tiêu đề notification                           |
| `Message`              | `string`  | Yes      | Nội dung chi tiết (hỗ trợ HTML/Markdown)       |
| `ActionUrl`            | `string?` | No       | URL điều hướng khi click                       |
| `EntityId`             | `int?`    | No       | ID entity liên quan                            |
| `EntityType`           | `string?` | No       | Tên entity liên quan (VD: `"Course"`)          |

## 7.2 NotificationResponse (SignalR Payload)

| Field        | Type       | Mô tả                             |
| ------------ | ---------- | --------------------------------- |
| `Id`         | `int`      | ID notification                   |
| `Title`      | `string`   | Tiêu đề                           |
| `Content`    | `string`   | Nội dung                          |
| `ActionUrl`  | `string?`  | URL điều hướng                    |
| `EntityId`   | `int?`     | ID entity liên quan               |
| `EntityType` | `string?`  | Tên entity liên quan              |
| `TypeCode`   | `string`   | Code loại notification            |
| `TypeName`   | `string`   | Tên hiển thị loại notification    |
| `Icon`       | `string?`  | Material Icon name hoặc CSS class |
| `Color`      | `string?`  | Màu chủ đạo (hex hoặc color name) |
| `IsRead`     | `bool`     | Trạng thái đã đọc                 |
| `CreatedAt`  | `DateTime` | Thời gian nhận                    |

---

# 8. Hướng dẫn sử dụng

## 8.1 Quản lý Notification Types (CRUD API)

NotificationType là bắt buộc trước khi gửi notification. Code phải **duy nhất** trong hệ thống.

**Cách 1: Tạo/Sửa qua CRUD API (Khuyến nghị)**

`CAT_NotificationType` có sẵn CRUD API theo đúng pattern của tất cả CAT_ controllers trong hệ thống.

| HTTP Method | Route | Action | Mô tả |
|---|---|---|---|
| `GET /CatNotificationType` | `HttpGet` | `GetActive()` | Lấy tất cả loại thông báo đang hoạt động |
| `POST /CatNotificationType/Pagination` | `HttpPost("[action]")` | `Pagination(PagingRequest)` | Phân trang tìm kiếm |
| `GET /CatNotificationType/{id}` | `HttpGet("{id}")` | `GetById(int id)` | Lấy theo ID |
| `POST /CatNotificationType` | `HttpPost` | `Create(CatNotificationTypeVM)` | Tạo mới |
| `POST /CatNotificationType/Seed` | `HttpPost("[action]")` | `Seed()` | Đồng bộ các mã trong `NotificationType` |
| `PUT /CatNotificationType/{id}` | `HttpPut("{id}")` | `Update(int id, NotificationTypeCreate)` | Cập nhật |
| `DELETE /CatNotificationType/{id}` | `HttpDelete("{id}")` | `Delete(int id)` | Soft delete (đổi Status) |

**Ví dụ tạo Notification Type bằng curl:**

```bash
curl -X POST http://localhost:5243/system-module/api/v2/CatNotificationType \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer {jwt_token}" \
  -d '{
    "code": "COURSE_ENROLLED",
    "name": "Đăng ký khóa học",
    "description": "Thông báo khi user đăng ký khóa học thành công",
    "icon": "school",
    "color": "#4CAF50",
    "status": 1
  }'
```

**Các loại thông báo mặc định nên tạo:**

| Code | Tên | Icon | Color |
|---|---|---|---|
| `COURSE_ENROLLED` | Đăng ký khóa học | `school` | `#4CAF50` |
| `COURSE_COMPLETED` | Hoàn thành khóa học | `emoji_events` | `#FF9800` |
| `PAYMENT_SUCCESS` | Thanh toán thành công | `payment` | `#2196F3` |
| `CERTIFICATE_ISSUED` | Cấp chứng chỉ | `workspace` | `#9C27B0` |
| `EXAM_REMINDER` | Nhắc lịch thi | `alarm` | `#F44336` |
| `SYSTEM_ANNOUNCEMENT` | Thông báo hệ thống | `campaign` | `#607D8B` |

**Lưu ý:**
- `Code` phải **duy nhất** (có unique index) — hệ thống sẽ trả lỗi nếu trùng
- `Status = 1` (Active) mới dùng được
- Soft delete: `DELETE` chỉ đổi `Status = Deleted`, không xóa cứng
- Không thể xóa loại đang có notification sử dụng (reference check)

**Cách 2: Seed trực tiếp qua SQL (Production nhanh)**

```sql
INSERT INTO "CAT_NotificationTypes" ("Code", "Name", "Description", "Icon", "Color", "Status", "CreatedAt")
VALUES
  ('COURSE_ENROLLED',    'Đăng ký khóa học',       'Thông báo khi user đăng ký khóa học thành công',   'school',       '#4CAF50', 1, NOW()),
  ('PAYMENT_SUCCESS',    'Thanh toán thành công',   'Thông báo xác nhận thanh toán',                    'payment',      '#2196F3', 1, NOW());
```

**Architecture:**

```
CatNotificationTypeController
    │
    ├── ICatNotificationTypeService
    │       └── CatNotificationTypeService : EntityServices<CAT_NotificationType>
    │               └── INotificationTypeRepository
    │                       └── NotificationTypeRepository : Repository<CAT_NotificationType>
    │
    ├── IMapper (AutoMapperConfiguration)
    │       ├── CAT_NotificationType ↔ CatNotificationTypeVM
    │       └── CAT_NotificationType ↔ NotificationTypeCreate
    │
    └── Localization
            ├── CatNotificationTypeController.vi.resx
            └── CatNotificationTypeController.en.resx
```

**Files đã tạo:**

| # | File | Path |
|---|---|---|
| 1 | `INotificationTypeRepository.cs` | `Presentation.Repository/Interfaces/` |
| 2 | `NotificationTypeRepository.cs` | `Presentation.Repository/Repositories/` |
| 3 | `ICatNotificationTypeService.cs` | `Presentation.Services/Interfaces/` |
| 4 | `CatNotificationTypeService.cs` | `Presentation.Services/Services/` |
| 5 | `CatNotificationTypeVM.cs` | `Presentation.Context/viewmodels/` |
| 6 | `NotificationTypeCreate.cs` | `Presentation.Context/dto/NotificationType/` |
| 7 | `CatNotificationTypeController.cs` | `Presentation.SystemManagement.API/Controllers/` |
| 8 | `CatNotificationTypeController.vi.resx` | `Presentation.SystemManagement.API/Resources/` |
| 9 | `CatNotificationTypeController.en.resx` | `Presentation.SystemManagement.API/Resources/` |

**Cập nhật:**
- `AutoMapperConfiguration.cs` — thêm mapping cho `CAT_NotificationType`

## 8.2 Gửi notification từ Business Module

**Ví dụ đầy đủ trong Course Service:**

```csharp
// 1. Inject InternalNotificationClient
public class CourseService : ICourseService
{
    private readonly InternalNotificationClient _notificationClient;
    private readonly ILogger<CourseService> _logger;

    public CourseService(
        InternalNotificationClient notificationClient,
        ILogger<CourseService> logger)
    {
        _notificationClient = notificationClient;
        _logger = logger;
    }

    // 2. Gọi fire-and-forget sau business logic
    public async Task EnrollCourseAsync(string userId, int courseId)
    {
        // Business logic: tạo enrollment, thanh toán, etc.
        var enrollment = new Enrollment { UserId = userId, CourseId = courseId };
        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();

        // Gửi notification (fire-and-forget, không block)
        _ = Task.Run(async () =>
        {
            try
            {
                await _notificationClient.PushNotificationAsync(new PushNotificationRequest
                {
                    UserId = userId,
                    NotificationTypeCode = "COURSE_ENROLLED",
                    Title = "Đăng ký khóa học thành công",
                    Message = $"Bạn đã đăng ký khóa học #{courseId} thành công.",
                    ActionUrl = $"/courses/{courseId}",
                    EntityId = courseId,
                    EntityType = "Course"
                });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to push notification for course enrollment");
            }
        });
    }
}
```

**Lưu ý:**
- Luôn dùng `try/catch` trong `Task.Run` để tránh crash process
- `_logger.LogWarning` thay vì `_logger.LogError` vì notification fail là secondary concern
- `Task.Run` chạy trên thread pool, không block response cho user

## 8.3 Kết nối Client

### Web Client (JavaScript)

```javascript
import * as signalR from "@microsoft/signalr";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/system-module/hubs/notification", {
        accessTokenFactory: () => localStorage.getItem("jwt_token"),
    })
    .withAutomaticReconnect()
    .build();

// Lắng nghe notification
connection.on("NotificationReceived", (notification) => {
    console.log("Notification:", notification);
    // Hiển thị toast/popup
    showToast(notification.Title, notification.Content);
    // Cập nhật badge count
    updateNotificationBadge();
});

// Bắt đầu kết nối
connection.start()
    .then(() => console.log("SignalR connected"))
    .catch(err => console.error("SignalR connection error:", err));

// Xử lý reconnect
connection.onreconnecting(() => console.log("Reconnecting..."));
connection.onreconnected(() => console.log("Reconnected"));
connection.onclose(() => console.log("Connection closed"));
```

### Mobile Client (C# / Xamarin / MAUI)

```csharp
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl($"{baseUrl}/system-module/hubs/notification", options =>
    {
        options.AccessTokenProvider = () => Task.FromResult(jwtToken);
    })
    .WithAutomaticReconnect()
    .Build();

connection.On<NotificationResponse>("NotificationReceived", (notification) =>
{
    MainThread.BeginInvokeOnMainThread(() =>
    {
        // Hiển thị notification trên UI
        ShowNotificationToast(notification);
    });
});

await connection.StartAsync();
```

## 8.4 Test & Debug

### Test Internal API bằng curl

```bash
# Generate token (lấy từ .env)
# TOKEN=$(grep InternalApi__Token .env | cut -d'=' -f2)
TOKEN="{YOUR_INTERNAL_API_TOKEN}"

# Test gửi notification
curl -X POST http://localhost:5243/system-module/api/v2/internal/notifications \
  -H "Content-Type: application/json" \
  -H "X-Internal-Token: $TOKEN" \
  -d '{
    "userId": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "notificationTypeCode": "COURSE_ENROLLED",
    "title": "Test Notification",
    "message": "This is a test notification",
    "actionUrl": "/courses/1",
    "entityId": 1,
    "entityType": "Course"
  }'

# Expected: 200 OK với response {"success":true,"data":"Notification sent successfully."}
# Error 401: Token sai hoặc missing header
# Error 400: Thiếu UserId hoặc NotificationTypeCode
# Error 400: NotificationType code không tồn tại hoặc inactive
```

### Test SignalR Hub bằng .NET Console

```csharp
using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5243/system-module/hubs/notification")
    .Build();

connection.On<dynamic>("NotificationReceived", (notification) =>
{
    Console.WriteLine($"Received: {notification.title} - {notification.content}");
});

await connection.StartAsync();
Console.WriteLine("Connected to NotificationHub. Waiting for notifications...");
Console.ReadLine();
```

### Kiểm tra DB

```sql
-- Xem các NotificationTypes hiện có
SELECT "Id", "Code", "Name", "Status" FROM "CAT_NotificationTypes";

-- Xem notifications đã gửi
SELECT n."Id", n."Title", n."Content", un."UserId", un."IsRead", un."CreatedAt"
FROM "Notifications" n
JOIN "UserNotifications" un ON n."Id" = un."NotificationId"
ORDER BY un."CreatedAt" DESC
LIMIT 20;

-- Đếm unread notifications theo user
SELECT un."UserId", COUNT(*) as "UnreadCount"
FROM "UserNotifications" un
WHERE un."IsRead" = false
GROUP BY un."UserId";
```

## 8.5 Danh sách Notification Types hiện có

| Code | Tên | Icon | Mô tả |
|---|---|---|---|
| `COURSE_ENROLLED` | Đăng ký khóa học | `school` | Khi user đăng ký khóa học thành công |
| `COURSE_COMPLETED` | Hoàn thành khóa học | `emoji_events` | Khi user hoàn thành khóa học |
| `PAYMENT_SUCCESS` | Thanh toán thành công | `payment` | Xác nhận thanh toán |
| `CERTIFICATE_ISSUED` | Cấp chứng chỉ | `workspace` | Khi chứng chỉ được phát hành |
| `EXAM_REMINDER` | Nhắc lịch thi | `alarm` | Nhắc nhở lịch thi |
| `SYSTEM_ANNOUNCEMENT` | Thông báo hệ thống | `campaign` | Thông báo chung |

> **Để thêm loại mới:** Thực hiện theo section 8.1 (Seed Notification Types).

---

# 9. SignalR Client Usage ( cũ — đã tích hợp vào section 8)

> **Lưu ý:** Nội dung section này đã được tích hợp vào section 8 (Hướng dẫn sử dụng). Giữ lại tham chiếu ở đây để backward compatibility.

## 9.1 Web Client (JavaScript)

```javascript
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/system-module/hubs/notification", {
        accessTokenFactory: () => localStorage.getItem("jwt_token"),
    })
    .withAutomaticReconnect()
    .build();

connection.on("NotificationReceived", (notification) => {
    console.log("New notification:", notification);
    // Hiển thị popup, update badge count, etc.
});

connection.start().catch((err) => console.error(err));
```

## 9.2 Mobile Client (Xamarin / MAUI / Flutter)

Sử dụng SignalR client library tương ứng, kết nối với:

- **URL:** `{BaseUrl}/system-module/hubs/notification`
- **Auth:** JWT Bearer token

---

# 10. Adding Notification to a New Business Module

## Bước 1: Tạo DTO

Tạo file `PushNotificationRequest.cs` trong module (copy từ System Module hoặc Course Module).

## Bước 2: Tạo InternalNotificationClient

Tạo file `InternalNotificationClient.cs`:

```csharp
public class InternalNotificationClient
{
    private readonly HttpClient _httpClient;

    public InternalNotificationClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task PushNotificationAsync(PushNotificationRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "system-module/api/v2/internal/notifications", request);
        response.EnsureSuccessStatusCode();
    }
}
```

## Bước 3: Đăng ký trong Program.cs

```csharp
builder.Services.Configure<InternalApiConfiguration>(
    builder.Configuration.GetSection("InternalApi"));

builder.Services.AddHttpClient<InternalNotificationClient>((sp, client) =>
{
    var config = sp.GetRequiredService<IOptions<InternalApiConfiguration>>().Value;
    client.BaseAddress = new Uri(config.BaseUrl);
    client.DefaultRequestHeaders.Add("X-Internal-Token", config.Token);
    client.Timeout = TimeSpan.FromSeconds(3);
});
```

## Bước 4: Cấu hình appsettings.json

```json
{
    "InternalApi": {
        "Token": "{YOUR_INTERNAL_API_TOKEN}",
        "BaseUrl": "http://system-module:5243"
    }
}
```

> Token phải khớp với System Module. Quản lý qua environment variables (xem section 6.3).

## Bước 5: Seed NotificationType trong DB

Đảm bảo `CAT_NotificationTypes` có bản ghi với `Code` tương ứng:

```sql
INSERT INTO "CAT_NotificationTypes" ("Code", "Name", "Icon", "Color", "Status")
VALUES ('YOUR_NOTIFICATION_CODE', 'Your Notification Name', 'notifications', '#4CAF50', 1);
```

## Bước 6: Gọi trong Business Logic

```csharp
_ = Task.Run(async () =>
{
    try
    {
        await _internalNotificationClient.PushNotificationAsync(new PushNotificationRequest
        {
            UserId = targetUserId,
            NotificationTypeCode = "YOUR_NOTIFICATION_CODE",
            Title = "Notification Title",
            Message = "Notification message...",
            ActionUrl = "/your-entity/123",
            EntityId = 123,
            EntityType = "YourEntity"
        });
    }
    catch (Exception ex)
    {
        _logger.LogWarning(ex, "Failed to push notification");
    }
});
```

---

# 11. Troubleshooting

Khi FE local (`http://localhost:5173`) kết nối trực tiếp tới System Module
(`http://localhost:5243`), SignalR JavaScript client gửi negotiate với
credentials. CORS của System Module phải cho phép chính xác origin này và
trả `Access-Control-Allow-Credentials: true`. Kiểm tra preflight bằng:

```bash
curl -i -X OPTIONS 'http://localhost:5243/system-module/hubs/notification/negotiate?negotiateVersion=1' \
  -H 'Origin: http://localhost:5173' \
  -H 'Access-Control-Request-Method: POST' \
  -H 'Access-Control-Request-Headers: x-requested-with,x-signalr-user-agent,content-type'
```

Response cần có `Access-Control-Allow-Origin: http://localhost:5173`,
`Access-Control-Allow-Credentials: true` và cho phép các request header trên.
Ở production, Nginx còn phải cho phép `X-SignalR-User-Agent` trong CORS
preflight và chuyển tiếp WebSocket `Upgrade` tới System Module.

| Vấn đề                                                      | Nguyên nhân                                                    | Giải pháp                                                                                                   |
| ----------------------------------------------------------- | -------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------- |
| Business Module 401 khi gọi Internal API                    | Token không khớp hoặc missing header                           | Kiểm tra `appsettings.json` có `X-Internal-Token` đúng; kiểm tra `InternalNotificationClient` có add header |
| Notification không hiển thị trên client                     | SignalR connection chưa authenticated                          | Kiểm tra JWT token hợp lệ; kiểm tra `CustomUserIdProvider` map đúng claim                                   |
| `NotificationType with code 'X' not found`                  | Code không tồn tại hoặc inactive trong `CAT_NotificationTypes` | Kiểm tra DB, đảm bảo NotificationType đã seed và `Status = Active`                                          |
| Connection timeout khi gọi System Module từ Business Module | Docker network hoặc System Module down                         | Kiểm tra `BaseUrl` đúng Docker service name; kiểm tra System Module đang chạy                               |
| Client nhận notification nhưng userId sai                   | `CustomUserIdProvider` map sai claim                           | Kiểm tra JWT token có chứa `ClaimTypes.NameIdentifier` hoặc `sub`                                           |

---

# 12. Future Enhancements

- **FCM/APNs Push:** Tích hợp background job gửi push notification cho mobile offline (đã có TODO trong `NotificationService`)
- **Notification Groups:** Push theo group (lớp học, tổ chức) thay vì user đơn lẻ
- **Read/Update API:** REST API đánh dấu đã đọc, cập nhật trạng thái
- **WebSocket fallback:** Auto downgrade từ WebSocket → Server-Sent Events → Long Polling
- **Rate limiting:** Giới hạn số lượng notification mỗi user mỗi ngày
- **Notification Preferences:** User tự chọn loại notification muốn nhận
