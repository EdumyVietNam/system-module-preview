# InstructorRequestController — đơn đăng ký giảng viên

**Route:** `/system-module/api/v2/InstructorRequest` · **Nguồn:** controller cùng tên và `Presentation.Services/Services/InstructorRequestService.cs`. Mọi endpoint cần JWT. Người nộp xem/sửa đơn của mình; Admin/Maintainer có quyền xem toàn bộ và sửa đơn đang chờ.

Response object bọc `{success,error,data}` camelCase; 401/403 từ middleware hoặc `Forbid()` có thể không bọc. `status` hệ thống: -1 Deleted, 0 InActive, 1 Active. `requestStatus`: 0 Pending, 1 Approved, 2 Denied. Controller này **không có API phê duyệt/từ chối**.

## Endpoint

| Method / path | Quyền | Input | `data` thành công | Lỗi đáng chú ý |
|---|---|---|---|---|
| `GET /InstructorRequest` | Admin/Maintainer | Không | `InstructorRequestVM[]`; chưa Deleted, mới nhất trước | 500 |
| `POST /InstructorRequest/Pagination` | Admin/Maintainer | `PagingRequest` | `PagingResponse<InstructorRequestPaginationVM>` | 400 body null; 500 |
| `GET /InstructorRequest/{id}` | Owner hoặc Admin/Maintainer | `id` int | `InstructorRequestVM` | 404 thiếu/Deleted; 403 người khác |
| `POST /InstructorRequest` | Mọi user đăng nhập | `InstructorRequestCreate` | `InstructorRequestVM` (200) | 400 open/limit/sai request; 401 thiếu claim |
| `PUT /InstructorRequest/{id}` | Owner hoặc Admin/Maintainer | `InstructorRequestCreate` | `InstructorRequestVM` | 404 thiếu/Deleted; 403 người khác; 400 không còn Pending |
| `GET /InstructorRequest/grouped-by-status` | Admin/Maintainer | Không | `InstructorRequestGroupedVM` | 500 |
| `GET /InstructorRequest/my/grouped-by-status` | Mọi user đăng nhập | Không | `InstructorRequestGroupedVM` | 401 thiếu claim; 500 |

## Payload tạo/cập nhật

`InstructorRequestCreate` kế thừa `BaseCreateModel`: `{id?:number,code?:string,name?:string,description?:string,createdAt?:date-time,createdBy?:string,status?:number,note?:string}`. POST chỉ dùng `code`, `name`, `description`, `note`; `userId`, `createdBy`, `createdAt`, `status=Active`, `requestStatus=Pending` do server gán. `code` tối đa 50 ký tự, `name` tối đa 255; cả hai được trim, nhưng không bắt buộc trong action. `note` chỉ dùng lúc tạo. PUT chỉ cập nhật `code`, `name`, `description` và `updatedAt`; `note` gửi lại bị bỏ qua. ID path là ID tra cứu.

POST từ chối nếu user có đơn chưa Deleted với `requestStatus` 0 hoặc 1 (`request_already_open`), hoặc đã có **3 đơn trong lịch sử kể cả Deleted** (`request_limit_reached`). Đơn Approved cũng chặn đơn mới. PUT chỉ được khi `requestStatus=0`, nếu khác trả 400 `request_not_editable`.

## Schema response

`InstructorRequestVM` có `id`, `code?`, `name?`, `description?`, `userId`, `userFullName?`, `userEmail?`, `userPhoneNumber?`, `userAvatarUrl?`, `userDateOfBirth?`, `userGender?` (0 Other, 1 Male, 2 Female), `userAddress?`, `userProvinceId?`, `userOccupationId?`, `userLevelId?`, `requestStatus`, `note?`, `status`, `createdAt`, `createdBy?`, `updatedAt?`, `sortOrder?`, `isDefault?`.

Pagination trả thêm `user?` trên mỗi record: `{id,fullName?,email?,phoneNumber?,avatarUrl?,dateOfBirth?,gender?,address?,lastLoginAt?,createdAt,updatedAt?,status,provinceId?,province?,occupationId?,occupation?,levelId?,level?,documents[]}`. Mỗi document có `{id,userId,applicationTypeId,applicationType?,fileName?,fileUrl?,uploadedAt,status}`; `applicationType` là danh mục yêu cầu hồ sơ. `province`, `occupation`, `level` là view model danh mục tương ứng. Nếu user đã mất, `user=null` nhưng record vẫn có các field đơn.

`PagingRequest`: `pageNumber` mặc định 1 và được nâng tối thiểu 1 trong service; `pageSize` mặc định 10, tối đa 20. Tìm `keyword` trên code/tên đơn, userId, họ tên/email người nộp, không phân biệt dấu cho các tên. Sắp `createdAt`, `id` giảm dần; `totalRecords` là tổng sau tìm. `sortBy`/`isDescending` không dùng.

Grouped response: `{pending: InstructorRequestVM[], approved: InstructorRequestVM[], denied: InstructorRequestVM[]}`; loại bỏ record Deleted và `requestStatus` ngoài 0–2. Biến thể `my` chỉ lấy `userId` trong JWT.

## Lỗi và FE

400 dùng `invalid_request`, `request_already_open`, `request_limit_reached`, `request_not_editable`; 404 `request_not_found`; lỗi bất ngờ 500 `interal_server_error`. FE nên lấy danh sách `my/grouped-by-status` để hiện tiến trình cho người nộp, dùng endpoint phân trang admin khi cần hồ sơ user và tài liệu, không suy ra trạng thái xét duyệt từ `status` hệ thống.
