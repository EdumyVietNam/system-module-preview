# Chat REST + SignalR

Luồng chat là Q&A 1-1 theo khóa học giữa một học viên đã ghi danh và giảng viên sở hữu khóa học.

## Quy tắc nghiệp vụ

- Chỉ tài khoản đang hoạt động mới sử dụng chat.
- Chỉ học viên có `Enrollment.Status = Active` được tạo phòng; giảng viên là `Course.CreatorId`.
- Mỗi bộ `(StudentId, InstructorId, CourseId)` có đúng một phòng.
- Chỉ hai participant được đọc/gửi/đánh dấu đã đọc. Admin và Maintainer không có quyền đọc thay.
- Tin nhắn là text sau khi trim, dài từ 1 đến 4000 ký tự.
- `ClientMessageId` do client sinh (UUID) và không được tái sử dụng bởi cùng sender. Retry cùng request trả lại message cũ.
- Khi khóa học bị soft-delete, các phòng chat liên quan cũng được soft-delete trong cùng lần `SaveChanges`.

## REST contract

Base path: `/system-module/api/v2/Chat`. Tất cả endpoint yêu cầu Bearer JWT.

| Method | Path | Mục đích |
| --- | --- | --- |
| POST | `/Chat` | Tạo/lấy phòng từ `{ "courseId": 1 }` |
| POST | `/Chat/Pagination` | Danh sách phòng, hỗ trợ `pageNumber`, `pageSize`, `keyword` |
| GET | `/Chat/{id}` | Chi tiết phòng |
| GET | `/Chat/{id}/messages?beforeMessageId=&pageSize=30` | Lịch sử cursor |
| POST | `/Chat/{id}/messages` | Gửi `{ "clientMessageId": "uuid", "content": "..." }` |
| PUT | `/Chat/{id}/read` | Đọc đến `{ "upToMessageId": 123 }` |

Lịch sử dùng cursor loại trừ: trang kế tiếp truyền `nextCursor` của response vào `beforeMessageId`. `records` luôn được trả theo thứ tự cũ đến mới. `pageSize` tối đa 50.

## SignalR contract

Hub endpoint: `/system-module/hubs/chat`. Client truyền JWT bằng cơ chế chuẩn của SignalR; với WebSocket/SSE server chấp nhận query `access_token` chỉ trên các hub path.

Hub không cung cấp method ghi. Client ghi qua REST rồi nhận hai event:

- `ChatMessageReceived`: payload là `ChatMessageVM`, phát cho cả sender và receiver sau khi DB commit.
- `ChatMessagesRead`: payload là `ChatReadReceiptVM`, phát cho cả hai participant sau khi cập nhật DB.

Nên tạo duy nhất một `HubConnection` cho mỗi phiên đăng nhập, đăng ký handler trước `start()`, bật automatic reconnect và tải bù lịch sử qua REST sau reconnect.

## Ngoài phạm vi MVP

Attachment, sửa/xóa message, typing, presence và push notification khi offline chưa thuộc luồng này.
