# ExamController — quản trị đề thi

**Route:** `/system-module/api/v2/Exam` · **Quyền:** JWT role `Admin` hoặc `Maintainer` · **Nguồn:** `Presentation.SystemManagement.API/Controllers/ExamController.cs`, `Presentation.Services/Services/ExamService.cs`.

JSON camelCase, object response bọc `{success,error,data}`. `Ok()` DELETE trả HTTP 200 body rỗng; 401/403 từ authorization có thể không bọc. `status`: -1 Deleted, 0 InActive, 1 Active.

## Endpoint

| Method / path | Input | Thành công | Lỗi |
|---|---|---|---|
| `POST /Exam/Pagination` | `PagingRequest` JSON | 200 `PagingResponse<ExamVM>` | 400 `invalid_request`; 500 `interal_server_error` |
| `GET /Exam/{id}` | `id` int | 200 `ExamVM` | 404 `exam_not_found`; 500 |
| `DELETE /Exam/{id}` | `id` int | 200 body rỗng | 404 `exam_not_found`; 500 |

Không có API tạo/sửa hoặc GET toàn bộ trong controller này.

## Request và response

`PagingRequest`: `{pageNumber:1,pageSize:10,keyword:null,sortBy:null,isDescending:false}`. `pageSize` mặc định 10, giới hạn 20; `pageNumber` không được chuẩn hóa tại service, FE cần gửi >=1. `sortBy`/`isDescending` chưa được áp dụng. Service lọc exam `status != Deleted`, tìm `title` không phân biệt dấu tiếng Việt, sắp `createdAt` rồi `id` giảm dần. `totalRecords` là **tổng sau lọc keyword**. `PagingResponse` chỉ có `pageNumber`, `totalRecords`, `records`.

`ExamVM`: `id: number`, `title: string`, `durationMinutes: number`, `questionsPerAttempt: number`, `maxScore: 10`, `passingScore: number?`, `status: number`, `createdAt: date-time`, `updatedAt?: date-time`, `totalQuestions: number`, `courseId?: number`, `courseName?: string`, `course: null`, `examCategoryId?: number`, `examCategoryName?: string`. `totalQuestions` đếm collection `ExamQuestions` hiện được include; không lọc status câu hỏi tại service. `courseName` lấy từ khóa học liên kết. `course` được đặt null có chủ ý để tránh payload lớn.

GET theo ID trả 404 khi exam không tồn tại hoặc đã Deleted. DELETE lấy theo ID không lọc trạng thái, đặt `status=-1`, `updatedAt=UTC now`, lưu DB. Với DELETE `id <= 0`, repository ném lỗi nên action có thể trả 500 thay vì 404; FE chỉ gửi ID dương. Không kiểm tra ghi danh/tham chiếu và không xóa vật lý. FE nên cập nhật danh sách sau DELETE; không giả định đề thi sẽ biến mất khỏi các luồng đã ghi danh ngay lập tức.
