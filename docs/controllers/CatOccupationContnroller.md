# CatOccupationContnroller — Ngành nghề

**Nguồn:** `Presentation.SystemManagement.API/Controllers/CatOccupationContnroller.cs` · **Route gốc:** `/system-module/api/v2/Occupation` · **Cập nhật tài liệu:** 2026-09-27.

## Nghiệp vụ và quyền truy cập

Quản lý ngành nghề. Bản ghi danh mục có `status` số: `-1` Deleted, `0` InActive, `1` Active. DELETE là xóa mềm, chỉ chuyển `status` sang `-1` sau khi kiểm tra tham chiếu; không xóa dữ liệu vật lý. GET tập hợp: Không cần JWT. Các endpoint còn lại: JWT role `Admin` hoặc `Maintainer`. Riêng GET theo ID có thể trả cả bản ghi đã Deleted vì action không lọc trạng thái.

Base URL trên là đường dẫn đầy đủ từ `Program.cs` và `RoutingConfiguration`. JSON dùng camelCase. Response thành công có dạng `{"success":true,"error":"","data":...}` nếu action trả object; `Ok()` không payload trả HTTP 200 body rỗng. Lỗi action trả object/string được bọc thành `{"success":false,"error":"...","data":...}`. Lỗi xác thực 401/403 từ middleware có thể không theo envelope. `Content-Type: application/json` cho POST/PUT. Thông điệp lỗi lấy từ resource localizer theo culture `vi`/`en`; key nêu dưới đây là key trong code, không phải chuỗi luôn trả về.

## Hợp đồng dữ liệu

### `CatOccupationVM` — GET, POST và response

| Field JSON | Kiểu C# / JSON | Ghi chú |
|---|---|---|
| `id` | `integer` | ID bản ghi; path ID ưu tiên ở PUT/DELETE |
| `name` | `string` | Tên hiển thị |
| `description` | `string` | Mô tả |
| `code` | `string` | Mã danh mục; POST kiểm tra trùng mã |
| `createdAt` | `date-time` | Thời điểm tạo; có thể do server ghi |
| `createdBy` | `string` | Người tạo |
| `status` | `number` | -1 Deleted, 0 InActive, 1 Active |
| `parentId` | `integer?` | ID cha, null là node gốc |
| `parent` | `CatOccupationVM?` | Đối tượng cha khi GET tập hợp; có thể null |
| `children` | `array<CatOccupationVM>?` | Danh sách con khi GET tập hợp; có thể null |

POST nhận chính view model này. `id` thường để 0; `createdAt` và `createdBy` có thể được AutoMapper ghi vào entity, trong khi nhánh lưu đồng bộ không tự gán lại thời gian tạo. Gửi `createdAt` ISO UTC hợp lệ hoặc phối hợp backend để server tự gán; không gửi `DateTime.MinValue`. View model không đặt mặc định Active cho `status`: bỏ field này trong POST thường dẫn đến giá trị enum 0 (InActive). FE cần gửi `status:1` khi muốn mục xuất hiện như Active. Không có validation annotation rõ ràng trên view model; ràng buộc DB khác có thể gây 500 nếu payload không hợp lệ.

### `OccupationCreate` — PUT

| Field JSON | Kiểu C# / JSON | Ghi chú |
|---|---|---|
| `id` | `integer, mặc định 0` | ID bản ghi; path ID ưu tiên ở PUT/DELETE |
| `code` | `string?` | Mã danh mục; POST kiểm tra trùng mã |
| `name` | `string?` | Tên hiển thị |
| `description` | `string?` | Mô tả |
| `createdAt` | `ISO 8601 UTC?` | Thời điểm tạo; có thể do server ghi |
| `createdBy` | `string?` | Người tạo |
| `status` | `number (-1/0/1)` | -1 Deleted, 0 InActive, 1 Active |

Nếu kiểu PUT kế thừa `BaseCreateModel`, body có cả `id`, `createdAt`, `createdBy` dù path ID mới là ID tra cứu. Mapper có thể ghi các field này vào entity, trừ các mapping được bỏ qua; frontend nên giữ giá trị gốc khi gửi hoặc xác nhận với backend nếu chỉ muốn sửa một phần. PUT là cập nhật toàn bộ DTO, không phải PATCH.

### Phân trang chung

`PagingRequest`: `{"pageNumber":1,"pageSize":10,"keyword":null,"sortBy":null,"isDescending":false}`. `pageSize` mặc định 10, server ép về 20 khi >20 và về 10 khi <1. Response `data` là `{"pageNumber":1,"totalRecords":0,"records":[]}`, không có `pageSize`/`totalPages`. `pageNumber` trả nguyên giá trị request; số nhỏ hơn 1 không được chuẩn hóa ở phép Skip. `sortBy` và `isDescending` hiện không được áp dụng; server sắp xếp `createdAt` giảm dần, sau đó `id` giảm dần. Chỉ phân trang node gốc; `children` gồm các node con cũng khớp keyword. Tìm thấy con mà cha không khớp thì con không xuất hiện.

## Endpoint

| Method | Path | Quyền | Body | `data` thành công |
|---|---|---|---|---|
| GET | `/system-module/api/v2/Occupation` | Không cần JWT | Không | `CatOccupationVM[]` |
| POST | `/system-module/api/v2/Occupation/Pagination` | JWT role `Admin` hoặc `Maintainer` | `PagingRequest` | `PagingResponse<CatOccupationVM>` |
| GET | `/system-module/api/v2/Occupation/{id}` | JWT role `Admin` hoặc `Maintainer` | Không | `CatOccupationVM` |
| POST | `/system-module/api/v2/Occupation` | JWT role `Admin` hoặc `Maintainer` | `CatOccupationVM` | `CatOccupationVM` (HTTP 200) |
| PUT | `/system-module/api/v2/Occupation/{id}` | JWT role `Admin` hoặc `Maintainer` | `OccupationCreate` | `CatOccupationVM` |
| DELETE | `/system-module/api/v2/Occupation/{id}` | JWT role `Admin` hoặc `Maintainer` | Không | HTTP 200, body rỗng |


### GET tập hợp

Lọc `status != -1` (gồm Active và InActive); thứ tự gốc trước, sau đó `createdAt` tăng dần. Trả mảng rỗng khi không có dữ liệu. Tên action `GetActive` không đảm bảo chỉ trạng thái Active ở các controller lọc `!= Deleted`.

### POST Pagination

Tìm `keyword` không phân biệt dấu tiếng Việt trên `name`. Lọc bản ghi `status != Deleted`; tổng trả về là **số parent sau lọc**. `sortBy` và `isDescending` hiện không được áp dụng; server sắp xếp `createdAt` giảm dần, sau đó `id` giảm dần. Chỉ phân trang node gốc; `children` gồm các node con cũng khớp keyword. Tìm thấy con mà cha không khớp thì con không xuất hiện. Body null: các action có kiểm tra trả 400 `invalid_request`; `[ApiController]` có thể chặn body thiếu trước action.

### GET theo ID

`id` là số nguyên trong path. `200` trả `CatOccupationVM`; `404` với key `occupation_not_found` khi không tìm thấy. Với `id <= 0`, repository có thể ném lỗi và action trả 500 thay vì 404. Bộ lọc trạng thái theo ID: không kiểm tra Deleted.

### POST tạo

Nhận `CatOccupationVM`. Kiểm tra trùng `code` với bản ghi chưa Deleted (so khớp chuẩn hóa tiếng Việt) và trả `400` key `occupation_code_duplicate`; thành công lưu entity và trả 200 cùng bản ghi vừa tạo. Không có kiểm tra bắt buộc cho từng field trong action.

### PUT cập nhật

Tra ID, không tồn tại trả `404` `occupation_not_found`; body null trả `400` `invalid_request` nếu action chạy. Map các field từ `OccupationCreate` vào entity, lưu và trả bản ghi mới. Đa số controller không kiểm tra trùng code khi PUT.

### DELETE

Tra ID, `404` nếu không có (`id <= 0` có thể trả 500 như GET theo ID); tham chiếu đang tồn tại trả `400` `occupation_is_inuse`; nếu qua kiểm tra thì đặt `status=-1` và trả 200 body rỗng. Thao tác này có thể ảnh hưởng hiển thị ở các API tham chiếu đến danh mục.

## Lỗi và lưu ý triển khai

- `400`: request sai/null theo action, code trùng, code thiếu nếu có, hoặc không thể xóa vì tham chiếu.
- `401`: thiếu/không hợp lệ JWT ở endpoint bảo vệ; `403`: JWT không đủ role.
- `404`: ID không tồn tại theo lookup nêu trên.
- `500`: ngoại lệ không dự kiến được action bắt và trả chuỗi localize key `interal_server_error` (chính tả trong code); không suy diễn nguyên nhân chỉ từ status.
- `sortBy`/`isDescending` xuất hiện trong DTO nhưng các action ở controller này chưa áp dụng. Dùng `totalRecords` đúng theo mô tả riêng của Pagination ở trên.

### Cấu trúc cây

GET tập hợp trả **cả node cha lẫn node con** trong mảng ngoài; `parent` và `children` liên kết đối tượng. Serializer bỏ qua chu trình nên một nhánh lồng có thể bị cắt. FE nên dùng `id`/`parentId` để dựng cây ổn định và tránh hiển thị trùng node. GET theo ID chỉ map đối tượng đơn, không dựng đầy đủ cây.

Controller nằm trong file `CatOccupationContnroller.cs` nhưng route là `/Occupation`. POST nhận `parentId` từ `CatOccupationVM` nhưng `OccupationCreate` dùng cho PUT không có field này, nên không đổi được cha qua PUT. Action POST không kiểm tra cha tồn tại, độ sâu hay chu trình; lỗi FK hoặc dữ liệu cây không hợp lệ có thể xuất hiện như 500.
