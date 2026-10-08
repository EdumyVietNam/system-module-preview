# CatLevelController — Trình độ học vấn

**Nguồn:** `Presentation.SystemManagement.API/Controllers/CatLevelController.cs` · **Route gốc:** `/system-module/api/v2/CatLevel` · **Cập nhật tài liệu:** 2026-09-27.

## Nghiệp vụ và quyền truy cập

Quản lý trình độ học vấn. Bản ghi danh mục có `status` số: `-1` Deleted, `0` InActive, `1` Active. DELETE là xóa mềm, chỉ chuyển `status` sang `-1` sau khi kiểm tra tham chiếu; không xóa dữ liệu vật lý. GET tập hợp: Không cần JWT. Các endpoint còn lại: JWT role `Admin` hoặc `Maintainer`. GET theo ID trả 404 nếu bản ghi đã Deleted.

Base URL trên là đường dẫn đầy đủ từ `Program.cs` và `RoutingConfiguration`. JSON dùng camelCase. Response thành công có dạng `{"success":true,"error":"","data":...}` nếu action trả object; `Ok()` không payload trả HTTP 200 body rỗng. Lỗi action trả object/string được bọc thành `{"success":false,"error":"...","data":...}`. Lỗi xác thực 401/403 từ middleware có thể không theo envelope. `Content-Type: application/json` cho POST/PUT. Thông điệp lỗi lấy từ resource localizer theo culture `vi`/`en`; key nêu dưới đây là key trong code, không phải chuỗi luôn trả về.

## Hợp đồng dữ liệu

### `CatLevelVM` — GET, POST và response

| Field JSON | Kiểu C# / JSON | Ghi chú |
|---|---|---|
| `id` | `integer` | ID bản ghi; path ID ưu tiên ở PUT/DELETE |
| `code` | `string` | Mã danh mục; POST kiểm tra trùng mã |
| `name` | `string` | Tên hiển thị |
| `description` | `string?` | Mô tả |
| `isDefault` | `boolean` | Có phải lựa chọn mặc định |
| `sortOrder` | `integer` | Thứ tự hiển thị |
| `status` | `number` | -1 Deleted, 0 InActive, 1 Active |
| `createdAt` | `date-time` | Thời điểm tạo; có thể do server ghi |

POST nhận chính view model này; `id` và `createdAt` có trong view model nhưng frontend nên để server/DB quyết định. View model mặc định `status=1` khi bỏ qua field này. Controller còn kiểm tra `code` không trắng và trùng mã; ràng buộc DB khác có thể gây 500 nếu payload không hợp lệ.

### `LevelCreate` — PUT

| Field JSON | Kiểu C# / JSON | Ghi chú |
|---|---|---|
| `id` | `integer, mặc định 0` | ID bản ghi; path ID ưu tiên ở PUT/DELETE |
| `code` | `string?` | Mã danh mục; POST kiểm tra trùng mã |
| `name` | `string?` | Tên hiển thị |
| `description` | `string?` | Mô tả |
| `createdAt` | `ISO 8601 UTC?` | Thời điểm tạo; có thể do server ghi |
| `createdBy` | `string?` | Người tạo |
| `status` | `number (-1/0/1)` | -1 Deleted, 0 InActive, 1 Active |
| `isDefault` | `boolean` | Có phải lựa chọn mặc định |
| `sortOrder` | `integer` | Thứ tự hiển thị |

`LevelCreate` kế thừa `BaseCreateModel`, nhưng AutoMapper của Level bỏ qua `id`, `createdAt`, `createdBy` khi ghi entity. Path ID chọn bản ghi; các field nội dung và `status` lấy từ body. PUT là cập nhật toàn bộ DTO, không phải PATCH.

### Phân trang chung

`PagingRequest`: `{"pageNumber":1,"pageSize":10,"keyword":null,"sortBy":null,"isDescending":false}`. `pageSize` mặc định 10, server ép về 20 khi >20 và về 10 khi <1. Response `data` là `{"pageNumber":1,"totalRecords":0,"records":[]}`, không có `pageSize`/`totalPages`. `pageNumber` được chuẩn hóa tối thiểu 1. `sortBy` và `isDescending` hiện không được áp dụng; server sắp xếp `createdAt` giảm dần, sau đó `id` giảm dần.

## Endpoint

| Method | Path | Quyền | Body | `data` thành công |
|---|---|---|---|---|
| GET | `/system-module/api/v2/CatLevel` | Không cần JWT | Không | `CatLevelVM[]` |
| POST | `/system-module/api/v2/CatLevel/Pagination` | JWT role `Admin` hoặc `Maintainer` | `PagingRequest` | `PagingResponse<CatLevelVM>` |
| GET | `/system-module/api/v2/CatLevel/{id}` | JWT role `Admin` hoặc `Maintainer` | Không | `CatLevelVM` |
| POST | `/system-module/api/v2/CatLevel` | JWT role `Admin` hoặc `Maintainer` | `CatLevelVM` | `CatLevelVM` (HTTP 200) |
| PUT | `/system-module/api/v2/CatLevel/{id}` | JWT role `Admin` hoặc `Maintainer` | `LevelCreate` | `CatLevelVM` |
| DELETE | `/system-module/api/v2/CatLevel/{id}` | JWT role `Admin` hoặc `Maintainer` | Không | HTTP 200, body rỗng |


### GET tập hợp

Lọc `status != -1` (gồm Active và InActive); thứ tự `sortOrder` tăng dần, rồi `name`. Trả mảng rỗng khi không có dữ liệu. Tên action `GetActive` không đảm bảo chỉ trạng thái Active ở các controller lọc `!= Deleted`.

### POST Pagination

Tìm `keyword` không phân biệt dấu tiếng Việt trên `name/code`. Lọc bản ghi `status != Deleted`; tổng trả về là **tổng sau lọc keyword**. `sortBy` và `isDescending` hiện không được áp dụng; server sắp xếp `createdAt` giảm dần, sau đó `id` giảm dần. Body null: các action có kiểm tra trả 400 `invalid_request`; `[ApiController]` có thể chặn body thiếu trước action.

### GET theo ID

`id` là số nguyên trong path. `200` trả `CatLevelVM`; `404` với key `level_not_found` khi không tìm thấy. Với `id <= 0`, repository có thể ném lỗi và action trả 500 thay vì 404. Bộ lọc trạng thái theo ID: có kiểm tra Deleted.

### POST tạo

Nhận `CatLevelVM`. Kiểm tra trùng `code` với bản ghi chưa Deleted (so khớp chuẩn hóa tiếng Việt) và trả `400` key `level_code_duplicate`; thành công lưu entity và trả 200 cùng bản ghi vừa tạo. Ngoài ra `code` rỗng trả 400 `level_code_required`.

### PUT cập nhật

Tra ID, không tồn tại trả `404` `level_not_found`; body null trả `400` `invalid_request` nếu action chạy. Map các field từ `LevelCreate` vào entity, lưu và trả bản ghi mới. Kiểm tra code bắt buộc và trùng như ở POST.

### DELETE

Tra ID, `404` nếu không có (`id <= 0` có thể trả 500 như GET theo ID); tham chiếu đang tồn tại trả `400` `level_is_inuse`; nếu qua kiểm tra thì đặt `status=-1` và trả 200 body rỗng. Thao tác này có thể ảnh hưởng hiển thị ở các API tham chiếu đến danh mục.

## Lỗi và lưu ý triển khai

- `400`: request sai/null theo action, code trùng, code thiếu nếu có, hoặc không thể xóa vì tham chiếu.
- `401`: thiếu/không hợp lệ JWT ở endpoint bảo vệ; `403`: JWT không đủ role.
- `404`: ID không tồn tại theo lookup nêu trên.
- `500`: ngoại lệ không dự kiến được action bắt và trả chuỗi localize key `interal_server_error` (chính tả trong code); không suy diễn nguyên nhân chỉ từ status.
- `sortBy`/`isDescending` xuất hiện trong DTO nhưng các action ở controller này chưa áp dụng. Dùng `totalRecords` đúng theo mô tả riêng của Pagination ở trên.

POST và PUT bắt buộc `code` không trắng; PUT kiểm tra trùng mã trừ chính ID, và GET theo ID/PUT/DELETE trả 404 nếu bản ghi đã Deleted.

## POST /CatLevel/Seed

Đường dẫn: `/system-module/api/v2/CatLevel/Seed`. Không nhận body. Action có policy AdminOrMaintainer, giống CatProvinceController.Seed. Đọc file cố định tại ContentRootPath/Data/Seeds; kiểm tra file tồn tại trước khi mở.

Đọc mảng trong cat_level.json; đồng bộ name, status, isDefault, sortOrder.

Upsert theo mã chính xác bằng StringComparer.Ordinal: không chuẩn hóa, không trim, không đổi hoa/thường. Ví dụ MASTER và master là hai mã khác nhau. Tên giữ nguyên nội dung file. Lấy cả bản ghi Deleted có code khác null/rỗng; mã tồn tại được cập nhật theo file, có thể phục hồi Deleted. Giữ ID, CreatedAt, CreatedBy và Description; không thay đổi các mục ngoài file. Mục mới có CreatedBy là system:level-seed.

DTO với JsonPropertyName và các helper DeserializeSeedFileAsync, ValidateSeedData, CreateSeedEntity, ApplySeedValues được đặt riêng trong controller, theo cấu trúc Province. Kiểm tra danh sách không rỗng, code/name bắt buộc, giới hạn 50/255 ký tự, mã trùng chính xác và trường seed hợp lệ; SubjectCategory tối đa 2 cấp.

Một transaction bao trọn thao tác; khi lỗi gọi RollbackAsync(CancellationToken.None), log riêng nếu rollback lỗi, rồi trả 500 theo catch ngoài như Province. Hủy request cũng đi qua xử lý lỗi này. Dữ liệu không đổi được đếm Unchanged và không ghi timestamp cập nhật.

Response data gồm inserted, updated, unchanged, total. Giữ envelope hiện có.

File thiếu/lỗi đọc/lỗi DB hoặc hủy request trả 500 interal_server_error đã localize. JSON sai hoặc validation thất bại trả 400 với Message và Errors tiếng Việt theo mẫu Province. Không tự seed khi khởi động.
