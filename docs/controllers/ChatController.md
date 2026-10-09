# ChatController — hội thoại khóa học

**Route:** `/system-module/api/v2/Chat` · **Nguồn:** `Presentation.SystemManagement.API/Controllers/ChatController.cs`, `Presentation.Services/Services/ChatService.cs`. Tất cả endpoint cần JWT; danh tính lấy từ claim `NameIdentifier`.

## Quy ước

JSON camelCase. Kết quả action có object được bọc `{ "success": true, "error": "", "data": ... }`; lỗi action trả string được bọc `{ "success": false, "error": "...", "data": "..." }`. 401/403 do middleware có thể không có envelope. `ChatService` từ chối user không Active bằng 403 `user_inactive`. Thời gian trong response là ISO date-time UTC.

## Endpoint và payload

| Method / path | Body hoặc query | `data` thành công | Nghiệp vụ |
|---|---|---|---|
| `POST /Chat` | `{ "courseId": 123 }` | `ChatConversationVM` (200) | Học viên ghi danh Active tạo hoặc lấy hội thoại với người tạo khóa học. Khóa học và giảng viên phải Active; chính giảng viên không tự tạo phòng với mình. Nếu phòng cũ InActive thì kích hoạt lại. |
| `POST /Chat/Pagination` | `PagingRequest` | `ChatConversationPagingVM` (200) | Chỉ phòng của user; `pageNumber` tối thiểu 1, `pageSize` kẹp 1–20, `keyword` chuyển xuống repository. |
| `GET /Chat/{id}` | `id` integer | `ChatConversationVM` (200) | Chỉ thành viên hội thoại được xem. |
| `GET /Chat/{id}/messages` | `beforeMessageId` long?; `pageSize` mặc định 30 | `ChatMessageCursorVM` (200) | Trang tin cũ hơn cursor; `pageSize` kẹp 1–50. `records` được trả theo thứ tự cũ → mới. |
| `POST /Chat/{id}/messages` | `{ "clientMessageId": "GUID", "content": "..." }` | `ChatMessageVM` (201 nếu mới, 200 nếu retry) | Gửi text; cùng `clientMessageId` của cùng người gửi và cùng phòng trả lại tin cũ, không tạo trùng. |
| `PUT /Chat/{id}/read` | `{ "upToMessageId": 456 }` | `ChatReadReceiptVM` (200) | Đánh dấu tin từ đối phương đến mốc ID, trả số tin thực sự được cập nhật. |

`PagingRequest` có `pageNumber` mặc định 1, `pageSize` mặc định 10 và tối đa 20, `keyword`, `sortBy`, `isDescending`; hai field sort hiện không được dùng ở chat. Pagination chỉ lấy phòng Active, tìm keyword theo tên khóa học hoặc tên một trong hai thành viên bằng so khớp chữ thường (không chuẩn hóa dấu), sắp `createdAt` rồi `id` giảm dần. `beforeMessageId` bỏ trống khi lấy trang mới nhất; `nextCursor` chỉ có khi `hasMore=true`, dùng làm `beforeMessageId` của request tiếp. Không dùng `pageNumber` cho lịch sử tin.

## Schema response

| DTO | Field JSON |
|---|---|
| `ChatConversationVM` | `id: number`, `courseId: number`, `courseTitle: string`, `otherParticipant: {id, fullName, avatarUrl?}`, `lastMessageAt?: date-time`, `lastMessageSnippet?: string`, `unreadCount: number`, `createdAt: date-time` |
| `ChatConversationPagingVM` | `pageNumber`, `pageSize`, `totalRecords`, `records: ChatConversationVM[]` |
| `ChatMessageVM` | `id: number`, `clientMessageId: GUID`, `conversationId: number`, `senderId: string`, `content: string`, `isRead: boolean`, `readAt?: date-time`, `createdAt: date-time`, `updatedAt?: date-time` |
| `ChatMessageCursorVM` | `records: ChatMessageVM[]`, `nextCursor: number?`, `hasMore: boolean` |
| `ChatReadReceiptVM` | `conversationId`, `readerId`, `upToMessageId`, `readAt`, `updatedCount` |

`clientMessageId` phải là GUID khác rỗng; `content` dài 1–4000 ký tự sau trim. Cùng GUID dùng ở phòng khác trả 409. Mốc `upToMessageId` phải tồn tại trong phòng. `[ApiController]` trả 400 cho lỗi annotation (`courseId >= 1`, content bắt buộc và tối đa 4000, read ID >= 1); service cũng kiểm tra nghiệp vụ.

Khi gửi tin mới, HTTP 201 dùng `CreatedAtAction(GetById)` nên header `Location` trỏ tới **phòng chat**, không phải URL riêng của tin nhắn. FE lấy tin mới từ `data.id` trong body.

## Lỗi theo nghiệp vụ

| HTTP | Điều kiện / localizer key |
|---|---|
| 400 | `invalid_request`: payload gửi sai, cursor <= 0, GUID rỗng, content trắng/quá dài; `invalid_participant`: giảng viên tự chat hoặc creator không Active. |
| 403 | `user_inactive`; `enrollment_required` khi học viên chưa ghi danh Active. |
| 404 | `course_not_found`; `conversation_not_found` khi phòng không tồn tại/không thuộc user/không khả dụng; `message_not_found` khi read ID sai. |
| 409 | `duplicate_client_message` khi GUID đã dùng ở phòng khác. |
| 500 | `internal_server_error` cho lỗi bất ngờ. |

## Realtime và tích hợp FE

Hub `/system-module/hubs/chat`; sự kiện `ChatMessageReceived` mang `ChatMessageVM`, `ChatMessagesRead` mang `ChatReadReceiptVM`. SignalR gửi đến hai thành viên sau khi DB lưu; lỗi phát realtime được log nhưng HTTP vẫn thành công. FE nên deduplicate bằng `id`/`clientMessageId`, cập nhật unread theo mốc đọc và đồng bộ lại bằng REST khi reconnect.

## Inbox additions

`GET /Chat/unread-count` returns `{ unreadCount }` across active participant rooms. Conversation VM includes `canSendMessage` and nullable `sendDisabledReason` (`course_inactive`, `instructor_changed`, `participant_inactive`, `enrollment_inactive`). Both participants retain history/read access after enrollment revocation; new sends return 403 `chat_send_disabled`.

Messages accept mutually exclusive `beforeMessageId` and `afterMessageId`; forward cursor 0 starts from the beginning. `nextCursor` continues in the requested direction. Same sender UUID with changed content or another room returns 409. Room ordering is last activity descending then ID.

Both roles create recipient notifications with `/messages/{id}` links in the message transaction. PostgreSQL sends acquire a per-room transaction advisory lock to preserve last activity order. The hub closes when JWT authentication expires so reconnect obtains a current token.
