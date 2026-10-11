# SystemDashboardController — dashboard hệ thống và giảng viên

**Route:** `/system-module/api/v2/SystemDashboard` · **Nguồn:** controller cùng tên, `Presentation.Services/Services/SystemDashboardService.cs`, các VM trong `Presentation.Context/viewmodels`. Hai endpoint dashboard nội bộ cần JWT; dashboard hệ thống dành cho `Admin`/`Maintainer`, dashboard giảng viên chỉ dành cho `Instructor`.

## Endpoint và thời gian

| Method / path | Quyền | Query | `data` thành công |
|---|---|---|---|
| `GET /SystemDashboard` | Admin/Maintainer | `period` tùy chọn | `SystemDashboardVM` |
| `GET /SystemDashboard/instructor` | Instructor | `period` tùy chọn | `InstructorDashboardVM` của claim `NameIdentifier` |

`period` là enum số hoặc tên theo model binding ASP.NET: `Last7Days=0`, `Last30Days=1` (mặc định), `CurrentYear=2`. FE nên dùng số tương ứng nếu chưa cấu hình enum string converter. Giá trị enum không hợp lệ có thể vẫn bind thành số và service rơi về nhánh Last30Days; không dựa vào hành vi này. Thiếu claim ở endpoint instructor trả 401.

Khoảng thời gian dùng ngày địa phương Việt Nam UTC+7, trả về mốc UTC. `Last7Days`: từ đầu ngày cách đây 6 ngày đến hiện tại, so với 7 ngày trước đó. `Last30Days`: từ đầu ngày cách đây 29 ngày đến hiện tại, so với 30 ngày trước đó. `CurrentYear`: từ 01/01 năm hiện tại đến hiện tại, so với cùng khoảng năm trước. Range dùng đầu khoảng bao gồm, cuối khoảng loại trừ. `granularity` là `day` hoặc `month`; `generatedAtUtc` là lúc tạo snapshot. `changePercent` có thể null nếu kỳ so sánh bằng 0.

Response object được bọc `{success:true,error:"",data:{...}}` camelCase. 401/403 của middleware có thể không bọc; 500 trả `interal_server_error` trong envelope. Khi client hủy request, action trả HTTP 499 không body.

## `SystemDashboardVM`

| Field | Nội dung |
|---|---|
| `generatedAtUtc` | Thời điểm tổng hợp ISO UTC. |
| `range` | `{startUtc,endUtc,comparisonStartUtc,comparisonEndUtc,granularity}`. |
| `kpis` | `{totalUsers,newUsers,newUsersChangePercent,activeContent,newContent,revenue,revenueChangePercent,pendingActions,newPendingActionsLast24Hours}`. |
| `revenueTrend` | `{totalRevenue,comparisonRevenue,changePercent,points:[{bucketStartUtc,comparisonBucketStartUtc,revenue,comparisonRevenue}]}`. |
| `recentTransactions` | Tối đa 5 `{id,paymentOrderId?,code,gateway?,userFullName?,userEmail?,occurredAtUtc,amount,processStatus}`. |
| `processingQueue` | `{pendingInstructorRequests,unreconciledTransactions,draftContent}`. |
| `roleDistribution` | `[{role,count,percentage}]` cho Admin, Maintainer, Instructor, User. |

`totalUsers` đếm user chưa Deleted; `newUsers` đếm trong kỳ. `activeContent` là tổng course/exam có `status=Active` và `businessStatus=Published`; `newContent` là số trong nhóm này có `createdAt` thuộc kỳ. `revenue` cộng `totalAmount` của payment order Paid, chưa Deleted, theo `paidAt`. `pendingActions` bằng ba số trong `processingQueue`: đơn giảng viên Pending, giao dịch có `processStatus` Pending/Unmatched/AmountMismatch, và nội dung chờ (course PendingReview + exam Draft). `newPendingActionsLast24Hours` dùng cửa sổ 24 giờ tính từ hiện tại. `processStatus`: Pending 0, Matched 1, Unmatched 2, AmountMismatch 3, Duplicate 4, Ignored 5. Phân bố role gán mỗi user vào **một role ưu tiên cao nhất** Admin → Maintainer → Instructor → User, user không có role được tính User.

## `InstructorDashboardVM`

| Field | Nội dung |
|---|---|
| `generatedAtUtc`, `range` | Cùng cấu trúc dashboard hệ thống. |
| `kpis` | `{publishedContent,draftContent,totalStudents,newEnrollments,revenue,revenueChangePercent,averageRating,unreadMessages}`. |
| `performanceTrend` | `{totalRevenue,comparisonRevenue,changePercent,points:[{bucketStartUtc,comparisonBucketStartUtc,revenue,comparisonRevenue,enrollments,comparisonEnrollments}]}`. |
| `topContent` | Tối đa 5 `{contentType,contentId,title,thumbnailUrl?,businessStatus,enrollments,revenue,averageRating}`. |
| `recentEnrollments` | Tối đa 6 `{contentType,contentId,contentTitle,studentId,studentName,studentAvatarUrl?,enrolledAtUtc}`. |
| `recentReviews` | Tối đa 5 `{id,contentType,contentId,contentTitle,studentName,studentAvatarUrl?,rating,content,createdAtUtc}`. |
| `workQueue` | `{draftCourses,draftExams,unreadMessages}`. |

`contentType` là `course` hoặc `exam`; `businessStatus`: Draft 0, Published 1, Archived 2, PendingReview 3. Dữ liệu được giới hạn vào nội dung do instructor hiện tại tạo và chưa Deleted. `totalStudents` đếm học viên duy nhất có enrollment Active trong course/exam của instructor. `newEnrollments` đếm enrollment Active trong kỳ. Doanh thu dùng giá nội dung (`promotionPrice` nếu có, nếu không `price`) gắn với enrollment có payment order Paid trong kỳ. Rating tính từ đánh giá gốc 1–5 chưa Deleted; `averageRating=null` nếu không có. `unreadMessages` đếm tin từ người khác chưa đọc trong phòng của instructor. `topContent` sắp doanh thu giảm dần, rồi số ghi danh giảm dần, rồi tiêu đề; `recentReviews` chỉ lấy đánh giá trong kỳ.

## Gợi ý tích hợp FE

Hiển thị tiền và phần trăm từ JSON number, giữ `null` là “chưa có kỳ so sánh”, không ép thành 0. Đồ thị dùng các mốc `bucketStartUtc` và `comparisonBucketStartUtc` từ server để tránh lệch ngày khi browser ở múi giờ khác. Tài khoản Instructor có thể bị 403 ở `/SystemDashboard` dù đăng nhập hợp lệ; chuyển sang `/SystemDashboard/instructor`.


## Public instructor overview

`GET /system-module/api/v2/SystemDashboard/instructors/{instructorId}/overview` allows anonymous access.
The existing response envelope contains `data` with `id`, `fullName`, `avatarUrl`,
`job`, `level`, `description` (nullable), `courseCount`, and `examCount`.
`job` is the occupation name and `level` is the education-level name; unset or missing catalog entries return null.
Nonexistent users, accounts not Active, and users without the Instructor role return HTTP 404.
Counts include all Active + Published content owned by the instructor, including free content;
exams must have both CourseId and LessonId null. Draft, PendingReview, Archived, inactive,
and deleted content is excluded. Counts are independent of viewer enrollments/purchases.
Eligible instructors with no public content return HTTP 200 with zero counts.
