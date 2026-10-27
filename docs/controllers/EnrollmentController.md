# EnrollmentController — đặc tả API cho frontend

Nguồn audit: [`EnrollmentController.cs`](../../Presentation.SystemManagement.API/Controllers/EnrollmentController.cs), DTO/ViewModel và cấu hình API hiện tại. Các route dưới đây là route thực tế sau khi gắn tiền tố `system-module/api/v2`.

## Phạm vi nghiệp vụ

Giỏ hàng khóa học và đề thi bán lẻ, chọn item tính tiền, áp dụng voucher và xóa item.

## Quy ước tích hợp

- Gửi `Authorization: Bearer <JWT>` trừ route ghi **Công khai**. Chính sách `AdminOrInstructor`, `AdminOrMaintainer`, `InstructorOnly`, `AdminOnly` kiểm tra role trong token. Thiếu đăng nhập thường là 401; sai role là 403.
- Với `Ok(value)`, `BadRequest(value)`, `NotFound(value)` và `StatusCode(code, value)`, result filter trả JSON `{ "success": boolean, "error": string, "data": value }` và đổi tên property sang camelCase. `error` thường lấy từ body string; body object có thể khiến `error` rỗng, khi đó đọc `data`.
- `NoContent()` là 204 không body; `Ok()` là 200 không body; `File(...)` là binary. Không parse JSON cho các nhánh này. Response 401/403 do middleware xác thực có thể khác envelope.
- DTO enum mặc định serialize thành **số**; xem giá trị trong phần schema/ghi chú. Trường nullable có thể là `null`; riêng một số ViewModel bỏ qua trường null bằng `JsonIgnore`.
- Với phân trang, gửi `pageNumber >= 1`; `pageSize` mặc định 10, tối đa 20. `sortBy`/`isDescending` chỉ có tác dụng ở action có xử lý chúng; nhiều action dùng thứ tự cố định.
- `[ApiController]` có thể tự trả 400 trước khi vào action khi body/binding không hợp lệ. Lỗi không được action bắt do exception filter xử lý: `ValidationException` → 400, `UnauthorizedAccessException` → 401, lỗi khác → 500. Riêng `NotFoundException` trong exception filter đang gọi handler chưa triển khai; không giả định nó thành 404.

## Danh sách endpoint

| Method   | Route                                                           | Quyền | Body / đầu vào | Thành công          |
| -------- | --------------------------------------------------------------- | ----- | -------------- | ------------------- |
| `GET`    | `/system-module/api/v2/Enrollment`                              | JWT   | `—`            | 200; `EnrollmentVM` |
| `DELETE` | `/system-module/api/v2/Enrollment/Cart/{itemType}/{itemId:int}` | JWT   | `—`            | 204; `rỗng`         |

## Chi tiết endpoint

### GetAllByUserId

**Route:** `GET /system-module/api/v2/Enrollment`. **Quyền:** JWT.

**Chức năng và nghiệp vụ:** Lấy tất cả vật phẩm có trong giỏ hàng của user. Trả về giỏ hàng bao gồm: - Danh sách khóa học (Enrollment.Status = InActive): thông tin cơ bản + số lượng đề thi đi kèm - Danh sách đề thi standalone (ExamEnrollment.Status = InActive): thông tin cơ bản đề thi - Tổng tiền, số lượng item, mã voucher và số tiền giảm giá (nếu có). Luôn trả toàn bộ item để render. Khi có courseIds hoặc examIds, subtotal/voucher chỉ tính trên item được chọn; id không có trong giỏ trả 400. Voucher không hợp lệ trả `voucherError` gồm mã lỗi ổn định và thông điệp đã localize, đồng thời không áp dụng giảm giá. Mã giảm phần trăm làm tròn 2 chữ số.

**Đầu vào:** Tham số route/query: `[FromQuery] string? voucherCode = null, [FromQuery] List<int>? courseIds = null, [FromQuery] List<int>? examIds = null`. Không có body.

**Thành công:** HTTP 200; `data` là `EnrollmentVM`.

**Lỗi do action trả về:**

| HTTP | Khi nào / dữ liệu lỗi                                         |
| ---- | ------------------------------------------------------------- |
| 401  | Thiếu claim người dùng hoặc chưa xác thực.                    |
| 400  | Thông điệp: “One or more selected items are not in the cart”. |
| 500  | Mã thông điệp: `internal_server_error`.                       |

Xem mã nguồn: [`EnrollmentController.cs:66`](../../Presentation.SystemManagement.API/Controllers/EnrollmentController.cs#L66).

### RemoveCartItem

**Route:** `DELETE /system-module/api/v2/Enrollment/Cart/{itemType}/{itemId:int}`. **Quyền:** JWT.

**Chức năng và nghiệp vụ:** Xóa một vật phẩm khỏi giỏ hàng của user hiện tại. Chỉ xóa bản ghi chưa kích hoạt (Status = InActive). Bản ghi đã mua hoặc đã ghi danh không thể bị xóa qua endpoint này. itemType là enum số Course=0, Exam=1; chỉ xóa item InActive. Item đã mua không thể xóa qua endpoint này.

**Đầu vào:** Tham số route/query: `CartItemType itemType, int itemId`. Không có body.

**Thành công:** HTTP 204; không có body.

**Lỗi do action trả về:**

| HTTP | Khi nào / dữ liệu lỗi                      |
| ---- | ------------------------------------------ |
| 401  | Thiếu claim người dùng hoặc chưa xác thực. |
| 400  | Mã thông điệp: `invalid_request`.          |
| 404  | Mã thông điệp: `cart_item_not_found`.      |
| 500  | Mã thông điệp: `internal_server_error`.    |

Xem mã nguồn: [`EnrollmentController.cs:236`](../../Presentation.SystemManagement.API/Controllers/EnrollmentController.cs#L236).

### `VoucherErrorVM`

| Trường JSON | Kiểu     | Ý nghĩa |
| ----------- | -------- | ------- |
| `code`      | `string` | Mã lỗi ổn định để frontend xử lý theo nhánh nghiệp vụ. |
| `message`   | `string` | Thông điệp đã được localize theo ngôn ngữ request. |

Các mã hiện tại gồm `voucher_not_found`, `voucher_not_started`, `voucher_expired`, `voucher_used`, `voucher_not_assigned`, `voucher_revoked`, `voucher_reserved` và `voucher_min_order_not_met`.

## Schema payload và response

Tên trường trong JSON dùng camelCase. `PagingResponse<T>.records` chứa kiểu `T` tương ứng từng endpoint. Giá trị “mặc định từ DTO” chỉ là khởi tạo C#; frontend vẫn phải gửi trường mà nghiệp vụ yêu cầu. Các trường kế thừa như `createdAt`, `createdBy`, `status` thường do server quản lý; chỉ gửi khi endpoint thực sự yêu cầu.

### `EnrollmentVM`

Nguồn: [`EnrollmentVM.cs`](../../Presentation.Context/viewmodels/EnrollmentVM.cs).

| Trường JSON          | Kiểu                   | Mặc định từ DTO                  | Ý nghĩa                                                                                                                                    |
| -------------------- | ---------------------- | -------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------ | ----------------------------------------- |
| `totalItems`         | `number`               | `—`                              | Tổng số item trong giỏ hàng (Courses + Exams)                                                                                              |
| `subTotal`           | `number`               | `—`                              | Tổng tiền trước khi giảm giá (dùng PromotionPrice khi hợp lệ: có giá trị, Price &gt; 0 và PromotionPrice &lt; Price; ngược lại dùng Price) |
| `voucherCode`        | `string                | null`                            | `—`                                                                                                                                        | Mã voucher đã áp dụng (null nếu không có) |
| `discountAmount`     | `number`               | `—`                              | Số tiền giảm giá từ voucher (0 nếu không có voucher)                                                                                       |
| `totalAfterDiscount` | `number`               | `—`                              | Tổng tiền sau khi giảm giá                                                                                                                 |
| `voucherError`       | `VoucherErrorVM \| null` | `null`                         | Chi tiết lỗi khi voucher không khả dụng; null khi không truyền voucher hoặc voucher hợp lệ |
| `courses`            | `EnrollmentCourseVM[]` | `new List<EnrollmentCourseVM>()` | Danh sách khóa học trong giỏ hàng (Enrollment.Status = InActive)                                                                           |
| `exams`              | `EnrollmentExamVM[]`   | `new List<EnrollmentExamVM>()`   | Danh sách đề thi standalone trong giỏ hàng (ExamEnrollment.Status = InActive)                                                              |

### `EnrollmentCourseVM`

Nguồn: [`EnrollmentVM.cs`](../../Presentation.Context/viewmodels/EnrollmentVM.cs).

| Trường JSON      | Kiểu                     | Mặc định từ DTO | Ý nghĩa                                                                                                                         |
| ---------------- | ------------------------ | --------------- | ------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------- |
| `courseId`       | `number`                 | `—`             | ID của khóa học                                                                                                                 |
| `title`          | `string`                 | `string.Empty`  | Tên khóa học                                                                                                                    |
| `thumbnailUrl`   | `string                  | null`           | `—`                                                                                                                             | URL hình ảnh thumbnail             |
| `price`          | `number`                 | `—`             | Giá gốc                                                                                                                         |
| `promotionPrice` | `number                  | null`           | `—`                                                                                                                             | Giá khuyến mãi (null nếu không có) |
| `finalPrice`     | `number`                 | `—`             | Giá thực tế phải thanh toán (PromotionPrice khi hợp lệ: có giá trị, Price &gt; 0 và PromotionPrice &lt; Price; ngược lại Price) |
| `totalExams`     | `number`                 | `—`             | Số lượng đề thi đi kèm khóa học                                                                                                 |
| `enrolledAt`     | `string (ISO date-time)` | `—`             | Thời gian thêm vào giỏ hàng                                                                                                     |
| `status`         | `GeneralStatus`          | `—`             | Trạng thái ghi danh                                                                                                             |

### `EnrollmentExamVM`

Nguồn: [`EnrollmentVM.cs`](../../Presentation.Context/viewmodels/EnrollmentVM.cs).

| Trường JSON           | Kiểu                     | Mặc định từ DTO | Ý nghĩa                                                                                                                         |
| --------------------- | ------------------------ | --------------- | ------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------- |
| `examId`              | `number`                 | `—`             | ID của đề thi                                                                                                                   |
| `title`               | `string`                 | `string.Empty`  | Tên đề thi                                                                                                                      |
| `thumbnailUrl`        | `string                  | null`           | `—`                                                                                                                             | URL hình ảnh thumbnail             |
| `durationMinutes`     | `number`                 | `—`             | Thời gian làm bài (phút)                                                                                                        |
| `questionsPerAttempt` | `number`                 | `—`             | Số câu hỏi được rút cho mỗi lượt làm bài                                                                                        |
| `passingScore`        | `number                  | null`           | `—`                                                                                                                             | Điểm đạt tối thiểu                 |
| `price`               | `number`                 | `—`             | Giá gốc                                                                                                                         |
| `promotionPrice`      | `number                  | null`           | `—`                                                                                                                             | Giá khuyến mãi (null nếu không có) |
| `finalPrice`          | `number`                 | `—`             | Giá thực tế phải thanh toán (PromotionPrice khi hợp lệ: có giá trị, Price &gt; 0 và PromotionPrice &lt; Price; ngược lại Price) |
| `totalQuestions`      | `number`                 | `—`             | Tổng số câu hỏi                                                                                                                 |
| `enrolledAt`          | `string (ISO date-time)` | `—`             | Thời gian thêm vào giỏ hàng                                                                                                     |
| `status`              | `GeneralStatus`          | `—`             | Trạng thái ghi danh                                                                                                             |

## Enum và lưu ý hiển thị

- `GeneralStatus`: Deleted = -1, InActive = 0, Active = 1. `BusinessStatus`: Draft = 0, Published = 1, Archived = 2, PendingReview = 3.
- `LessonType`: Video = 0, Document = 1, Article = 2, Quiz = 3. `ExamType`: Course = 0, Standalone = 1. `CartItemType`: Course = 0, Exam = 1.
- `VideoStatus`: Pending = 0, Processing = 1, Ready = 2, Failed = 3. `JobProgressStatus` trong các payload nhận job: Pending = 0, Processing = 1, Completed = 2, Failed = 3; riêng `Job/TrackingProgress` serialize `status` thành chuỗi. `Course/UploadThumbnail` và `Exam/UploadThumbnail` cũng trả status dạng chuỗi.
- Sau mutation, frontend nên dùng dữ liệu trả về hoặc fetch lại endpoint chi tiết/danh sách; với job chỉ cập nhật UI sau khi trạng thái Completed.

## Ví dụ tính tiền item được chọn

`GET /system-module/api/v2/Enrollment?courseIds=12&courseIds=13&examIds=7&voucherCode=SALE10` trả toàn bộ `data.courses` và `data.exams` trong giỏ. `data.subTotal`, `data.discountAmount`, `data.totalAfterDiscount` chỉ tính ba item được chọn. Gửi `courseIds`/`examIds` lặp lại cho từng ID; bỏ cả hai filter để tính toàn giỏ.
