# ProfileController — hồ sơ người dùng và tài liệu

**Route:** `/system-module/api/v2/Profile` · **Nguồn:** `Presentation.SystemManagement.API/Controllers/ProfileController.cs`. JWT bắt buộc cho mọi endpoint qua global `AuthorizeFilter`; DELETE user và Restore cần role `Admin`/`Maintainer`. Danh tính cá nhân lấy từ claim `NameIdentifier`, không lấy userId từ body.

## Quy ước response

Object/string từ action được bọc JSON camelCase `{ "success": true|false, "error": "...", "data": ... }`. `Ok()` không payload trả 200 body rỗng. `Unauthorized()` và `Forbid()` cùng lỗi 401/403 từ middleware có thể không có envelope. Ngày giờ là ISO date-time; enum `GeneralStatus` dạng số: -1 Deleted, 0 InActive, 1 Active; `Gender`: 0 Other, 1 Male, 2 Female.

## Endpoint

| Method / path | Quyền | Input | `data` thành công | Lỗi từ action |
|---|---|---|---|---|
| `GET /Profile` | User đăng nhập | Không | `CurrentProfileVM` | 401 thiếu claim; 404 `user_not_found`; 500 |
| `PUT /Profile` | User đăng nhập | `ProfileUpdateReq` JSON | `ProfileVM` | 400 `invalid_request` hoặc Identity errors; 401/404/500 |
| `PUT /Profile/avatar` | User đăng nhập | `multipart/form-data`, field `file` | `{jobId,message}` (200) | 400 invalid/invalid image; 401/404/500 |
| `DELETE /Profile/{id}` | Admin/Maintainer | `id` string | 200 body rỗng | 404 user; 400 xử lý tham chiếu/Identity; 500 |
| `PUT /Profile/{id}/restore` | Admin/Maintainer | `id` string | 200 body rỗng | 404 user; 400 xử lý tham chiếu/Identity; 500 |
| `POST /Profile/document` | User đăng nhập | `multipart/form-data`: `file`, `applicationTypeId` int | `{jobId,message}` (200) | 400 file/type; 401/404/500 |
| `GET /Profile/documents` | User đăng nhập | Không | `UserDocumentVM[]` | 401/500 |
| `DELETE /Profile/document/{id}` | Owner tài liệu hoặc Admin/Maintainer | `id` int | 200 body rỗng | 401/403/404/500 |
| `GET /Profile/dashboard` | User đăng nhập | Không | `ProfileDashboardVM` | 401/404/500 |

Không có `/Profile/documents/jobs/{jobId}` vì action này đang comment; dùng `Job/TrackingProgress/{jobId}`.

## Hồ sơ hiện tại

`CurrentProfileVM`: `id`, `userName`, `email`, `emailConfirmed`, `phoneNumber?`, `phoneNumberConfirmed`, `fullName`, `avatarUrl?`, `dateOfBirth?`, `gender?`, `address?`, `provinceId?`, `occupationId?`, `levelId?`, `province?`, `occupation?`, `level?`, `roles: string[]`, `status`, `isGoogleLinked`, `twoFactorEnabled`, `lockoutEnabled`, `lockoutEnd?`, `lastLoginAt?`, `createdAt`, `updatedAt?`. Mỗi catalog object có `{id,name?,code?,description?,status,parentId?}`; chỉ FK khác null và bản ghi còn tồn tại mới có object tương ứng. `roles` sắp alphabet. `isGoogleLinked` chỉ phản ánh có `GoogleId`.

`PUT /Profile` nhận `{fullName:string,dateOfBirth?:date-time|null,gender?:0|1|2|null,address?:string|null,provinceId?:number|null,occupationId?:number|null,levelId?:number|null}`. Mapper chỉ chạm các field này; server cập nhật `updatedAt`. Không đổi email, số điện thoại, avatar, role, trạng thái qua request này. `ProfileVM` trả `{id,fullName,avatarUrl?,dateOfBirth?,gender?,address?,provinceId?,occupationId?,levelId?,updatedAt?}`. `FullName` không có annotation validate trong DTO; Identity/DB có thể từ chối dữ liệu sai và action trả 400 hoặc 500 tương ứng.

## Avatar và tài liệu bất đồng bộ

Avatar: gửi `FormData` với field `file`. Action từ chối file rỗng hoặc không phải ảnh (`invalid_request`, `invalid_image_file`); xử lý chuyển WebP rồi xếp `AvatarUploadJob`. Response 200 chỉ xác nhận **đã xếp job**, chưa phải upload hoàn tất. `jobId` dùng gọi `GET /system-module/api/v2/Job/TrackingProgress/{jobId}`; khi Completed hãy GET lại `/Profile` để lấy `avatarUrl` mới.

Tài liệu: `FormData` có `file` và `applicationTypeId`, chính là ID của `CAT_InstructorApplicationRequirement` đang Active, **không phải** `CAT_DocumentType`. File hợp lệ: `.jpg`, `.jpeg`, `.png`, `.webp`, `.bmp`, `.pdf`, `.doc`, `.docx` với MIME tương ứng. Giới hạn mặc định 20 MiB hoặc `Supabase:MaxDocumentBytes` nếu cấu hình >0. Lỗi 400 gồm `invalid_request`, `document_too_large`, `invalid_document_file`, `document_type_not_found`. Sau xếp `DocumentUploadJob`, đợi Completed rồi GET `/Profile/documents`. `UserDocumentVM`: `{id,userId,applicationTypeId,applicationTypeName?,fileName?,fileUrl?,fileViewUrl?,uploadedAt,status}`. Danh sách chỉ gồm tài liệu chưa Deleted của user hiện tại, sắp `uploadedAt` giảm dần. `fileUrl` là path lưu trữ; dùng `fileViewUrl` để xem công khai khi có.

`DELETE /Profile/document/{id}` tra tài liệu chưa Deleted; chỉ chủ sở hữu hoặc Admin/Maintainer được xóa. Đặt `status=-1`; không xóa file vật lý tại đây. Không có response object.

## Quản trị tài khoản

`DELETE /Profile/{id}` gọi `HandleReferences(id)` trước, sau đó đặt user `status=InActive (0)` và `updatedAt`. Đây là **vô hiệu hóa**, không đặt Deleted. `PUT /Profile/{id}/restore` gọi `RestoreReferences(id)` rồi đặt user Active. Nếu xử lý tham chiếu thất bại trả 400 `error_handling_disable_references` hoặc `error_handling_restore_references`; Identity validation/concurrency errors được ghép chuỗi và trả 400. FE cần làm mới danh sách user và trạng thái tài nguyên liên quan sau thao tác.

## Dashboard cá nhân

`ProfileDashboardVM`: `{registeredCourseCount,registeredExamCount,cartCourseCount,cartExamCount,recentCourses[],recentExams[]}`. Active enrollment tính là đã đăng ký, InActive enrollment tính vào giỏ. Mỗi `recentCourses` có `{courseId,title,thumbnailUrl?,enrolledAt,progress}`; mỗi `recentExams` có `{examId,title,thumbnailUrl?,enrolledAt,durationMinutes}`. Mỗi danh sách tối đa 5, mới nhất trước, chỉ lấy enrollment Active của nội dung chưa Deleted. Không có query period.

## Xử lý lỗi ở frontend

Phân biệt 200 nhận `jobId` với job đã Completed; xử lý Failed qua Job API. `404` user/document bị thiếu, `403` không sở hữu tài liệu, `400` validation nghiệp vụ; `500` dùng key `interal_server_error` trong controller. Không hiển thị `fileUrl` nội bộ như URL tải nếu đã có `fileViewUrl`.
