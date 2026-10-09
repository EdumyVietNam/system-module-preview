# CatExamCategory — Danh mục đề thi, cây 2 cấp

Nguồn: `Presentation.SystemManagement.API/Controllers/CatExamCategoryController.cs`. Route gốc: `/system-module/api/v2/CatExamCategory`. Cập nhật: 2026-10-09.

## Quyền và response

GET route gốc không cần JWT. Các endpoint còn lại cần JWT theo policy AdminOrMaintainer. Giữ envelope hiện có: response có dữ liệu là `{"success":true,"error":"","data":...}`; DELETE thành công HTTP 200 body rỗng. JSON camelCase; POST/PUT nhận application/json. Lỗi nghiệp vụ được localize theo vi/en.

`status`: -1 Deleted, 0 InActive, 1 Active. Danh sách quản trị lấy mọi mục chưa Deleted. GET công khai chỉ lấy cha Active và con Active; con có cha không Active không xuất hiện.

## Endpoint

| Method | Path tương đối | Body | Dữ liệu thành công |
|---|---|---|---|
| GET | `/` | — | Cây Active |
| GET | `/GetTree` | — | Cây chưa Deleted |
| GET | `/GetParents` | — | Danh sách phẳng mục gốc chưa Deleted |
| GET | `/GetChildren/{parentId}` | — | Danh sách phẳng con trực tiếp chưa Deleted |
| GET | `/{id}` | — | Mục chưa Deleted; mục gốc kèm con trực tiếp |
| POST | `/Pagination` | PagingRequest | PagingResponse với records là cây |
| POST | `/` | CatExamCategoryVM | Mục vừa tạo, HTTP 200 |
| PUT | `/{id}` | CatExamCategoryCreate | Mục vừa cập nhật, HTTP 200 |
| DELETE | `/{id}` | — | HTTP 200 body rỗng |

## Hợp đồng cây và phân trang

`CatExamCategoryVM`: `id`, `code`, `name`, `description`, `parentId`, `parent`, `isDefault`, `sortOrder`, `status`, `createdAt`, `children`.

Cây chỉ trả mục gốc ở mảng ngoài; `children` chứa con trực tiếp. Mục gốc không có con trả `children: []`; mục con/danh sách phẳng trả `children: null`. `parent` luôn null, quan hệ cha được biểu diễn bằng `parentId`. Không tạo vòng tham chiếu và không lặp con ở mảng ngoài. Danh sách thường và danh sách con sắp theo sortOrder tăng dần (null coi là 0), rồi id tăng dần.

Ví dụ data cây:

```json
[{"id":1,"parentId":null,"parent":null,"children":[{"id":2,"parentId":1,"parent":null,"children":null}]}]
```

`PagingRequest`: `{"pageNumber":1,"pageSize":10,"keyword":null,"sortBy":null,"isDescending":false}`. PageNumber nhỏ hơn 1 được chuẩn hóa thành 1. PageSize mặc định 10, nhỏ hơn 1 trở về 10, lớn hơn 20 bị giới hạn 20.

Tìm keyword trên tên cha hoặc tên con, dùng chuẩn hóa tiếng Việt hiện có. Khi khớp, trả đầy đủ con chưa Deleted của cha đó. Phân trang theo cha; TotalRecords đếm số cha sau tìm kiếm. Trang vượt phạm vi trả records rỗng, tổng vẫn đúng. Response: `{"pageNumber":1,"totalRecords":2,"records":[...]}`.

Không truyền sortBy: sắp cha theo createdAt giảm dần, rồi id giảm dần. SortBy hỗ trợ `id`, `code`, `name`, `sortOrder`, `createdAt`, không phân biệt hoa/thường; isDescending quyết định chiều sắp, id tăng dần làm tiêu chí phụ. SortBy không hợp lệ trả 400.

## Tạo và cập nhật

POST giữ body CatExamCategoryVM. Chỉ ghi `code`, `name`, `description`, `parentId`, `isDefault`, `sortOrder`, `status`. ID và createdAt do server cấp; parent/children trong request bị bỏ qua. Bỏ status ở POST vẫn có giá trị mặc định VM là InActive; gửi `status: 1` để tạo Active.

PUT giữ body CatExamCategoryCreate, gồm các trường nghiệp vụ trên cùng id/createdAt/createdBy kế thừa; các trường ID và thông tin tạo trong body không được ghi. ID path xác định bản ghi. PUT cập nhật toàn bộ trường nghiệp vụ, không phải PATCH.

Code và name bắt buộc, được trim; giới hạn lần lượt 50 và 255 ký tự. POST/PUT chỉ nhận status 0 hoặc 1; xóa phải dùng DELETE. Mã được kiểm tra trùng bằng chuẩn hóa tiếng Việt, bao gồm cả bản ghi Deleted để phù hợp unique index toàn bảng. PUT loại trừ chính bản ghi đang sửa.

ParentId null là mục gốc. Nếu có parentId, cha phải tồn tại, chưa Deleted và là mục gốc. Không cho tự làm cha, chọn mục con làm cha hoặc chuyển mục còn con chưa Deleted xuống cấp con. Cho phép chuyển con giữa các mục gốc và đưa con lên gốc. Cha InActive vẫn hợp lệ trong quản trị.

## Xóa mềm và lỗi

DELETE chỉ đổi status thành Deleted; không xóa dây chuyền. Chặn xóa nếu còn mục con hoặc đề thi chưa Deleted; tham chiếu đã Deleted không chặn.

- 400 `invalid_request`: ID không dương, request null, thiếu code/name, quá giới hạn độ dài, status hoặc sortBy không hợp lệ.
- 400 `exam_category_code_duplicate`: mã trùng, kể cả mã của mục đã Deleted.
- 400 `exam_category_parent_invalid`: cha không hợp lệ; GetChildren nhận ID của mục con.
- 400 `exam_category_has_children`: chuyển mục còn con xuống cấp con.
- 400 `exam_category_is_inuse`: xóa mục còn tham chiếu chưa Deleted.
- 404 `exam_category_not_found`: bản ghi không tồn tại hoặc đã Deleted.
- 401/403: xác thực/phân quyền như hiện có.
- 500 `interal_server_error`: ngoại lệ ngoài dự kiến.

## Tương thích và dữ liệu cũ

GET route gốc đổi từ danh sách chứa cả cha/con sang mảng mục gốc với children, đồng thời chỉ lấy Active. Pagination đổi từ chia trang từng bản ghi sang chia trang từng cha; frontend phải dùng cấu trúc cây và tổng số cha mới.

Không migration và không tự sửa dữ liệu cũ. Cây chỉ hiển thị mục gốc và con trực tiếp hợp lệ. Mục mồ côi/cấp sâu chưa Deleted vẫn có thể tra theo ID để chỉnh ParentId. Cấu trúc được kiểm tra tại service của các endpoint này; các đường ghi khác hoặc ghi trực tiếp DB phải tuân thủ cùng quy tắc.

## POST /CatExamCategory/Seed

Đường dẫn: `/system-module/api/v2/CatExamCategory/Seed`. Không nhận body. Action có policy AdminOrMaintainer, giống CatProvinceController.Seed. Đọc file cố định tại ContentRootPath/Data/Seeds; kiểm tra file tồn tại trước khi mở.

Đọc cây trong examCategory.json; lưu cha trước để lấy ID, rồi đồng bộ con theo ParentId. Đồng bộ name, status, isDefault, sortOrder. Chặn cấp thứ ba khi mục sẽ trở thành con còn con chưa Deleted ngoài file.

Upsert theo mã chính xác bằng StringComparer.Ordinal: không chuẩn hóa, không trim, không đổi hoa/thường. Ví dụ MASTER và master là hai mã khác nhau. Tên giữ nguyên nội dung file. Lấy cả bản ghi Deleted có code khác null/rỗng; mã tồn tại được cập nhật theo file, có thể phục hồi Deleted. Giữ ID, CreatedAt, CreatedBy và Description; không thay đổi các mục ngoài file. Mục mới có CreatedBy là system:exam-category-seed.

DTO với JsonPropertyName và các helper DeserializeSeedFileAsync, ValidateSeedData, CreateSeedEntity, ApplySeedValues được đặt riêng trong controller, theo cấu trúc Province. Kiểm tra danh sách không rỗng, code/name bắt buộc, giới hạn 50/255 ký tự, mã trùng chính xác và trường seed hợp lệ; CatExamCategory tối đa 2 cấp.

Một transaction bao trọn thao tác; khi lỗi gọi RollbackAsync(CancellationToken.None), log riêng nếu rollback lỗi, rồi trả 500 theo catch ngoài như Province. Hủy request cũng đi qua xử lý lỗi này. Dữ liệu không đổi được đếm Unchanged và không ghi timestamp cập nhật.

Response data có parents và children, mỗi nhóm gồm inserted, updated, unchanged, total. Giữ envelope hiện có.

File thiếu/lỗi đọc/lỗi DB hoặc hủy request trả 500 interal_server_error đã localize. JSON sai hoặc validation thất bại trả 400 với Message và Errors tiếng Việt theo mẫu Province. Không tự seed khi khởi động.

Seed examCategory.json được tạo từ subjectCategory.json: giữ nguyên tên, thứ tự, trạng thái và quan hệ 24 lĩnh vực/144 chuyên ngành; mã đổi tiền tố SC thành EC. Endpoint đọc file examCategory.json riêng, không ghi vào bảng SubjectCategory.
