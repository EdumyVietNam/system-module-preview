# JobController — theo dõi job nền

**Route:** `/system-module/api/v2/Job` · **Nguồn:** `Presentation.SystemManagement.API/Controllers/JobController.cs`, `Presentation.Services/Jobs/JobProgressTracker.cs`. Cần JWT bất kỳ role nào; `jobId` là string do các API upload avatar/tài liệu trả.

| Method / path | Request | Thành công | Lỗi |
|---|---|---|---|
| `GET /Job/TrackingProgress/{jobId}` | Path `jobId` string | 200 `{jobId,type,status,createdAt,completedAt?,error?}` trong `data` | 404 `job_not_found`; 500 `internal_server_error`; 401 nếu chưa đăng nhập |

`status` là **chuỗi** `Pending`, `Processing`, `Completed`, `Failed`; `type` là tên class job, ví dụ `AvatarUploadJob` hoặc `DocumentUploadJob`. `createdAt` và `completedAt` là ISO date-time UTC; `completedAt=null` trước khi hoàn tất; `error` chứa thông báo khi Failed. JSON theo camelCase và envelope `{success,error,data}`. 401 từ middleware có thể không bọc.

Tracker lưu trạng thái trong bộ nhớ tiến trình. Job Completed/Failed bị dọn sau khoảng 2 phút, timer quét mỗi 30 giây; sau restart hoặc sang instance khác ID cũng có thể trả 404. Do đó FE nên poll ngắn trong lúc xử lý, dừng khi Completed/Failed, sau Completed đọc lại tài nguyên tương ứng. 404 không tự chứng minh job thất bại; có thể tracker đã hết hạn. Endpoint không kiểm tra job thuộc user nào, nên `jobId` cần được giữ riêng cho phiên đang thao tác.
