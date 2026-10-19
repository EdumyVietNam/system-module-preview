# CatProvinceController — Tỉnh/thành và phường/xã

**Nguồn:** `Presentation.SystemManagement.API/Controllers/CatProvinceController.cs` · **Route gốc:** `/system-module/api/v2/CatProvince` · **Cập nhật tài liệu:** 2026-10-19.

## Nghiệp vụ và quyền truy cập

Quản lý tỉnh/thành và phường/xã. Bản ghi danh mục có `status` số: `-1` Deleted, `0` InActive, `1` Active. DELETE là xóa mềm, chỉ chuyển `status` sang `-1` sau khi kiểm tra tham chiếu; không xóa dữ liệu vật lý. GET tập hợp: Không cần JWT. Các endpoint còn lại: JWT role `Admin` hoặc `Maintainer`. Riêng GET theo ID có thể trả cả bản ghi đã Deleted vì action không lọc trạng thái.

Base URL trên là đường dẫn đầy đủ từ `Program.cs` và `RoutingConfiguration`. JSON dùng camelCase. Response thành công có dạng `{"success":true,"error":"","data":...}` nếu action trả object; `Ok()` không payload trả HTTP 200 body rỗng. Lỗi action trả object/string được bọc thành `{"success":false,"error":"...","data":...}`. Lỗi xác thực 401/403 từ middleware có thể không theo envelope. `Content-Type: application/json` cho POST/PUT. Thông điệp lỗi lấy từ resource localizer theo culture `vi`/`en`; key nêu dưới đây là key trong code, không phải chuỗi luôn trả về.

## Hợp đồng dữ liệu

### `CatProvinceVM` — GET, POST và response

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
| `parent` | `CatProvinceVM?` | Summary cha khi GET tập hợp, navigation null; có thể null |
| `children` | `array<CatProvinceVM>?` | Danh sách con khi GET tập hợp; có thể null |

POST nhận chính view model này. `id` thường để 0; `createdAt` và `createdBy` có thể được AutoMapper ghi vào entity, trong khi nhánh lưu đồng bộ không tự gán lại thời gian tạo. Gửi `createdAt` ISO UTC hợp lệ hoặc phối hợp backend để server tự gán; không gửi `DateTime.MinValue`. View model không đặt mặc định Active cho `status`: bỏ field này trong POST thường dẫn đến giá trị enum 0 (InActive). FE cần gửi `status:1` khi muốn mục xuất hiện như Active. Không có validation annotation rõ ràng trên view model; ràng buộc DB khác có thể gây 500 nếu payload không hợp lệ.

### `CatProvinceVM` — PUT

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
| `parent` | `CatProvinceVM?` | Đối tượng cha khi GET tập hợp; có thể null |
| `children` | `array<CatProvinceVM>?` | Danh sách con khi GET tập hợp; có thể null |

PUT nhận `CatProvinceVM` gồm cả `id`, `createdAt`, `createdBy`; path ID chỉ dùng để tra entity. Mapper bỏ qua `parent`/`children` nhưng có thể ghi các field scalar, kể cả `id`, vào entity. FE nên gửi `id` trùng path và giữ nguyên metadata. PUT không phải PATCH.

### Phân trang chung

`PagingRequest`: `{"pageNumber":1,"pageSize":10,"keyword":null,"sortBy":null,"isDescending":false}`. `pageSize` mặc định 10, server ép về 20 khi >20 và về 10 khi <1. Response `data` là `{"pageNumber":1,"totalRecords":0,"records":[]}`, không có `pageSize`/`totalPages`. `pageNumber` trả nguyên giá trị request; số nhỏ hơn 1 không được chuẩn hóa ở phép Skip. `sortBy` và `isDescending` hiện không được áp dụng; server sắp xếp `createdAt` giảm dần, sau đó `id` giảm dần. Chỉ phân trang node gốc; `children` gồm các node con cũng khớp keyword. Tìm thấy con mà cha không khớp thì con không xuất hiện.

## Endpoint

| Method | Path | Quyền | Body | `data` thành công |
|---|---|---|---|---|
| GET | `/system-module/api/v2/CatProvince` | Không cần JWT | Không | `CatProvinceVM[]` |
| POST | `/system-module/api/v2/CatProvince/Pagination` | JWT role `Admin` hoặc `Maintainer` | `PagingRequest` | `PagingResponse<CatProvinceVM>` |
| GET | `/system-module/api/v2/CatProvince/{id}` | JWT role `Admin` hoặc `Maintainer` | Không | `CatProvinceVM` |
| POST | `/system-module/api/v2/CatProvince` | JWT role `Admin` hoặc `Maintainer` | `CatProvinceVM` | `CatProvinceVM` (HTTP 200) |
| PUT | `/system-module/api/v2/CatProvince/{id}` | JWT role `Admin` hoặc `Maintainer` | `CatProvinceVM` | `CatProvinceVM` |
| DELETE | `/system-module/api/v2/CatProvince/{id}` | JWT role `Admin` hoặc `Maintainer` | Không | HTTP 200, body rỗng |
| POST | `/system-module/api/v2/CatProvince/Seed` | JWT role `Admin` hoặc `Maintainer` | Không | Thống kê upsert tỉnh/phường |

### GET tập hợp

Lọc `status != -1` (gồm Active và InActive); thứ tự gốc trước, sau đó `createdAt` tăng dần. Trả mảng rỗng khi không có dữ liệu. Tên action `GetActive` không đảm bảo chỉ trạng thái Active ở các controller lọc `!= Deleted`.

### POST Pagination

Tìm `keyword` không phân biệt dấu tiếng Việt trên `name`. Lọc bản ghi `status != Deleted`; tổng trả về là **số parent sau lọc**. `sortBy` và `isDescending` hiện không được áp dụng; server sắp xếp `createdAt` giảm dần, sau đó `id` giảm dần. Chỉ phân trang node gốc; `children` gồm các node con cũng khớp keyword. Tìm thấy con mà cha không khớp thì con không xuất hiện. Body null: các action có kiểm tra trả 400 `invalid_request`; `[ApiController]` có thể chặn body thiếu trước action.

### GET theo ID

`id` là số nguyên trong path. `200` trả `CatProvinceVM`; `404` với key `province_not_found` khi không tìm thấy. Với `id <= 0`, repository có thể ném lỗi và action trả 500 thay vì 404. Bộ lọc trạng thái theo ID: không kiểm tra Deleted.

### POST tạo

Nhận `CatProvinceVM`. Kiểm tra trùng `code` với bản ghi chưa Deleted (so khớp chuẩn hóa tiếng Việt) và trả `400` key `province_code_duplicate`; thành công lưu entity và trả 200 cùng bản ghi vừa tạo. Không có kiểm tra bắt buộc cho từng field trong action.

### PUT cập nhật

Tra ID, không tồn tại trả `404` `province_not_found`; body null trả `400` `invalid_request` nếu action chạy. Map các field từ `CatProvinceVM` vào entity, lưu và trả bản ghi mới. Đa số controller không kiểm tra trùng code khi PUT.

### DELETE

Tra ID, `404` nếu không có (`id <= 0` có thể trả 500 như GET theo ID); tham chiếu đang tồn tại trả `400` `province_is_inuse`; nếu qua kiểm tra thì đặt `status=-1` và trả 200 body rỗng. Thao tác này có thể ảnh hưởng hiển thị ở các API tham chiếu đến danh mục.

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

### Seed địa bàn

`POST /system-module/api/v2/CatProvince/Seed` — JWT Admin/Maintainer, không có body. Đọc `Data/Seeds/province.json` và `ward.json`, kiểm tra mã, tên, cha; upsert theo `code` trong transaction. Bản ghi có thể được khôi phục sang Active; dữ liệu ngoài bộ seed không bị xóa. `data` trả `{provinces:{inserted,updated,unchanged,total},wards:{...}}`. `400` khi JSON hoặc dữ liệu seed sai (message/errors trong `data` của envelope lỗi), `500` khi thiếu file/lỗi DB. Chỉ dùng trong UI quản trị có chủ đích.

PUT nhận chính `CatProvinceVM` nên có các field hiển thị (`id`, `createdAt`, `createdBy`, `parent`, `children`); path `id` dùng để chọn bản ghi. Tránh gửi cấu trúc lồng khi cập nhật.

POST/PUT map `parentId` nhưng action không kiểm tra cha tồn tại hoặc chu trình. FE nên chọn ID cha hợp lệ; lỗi FK hoặc cấu trúc không hợp lệ có thể xuất hiện như 500.
