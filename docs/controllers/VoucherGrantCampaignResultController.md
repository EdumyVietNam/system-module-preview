# VoucherGrantCampaignResultController

Route thực tế: `/system-module/api/v2/VoucherGrantCampaignResult`.

Controller chỉ đọc kết quả cấp voucher theo campaign và yêu cầu role `Admin` hoặc `Maintainer`. Việc tạo kết quả vẫn do `VoucherGrantEngineService` thực hiện; controller không có endpoint tạo, sửa hoặc xóa.

## Danh sách endpoint

| Method | Route | Chức năng | Response |
| --- | --- | --- | --- |
| `GET` | `/VoucherGrantCampaignResult/{campaignId}/{userId}` | Lấy một kết quả theo khóa ghép campaign/user | `VoucherGrantCampaignResultVM` |
| `POST` | `/VoucherGrantCampaignResult/Pagination` | Phân trang kết quả trong một campaign | `PagingResponse<VoucherGrantCampaignResultVM>` |
| `GET` | `/VoucherGrantCampaignResult/summary/{campaignId}` | Thống kê kết quả theo trạng thái | `VoucherGrantCampaignResultSummaryVM` |

## Request phân trang

`POST /VoucherGrantCampaignResult/Pagination` nhận `VoucherGrantCampaignResultPagingRequest`:

| Trường | Kiểu | Nullable | Ý nghĩa |
| --- | --- | --- | --- |
| `campaignId` | `number` | Không | Campaign cần tra cứu; phải lớn hơn 0 |
| `userId` | `string` | Có | Lọc chính xác theo user |
| `status` | `VoucherGrantCampaignResultStatus` | Có | Pending/Granted/AlreadyGranted/Skipped/Failed |
| `pageNumber`, `pageSize` | `number` | Không | Thông tin phân trang chuẩn |
| `keyword` | `string` | Có | Tìm theo user id, username, email, họ tên hoặc reason code |

Kết quả được sắp xếp theo `ProcessedAt` giảm dần rồi `UserId` tăng dần.

## Response

`VoucherGrantCampaignResultVM` gồm `campaignId`, `userId`, `status`, `reasonCode`, `processedAt`, `grantedAt`, `user` và `userVoucher`.

`user` hoặc `userVoucher` có thể là `null` nếu dữ liệu liên kết không còn hoặc kết quả chưa cấp quyền thành công.

## Mã lỗi

- `400`: `invalid_request`.
- `404`: `voucher_grant_campaign_not_found`, `voucher_grant_result_not_found`.
- `500`: `internal_server_error`.

Response `VoucherGrantCampaignVM` hiện tại vẫn giữ trường `results` và `summary`; controller này bổ sung API tra cứu chuyên biệt, không thay đổi contract đó.
