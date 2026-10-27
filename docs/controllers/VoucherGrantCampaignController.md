# VoucherGrantCampaignController

Route thực tế: `/system-module/api/v2/VoucherGrantCampaign`.

Controller dành cho role `Admin` hoặc `Maintainer`. Campaign là đợt quản lý cấp voucher; rules được gửi nested và có thể `null` khi campaign còn Draft. Campaign Published phải có rules hợp lệ và voucher đang Active. Campaign đã Published hoặc đã phát sinh kết quả không được cập nhật; campaign đã có kết quả hoặc quyền voucher không được xóa.

## Danh sách endpoint

| Method | Route | Chức năng | Response |
| --- | --- | --- | --- |
| `GET` | `/VoucherGrantCampaign` | Lấy campaign Active | `VoucherGrantCampaignVM[]`, summary được trả; `results` có thể null |
| `GET` | `/VoucherGrantCampaign/{id}` | Lấy chi tiết campaign | `VoucherGrantCampaignVM` đầy đủ voucher, rules, summary và results |
| `POST` | `/VoucherGrantCampaign/Pagination` | Lọc và phân trang campaign | `PagingResponse<VoucherGrantCampaignVM>`; `results` là null ở bản ghi phân trang |
| `POST` | `/VoucherGrantCampaign` | Tạo campaign cùng rules nested | `VoucherGrantCampaignVM` đầy đủ |
| `PUT` | `/VoucherGrantCampaign/{id}` | Cập nhật campaign và rules nested | `VoucherGrantCampaignVM` đầy đủ |
| `DELETE` | `/VoucherGrantCampaign/{id}` | Xóa mềm campaign và rules | `200` khi thành công |

## Request tạo/cập nhật

`POST` và `PUT` nhận `VoucherGrantCampaignCreateRequest`/`VoucherGrantCampaignUpdateRequest`.

| Trường | Kiểu | Nullable | Ý nghĩa |
| --- | --- | --- | --- |
| `code` | `string` | Có | Mã campaign, tối đa 50 ký tự, lưu uppercase |
| `name` | `string` | Có | Tên campaign, tối đa 255 ký tự |
| `description` | `string` | Có | Mô tả |
| `isDefault` | `boolean` | Có | Cờ campaign mặc định |
| `sortOrder` | `number` | Có | Thứ tự hiển thị |
| `voucherId` | `number` | Không | Voucher được cấp |
| `businessStatus` | `BusinessStatus` | Không | `Draft = 0`, `Published = 1` |
| `rules` | `VoucherGrantCampaignRulesRequest` | Có | Bộ điều kiện nested; Draft có thể null, Published bắt buộc |

`rules` gồm `code`, `name`, `description`, các khoảng `registeredFromUtc`/`registeredToUtc`, `enrolledCourses`, `enrolledExams`, `enrolledProductsTotal`, `certificateCount`, `publishedCourses`, `publishedExams`, `publishedProductsTotal` và `paidAmount`. Các khoảng số có `min`/`max`; `paidAmount` có `min`/`max`, `paidFromUtc`/`paidToUtc`. Phải có ít nhất một điều kiện; các mốc thời gian phải gửi UTC và cận dưới nhỏ hơn cận trên.

## Response `VoucherGrantCampaignVM`

Response giữ đầy đủ trường campaign và cho phép các liên kết không tồn tại trả `null`.

| Trường | Kiểu | Nullable | Ý nghĩa |
| --- | --- | --- | --- |
| `id`, `voucherId` | `number` | Không | Khóa campaign và voucher |
| `code`, `name`, `description`, `createdBy`, `updatedBy` | `string` | Có | Thông tin campaign và audit |
| `isDefault`, `sortOrder` | `boolean`, `number` | Có | Thuộc tính kế thừa từ BaseEntity |
| `createdAt`, `updatedAt` | `string (ISO date-time)` | `createdAt` không, `updatedAt` có | Audit thời gian |
| `status` | `GeneralStatus` | Không | `Deleted = -1`, `InActive = 0`, `Active = 1` |
| `businessStatus` | `BusinessStatus` | Không | Trạng thái nghiệp vụ campaign |
| `voucher` | `VoucherVM` | Có | Thông tin voucher liên kết |
| `rules` | `VoucherGrantRulesVM` | Có | Bộ rules liên kết |
| `summary` | `VoucherGrantCampaignResultSummaryVM` | Không | Tổng, Pending, Granted, AlreadyGranted, Skipped, Failed |
| `results` | `VoucherGrantCampaignResultVM[]` | Có | Kết quả từng user; có trong detail và null ở pagination |

Mỗi `results[]` có `campaignId`, `userId`, `status`, `reasonCode`, `processedAt`, `grantedAt`, `user` và `userVoucher`. `user` và `userVoucher` đều nullable để phản ánh dữ liệu bị thiếu hoặc kết quả chưa cấp thành công. `userVoucher` gồm toàn bộ thông tin quyền voucher: `voucherId`, `grantCampaignId`, `expireAt`, `isUsed`, `usedAt`, `paymentOrderId`, `createdAt`, `grantedBy`, `grantSource`, `revokedAt`, `revokedBy`, `revokeReason`.

## Mã lỗi

- `400`: `invalid_request`, `voucher_grant_campaign_invalid`, `voucher_grant_rules_required`, `voucher_grant_rule_invalid`, `voucher_grant_rule_required`, `voucher_grant_voucher_inactive`.
- `404`: `voucher_grant_campaign_not_found`, `voucher_grant_voucher_not_found`.
- `409`: `voucher_grant_campaign_code_duplicate`, `voucher_grant_campaign_locked`.
- `500`: `internal_server_error`.

Thông điệp được lấy từ resource `VoucherGrantCampaignController` theo ngôn ngữ request.
