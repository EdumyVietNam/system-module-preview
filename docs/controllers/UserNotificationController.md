# UserNotificationController — hộp thông báo cá nhân

**Route:** `/system-module/api/v2/UserNotification` · **Nguồn:** controller cùng tên và `Presentation.Services/Services/UserNotificationService.cs`. Tất cả endpoint cần JWT; userId lấy từ claim `NameIdentifier`, không nhận từ client. Object response bọc `{success,error,data}` camelCase; lỗi 401 từ middleware có thể không bọc.

## Endpoint

| Method / path | Request | `data` thành công | Lỗi |
|---|---|---|---|
| `POST /UserNotification/Pagination` | `PagingRequest` JSON | `PagingResponse<UserNotificationVM>` | 400 `invalid_request`; 401 thiếu claim; 500 `interal_server_error` |
| `GET /UserNotification/{notificationId}` | Path `notificationId` int | `UserNotificationVM` | 404 `notification_not_found`; 401/500 |
| `PUT /UserNotification/read` | `{ "notificationIds": [1,2] }` | `true` | 400 `empty_notification_ids`; 401/500 |

## DTO và hành vi

`PagingRequest`: `{pageNumber:1,pageSize:10,keyword:null,sortBy:null,isDescending:false}`. `pageSize` mặc định 10, tối đa 20, dưới 1 đổi thành 10. Service hiện **không dùng** `keyword`, `sortBy`, `isDescending`; truy vấn theo user hiện tại, sắp `createdAt` giảm dần rồi `notificationId` giảm dần. `pageNumber` không chuẩn hóa tại service; FE gửi >=1. `PagingResponse` gồm `pageNumber`, `totalRecords`, `records`; không có `pageSize`/`totalPages`. Không lọc theo IsRead/status.

`UserNotificationVM`: `{notificationId:number,userId:string,title:string,content:string,actionUrl?:string,entityType?:string,entityId?:number,typeCode:string,typeName:string,icon?:string,color?:string,isRead:boolean,readAt?:date-time,createdAt:date-time}`. Các trường tiêu đề/nội dung/lệnh điều hướng lấy từ notification gốc; icon/màu/mã loại lấy từ `NotificationType`. `GET` chỉ tìm cặp `(userId, notificationId)`, nên ID của người khác trả 404.

`PUT /read` yêu cầu mảng không rỗng. Service loại ID <=0, loại trùng, chỉ đổi các thông báo chưa đọc thuộc user hiện tại, gán `readAt=UTC now`; ID lạ, đã đọc hoặc mảng toàn ID âm vẫn trả `true`. FE có thể cập nhật local state rồi đối soát lại danh sách. Không có endpoint đánh dấu chưa đọc/xóa thông báo ở controller này.

Thông báo realtime đến từ hub `/system-module/hubs/notification`, sự kiện `NotificationReceived`; payload realtime dùng `id`, còn list REST dùng `notificationId`, nên cần map đúng khi deduplicate.
