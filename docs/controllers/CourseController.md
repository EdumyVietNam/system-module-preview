# CourseController — quản trị khóa học

**Route:** `/system-module/api/v2/Course` · **Quyền:** JWT role `Admin` hoặc `Maintainer` cho mọi endpoint. **Nguồn:** `Presentation.SystemManagement.API/Controllers/CourseController.cs`.

Response object dùng envelope `{success,error,data}` camelCase; `Ok()` trong DELETE trả 200 không body. 401/403 từ middleware có thể không theo envelope. `status`: Deleted -1, InActive 0, Active 1. `businessStatus`: Draft 0, Published 1, Archived 2, PendingReview 3.

## Endpoint

| Method / path | Request | Thành công | Lỗi action |
|---|---|---|---|
| `GET /Course` | Không | 200 `CourseVM[]` | 500 `interal_server_error` |
| `POST /Course/Pagination` | `PagingRequest` JSON | 200 `PagingResponse<CourseVM>` | 400 `invalid_request`; 500 |
| `GET /Course/{id}` | `id` int | 200 `CourseVM` | 404 `course_not_found`; 500 |
| `DELETE /Course/{id}` | `id` int | 200 body rỗng | 404 `course_not_found`; 400 `course_is_inuse`; 500 |

Không có POST tạo hay PUT sửa khóa học trong controller này. Các thao tác đó thuộc module khác.

## Hợp đồng dữ liệu

`PagingRequest`: `{ "pageNumber": 1, "pageSize": 10, "keyword": "", "sortBy": null, "isDescending": false }`. `pageSize` bị ép về 20 khi >20, về 10 khi <1. `sortBy` và `isDescending` không được dùng. `PagingResponse`: `{ "pageNumber": 1, "totalRecords": 0, "records": [] }`; không có `totalPages`/`pageSize`.

`CourseVM` gồm `id`, `title`, `price`, `promotionPrice?`, `thumbnailUrl?`, `courseTypeId`, `creatorId`, `tagId?`, `subjectCategoryId?`, `status`, `businessStatus`, `createdAt`, `updatedAt?`, `submittedAt?`, `reviewedAt?`, `reviewedBy?`, `reviewNote?`, `totalExams`, `sections[]`. Mỗi `section` có `{id,title,courseId,lessons[]}`; mỗi `lesson` có `{id,title,sectionId,resources[]}`; mỗi `resource` có `{id,title,url,lessonId}`. Số tiền là JSON number; thời gian ISO date-time.

GET tập hợp lấy `status != Deleted`, sắp xếp `createdAt` **tăng dần**; danh sách rỗng trả `[]`. Pagination cũng lấy `status != Deleted`, tìm tiêu đề không phân biệt dấu tiếng Việt, sắp xếp `createdAt` và `id` giảm dần. `totalRecords` được tính **trước** lọc keyword nên có thể lớn hơn số kết quả tìm kiếm. `pageNumber` được dùng nguyên cho Skip; FE nên gửi >=1.

GET theo ID chỉ chấp nhận `status == Active`, nên khóa học InActive hoặc Deleted trả 404 dù xuất hiện ở danh sách. Mọi response GET được bổ sung `totalExams` là số exam Active, cùng sections/lessons/resources chỉ ở trạng thái Active, sắp theo `order` của section và lesson. Không có dữ liệu con trả mảng rỗng.

DELETE tìm entity theo ID mà không lọc trạng thái. Repository ném lỗi khi `id <= 0`, nên action có thể trả 500 thay vì 404 trong trường hợp đó; FE chỉ gửi ID dương. Nếu có học viên ghi danh Active thì chặn 400. Nếu được xóa, controller đặt course Deleted, vô hiệu hóa các phòng chat của course, đặt **mọi exam liên quan chưa Deleted** thành Deleted và lưu cùng DbContext. `IReferenceChecker` được inject nhưng không được gọi trong action DELETE; FE không nên suy diễn rằng mọi loại tham chiếu đều được kiểm tra. Không có khôi phục trong controller này.

## Hướng dẫn FE

Hiển thị trạng thái nghiệp vụ và trạng thái hệ thống riêng biệt. Sau DELETE, làm mới danh sách course, exam và chat liên quan. Với ô tìm kiếm, dùng `records.length` để biết số kết quả trang; `totalRecords` hiện không phải tổng sau lọc. Lỗi 500 dùng localizer key `interal_server_error` đúng theo code.
