# CatCourseTypeController — Loại khóa học

**Nguồn:** `Presentation.SystemManagement.API/Controllers/CatCourseTypeController.cs` · **Route gốc:** `/system-module/api/v2/CatCourseType` · **Cập nhật tài liệu:** 2026-09-27.

## Nghiệp vụ và quyền truy cập

Quản lý loại khóa học. Bản ghi danh mục có `status` số: `-1` Deleted, `0` InActive, `1` Active. DELETE là xóa mềm, chỉ chuyển `status` sang `-1` sau khi kiểm tra tham chiếu; không xóa dữ liệu vật lý. GET tập hợp: Không cần JWT. Các endpoint còn lại: JWT role `Admin` hoặc `Maintainer`. Riêng GET theo ID có thể trả cả bản ghi đã Deleted vì action không lọc trạng thái.

Base URL trên là đường dẫn đầy đủ từ `Program.cs` và `RoutingConfiguration`. JSON dùng camelCase. Response thành công có dạng `{"success":true,"error":"","data":...}` nếu action trả object; `Ok()` không payload trả HTTP 200 body rỗng. Lỗi action trả object/string được bọc thành `{"success":false,"error":"...","data":...}`. Lỗi xác thực 401/403 từ middleware có thể không theo envelope. `Content-Type: application/json` cho POST/PUT. Thông điệp lỗi lấy từ resource localizer theo culture `vi`/`en`; key nêu dưới đây là key trong code, không phải chuỗi luôn trả về.

## Hợp đồng dữ liệu

### `CatCourseTypeVM` — GET, POST và response

| Field JSON | Kiểu C# / JSON | Ghi chú |
|---|---|---|
| `id` | `integer` | ID bản ghi; path ID ưu tiên ở PUT/DELETE |
| `code` | `string` | Mã danh mục; POST kiểm tra trùng mã |
| `name` | `string` | Tên hiển thị |
| `description` | `string?` | Mô tả |
| `status` | `number` | -1 Deleted, 0 InActive, 1 Active |
| `createdAt` | `date-time` | Thời điểm tạo; có thể do server ghi |

POST nhận chính view model này. `id` thường để 0; `createdAt` có thể được AutoMapper ghi vào entity và nhánh lưu đồng bộ không tự gán lại thời gian tạo. Gửi ISO UTC hợp lệ hoặc phối hợp backend để server tự gán; không gửi `DateTime.MinValue`. View model không đặt mặc định Active cho `status`: bỏ field này trong POST thường dẫn đến giá trị enum 0 (InActive). FE cần gửi `status:1` khi muốn mục xuất hiện như Active. Không có validation annotation rõ ràng trên view model; ràng buộc DB khác có thể gây 500 nếu payload không hợp lệ.

### `CourseTypeCreate` — PUT

| Field JSON | Kiểu C# / JSON | Ghi chú |
|---|---|---|
| `id` | `integer, mặc định 0` | ID bản ghi; path ID ưu tiên ở PUT/DELETE |
| `code` | `string?` | Mã danh mục; POST kiểm tra trùng mã |
| `name` | `string?` | Tên hiển thị |
| `description` | `string?` | Mô tả |
| `createdAt` | `ISO 8601 UTC?` | Thời điểm tạo; có thể do server ghi |
| `createdBy` | `string?` | Người tạo |
| `status` | `number (-1/0/1)` | -1 Deleted, 0 InActive, 1 Active |

PUT nhận `CourseTypeCreate` nhưng action chỉ đọc `code`, `name`, `description`, `status`. `id`, `createdAt`, `createdBy` trong body không được sử dụng; path ID chọn entity.

### Phân trang chung

`PagingRequest`: `{"pageNumber":1,"pageSize":10,"keyword":null,"sortBy":null,"isDescending":false}`. `pageSize` mặc định 10, server ép về 20 khi >20 và về 10 khi <1. Response `data` là `{"pageNumber":1,"totalRecords":0,"records":[]}`, không có `pageSize`/`totalPages`. `pageNumber` trả nguyên giá trị request; số nhỏ hơn 1 không được chuẩn hóa ở phép Skip. `sortBy` và `isDescending` hiện không được áp dụng; server sắp xếp `createdAt` giảm dần, sau đó `id` giảm dần.

## Endpoint

| Method | Path | Quyền | Body | `data` thành công |
|---|---|---|---|---|
| GET | `/system-module/api/v2/CatCourseType` | Không cần JWT | Không | `CatCourseTypeVM[]` |
| POST | `/system-module/api/v2/CatCourseType/Pagination` | JWT role `Admin` hoặc `Maintainer` | `PagingRequest` | `PagingResponse<CatCourseTypeVM>` |
| GET | `/system-module/api/v2/CatCourseType/{id}` | JWT role `Admin` hoặc `Maintainer` | Không | `CatCourseTypeVM` |
| POST | `/system-module/api/v2/CatCourseType` | JWT role `Admin` hoặc `Maintainer` | `CatCourseTypeVM` | `CatCourseTypeVM` (HTTP 200) |
| PUT | `/system-module/api/v2/CatCourseType/{id}` | JWT role `Admin` hoặc `Maintainer` | `CourseTypeCreate` | `CatCourseTypeVM` |
| DELETE | `/system-module/api/v2/CatCourseType/{id}` | JWT role `Admin` hoặc `Maintainer` | Không | HTTP 200, body rỗng |


### GET tập hợp

Lọc `status != -1` (gồm Active và InActive); thứ tự không cam kết thứ tự. Trả mảng rỗng khi không có dữ liệu. Tên action `GetActive` không đảm bảo chỉ trạng thái Active ở các controller lọc `!= Deleted`.

### POST Pagination

Tìm `keyword` không phân biệt dấu tiếng Việt trên `name`. Lọc bản ghi `status != Deleted`; tổng trả về là **tổng sau lọc keyword**. `sortBy` và `isDescending` hiện không được áp dụng; server sắp xếp `createdAt` giảm dần, sau đó `id` giảm dần. Body null: các action có kiểm tra trả 400 `invalid_request`; `[ApiController]` có thể chặn body thiếu trước action.

### GET theo ID

`id` là số nguyên trong path. `200` trả `CatCourseTypeVM`; `404` với key `course_type_not_found` khi không tìm thấy. Với `id <= 0`, repository có thể ném lỗi và action trả 500 thay vì 404. Bộ lọc trạng thái theo ID: không kiểm tra Deleted.

### POST tạo

Nhận `CatCourseTypeVM`. Kiểm tra trùng `code` với bản ghi chưa Deleted (so khớp chuẩn hóa tiếng Việt) và trả `400` key `course_type_code_duplicate`; thành công lưu entity và trả 200 cùng bản ghi vừa tạo. Không có kiểm tra bắt buộc cho từng field trong action.

### PUT cập nhật

Tra ID, không tồn tại trả `404` `course_type_not_found`; body null trả `400` `invalid_request` nếu action chạy. Gán `code`, `name`, `description` sau trim và `status`, cập nhật `updatedAt`, lưu và trả bản ghi mới. Không kiểm tra trùng code khi PUT.

### DELETE

Tra ID, `404` nếu không có (`id <= 0` có thể trả 500 như GET theo ID); tham chiếu đang tồn tại trả `400` `course_type_is_inuse`; nếu qua kiểm tra thì đặt `status=-1` và trả 200 body rỗng. Thao tác này có thể ảnh hưởng hiển thị ở các API tham chiếu đến danh mục.

## Lỗi và lưu ý triển khai

- `400`: request sai/null theo action, code trùng, code thiếu nếu có, hoặc không thể xóa vì tham chiếu.
- `401`: thiếu/không hợp lệ JWT ở endpoint bảo vệ; `403`: JWT không đủ role.
- `404`: ID không tồn tại theo lookup nêu trên.
- `500`: ngoại lệ không dự kiến được action bắt và trả chuỗi localize key `interal_server_error` (chính tả trong code); không suy diễn nguyên nhân chỉ từ status.
- `sortBy`/`isDescending` xuất hiện trong DTO nhưng các action ở controller này chưa áp dụng. Dùng `totalRecords` đúng theo mô tả riêng của Pagination ở trên.

PUT gán trực tiếp các trường `code`, `name`, `description` sau `Trim()`, `status` và `updatedAt`; không kiểm tra mã trùng ở nhánh này.

