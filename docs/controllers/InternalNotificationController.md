# InternalNotificationController — gửi thông báo từ module nội bộ

**Route:** `/system-module/api/v2/internal/notifications` · **Nguồn:** `Presentation.SystemManagement.API/Controllers/InternalNotificationController.cs`, `Presentation.Services/Services/NotificationService.cs`. Đây là API server-to-server. `[AllowAnonymous]` bỏ JWT nhưng bắt buộc header `X-Internal-Token` khớp cấu hình `InternalApi:Token`. Frontend **không nên giữ token nội bộ hoặc gọi endpoint này trực tiếp**; để backend module gọi.

## Endpoint

`POST /system-module/api/v2/internal/notifications`, `Content-Type: application/json`, header `X-Internal-Token: <configured-token>`.

```json
{
  "userId": "user-id",
  "notificationTypeCode": "COURSE_ENROLLED",
  "title": "Đăng ký khóa học thành công",
  "message": "Bạn đã đăng ký khóa học ABC.",
  "actionUrl": "/courses/123",
  "entityId": 123,
  "entityType": "Course"
}
```

`userId` và `notificationTypeCode` phải khác null/rỗng theo action. `title`, `message` là string trong DTO (không có kiểm tra bắt buộc tường minh trong action); `actionUrl`, `entityId`, `entityType` tùy chọn. Service chỉ chấp nhận loại thông báo đang Active, so mã theo so sánh chuẩn hóa tiếng Việt. Tạo `Notification` và `UserNotification` chưa đọc, lưu DB, rồi phát sự kiện SignalR `NotificationReceived` tới user qua `/system-module/hubs/notification`.

## Response và lỗi

Controller tự tạo `ResultModel`, nhưng `ReturnResponseAttribute` lại bọc một lần nữa. Ví dụ thành công: `{ "success": true, "error": "", "data": { "success": true, "error": "", "data": "Notification sent successfully." } }`. Lỗi 400/401/500 từ action cũng có `ResultModel` **bên trong `data` của envelope ngoài**; `error` ngoài có thể rỗng, nên client nội bộ cần đọc HTTP status và `data.error`.

| HTTP | Điều kiện |
|---|---|
| 200 | Lưu và gửi realtime hoàn tất. |
| 401 | Thiếu/sai `X-Internal-Token`. |
| 400 | Thiếu userId/type code; hoặc type không tồn tại/không Active (`InvalidOperationException`). |
| 500 | Lỗi lưu DB hoặc phát SignalR, thông điệp `An internal error occurred while pushing notification.`. |

Service lưu DB trước khi phát realtime; nếu phát SignalR lỗi, HTTP có thể là 500 dù thông báo đã được lưu. Bên gọi cần tránh retry mù quáng nếu chưa có cơ chế idempotency. Không có `clientRequestId` trong hợp đồng hiện tại.
