# CatOccupationContnroller — Ngành nghề

**Nguồn:** `Presentation.SystemManagement.API/Controllers/CatOccupationContnroller.cs` · **Route gốc:** `/system-module/api/v2/Occupation` · **Cập nhật tài liệu:** 2026-10-19.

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
| `parent` | `CatOccupationVM?` | Summary cha khi GET tập hợp, navigation null; có thể null |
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

GET tập hợp trả **cả node cha lẫn node con** trong mảng ngoài, root (`parentId=null`) trước rồi `createdAt` tăng dần trong từng nhóm. `children` giữ thứ tự đầu vào, chứa cây nhiều cấp và là `null` ở leaf. `parent` là summary độc lập, giữ đủ scalar fields (`id`, `name`, `description`, `code`, `createdAt`, `createdBy`, `status`, `parentId`), với `parent=null` và `children=null`. Graph không có back-reference tuần hoàn và không dựa vào IgnoreCycles để cắt vòng.

Orphan (kể cả cha đã Deleted) vẫn ở mảng ngoài, giữ `parentId`, có `parent=null` và không được nâng thành root. Với self-cycle hoặc cycle nhiều node, response bỏ đúng một cạnh Children trong mỗi cycle: cạnh nối node có ID nhỏ nhất trong cycle với cha của nó. Ghi warning chứa child/parent ID, không sửa database và không mất node. Giữ ParentId nguồn và parent summary nếu cha có trong tập trả. Vì vậy **ParentId nguồn có thể không khớp cạnh Children đã cắt khi dữ liệu có cycle**.

Mapping, phát hiện cycle iterative và dựng quan hệ có complexity kỳ vọng O(n), bộ nhớ O(n); sort vẫn O(n log n). Mảng ngoài kèm subtree có thể tạo O(n²) payload trên chain; serializer vẫn có giới hạn độ sâu. GET theo ID chỉ map đối tượng đơn, không dựng đầy đủ cây.

Pagination tiếp tục trả hai cấp, count/page theo root, keyword lọc trước khi nhóm; con khớp không tự giữ cha không khớp. Children lấy từ lookup tạo một lần sau lọc, không có back-reference; root không con có `children=[]`, VM con có navigation null. Giữ thứ tự root `createdAt DESC, id DESC`.

Controller nằm trong file `CatOccupationContnroller.cs` nhưng route là `/Occupation`. POST nhận `parentId` từ `CatOccupationVM` nhưng `OccupationCreate` dùng cho PUT không có field này, nên không đổi được cha qua PUT. Action POST không kiểm tra cha tồn tại, độ sâu hay chu trình; lỗi FK hoặc dữ liệu cây không hợp lệ có thể xuất hiện như 500.

## POST /Occupation/Seed

Đường dẫn: `/system-module/api/v2/Occupation/Seed`. Không nhận body. Action có policy AdminOrMaintainer, giống CatProvinceController.Seed. Đọc file cố định tại ContentRootPath/Data/Seeds; kiểm tra file tồn tại trước khi mở.

Đọc dictionary trong occupation.json; key tiếng Anh là Code, value tiếng Việt là Name. Đồng bộ mục gốc Active, isDefault false; sortOrder tăng từng 10 theo key sắp Ordinal.

Upsert theo mã chính xác bằng StringComparer.Ordinal: không chuẩn hóa, không trim, không đổi hoa/thường. Ví dụ MASTER và master là hai mã khác nhau. Tên giữ nguyên nội dung file. Lấy cả bản ghi Deleted có code khác null/rỗng; mã tồn tại được cập nhật theo file, có thể phục hồi Deleted. Giữ ID, CreatedAt, CreatedBy và Description; không thay đổi các mục ngoài file. Mục mới có CreatedBy là system:occupation-seed.

DTO với JsonPropertyName và các helper DeserializeSeedFileAsync, ValidateSeedData, CreateSeedEntity, ApplySeedValues được đặt riêng trong controller, theo cấu trúc Province. Kiểm tra danh sách không rỗng, code/name bắt buộc, giới hạn 50/255 ký tự, mã trùng chính xác và trường seed hợp lệ; SubjectCategory tối đa 2 cấp.

Một transaction bao trọn thao tác; khi lỗi gọi RollbackAsync(CancellationToken.None), log riêng nếu rollback lỗi, rồi trả 500 theo catch ngoài như Province. Hủy request cũng đi qua xử lý lỗi này. Dữ liệu không đổi được đếm Unchanged và không ghi timestamp cập nhật.

Response data gồm inserted, updated, unchanged, total. Giữ envelope hiện có.

File thiếu/lỗi đọc/lỗi DB hoặc hủy request trả 500 interal_server_error đã localize. JSON sai hoặc validation thất bại trả 400 với Message và Errors tiếng Việt theo mẫu Province. Không tự seed khi khởi động.
