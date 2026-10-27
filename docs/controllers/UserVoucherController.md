# UserVoucherController

Route thực tế: `/system-module/api/v2/UserVoucher`.

## BulkGrantVouchersToUsers

`POST /system-module/api/v2/UserVoucher/bulk-grants/{campaignId}`

Yêu cầu role `AdminOnly`. Engine chạy đồng bộ trong một HTTP session, đánh giá user theo `VoucherGrantRules` và ghi kết quả vào `VoucherGrantCampaignResults`.

Campaign phải ở trạng thái `Published`, có voucher và rules hợp lệ, đồng thời chưa có kết quả xử lý trước đó. Campaign đã từng chạy sẽ trả `409`.

### Kết quả thành công

Response `200` trả các trường:

| Trường | Ý nghĩa |
| --- | --- |
| `campaignId` | Campaign được xử lý. |
| `totalUsers` | Tổng user được đánh giá. |
| `grantedCount` | User được tạo quyền voucher mới. |
| `alreadyGrantedCount` | User đã có quyền voucher. |
| `skippedCount` | User inactive hoặc không đạt rules. |
| `failedCount` | User lỗi sau toàn bộ lượt retry. |
| `retriedUserCount` | Số user đã được retry. |
| `failedUserIds` | Danh sách user còn lỗi sau retry cuối. |

Mỗi user lỗi kỹ thuật được retry tối đa 3 lần sau lần xử lý đầu tiên. Retry chỉ áp dụng cho user lỗi; campaign không chạy lại toàn bộ.

### Mã lỗi

- `400`: `voucher_grant_invalid_request`, `voucher_grant_campaign_not_published`, `voucher_grant_voucher_inactive`, `voucher_grant_voucher_expired`, `voucher_grant_rules_not_found`.
- `401`: `voucher_grant_unauthorized`.
- `404`: `voucher_grant_campaign_not_found`, `voucher_grant_voucher_not_found`.
- `409`: `voucher_grant_campaign_already_processed`.
- `503`: `voucher_grant_engine_unavailable`.

Thông điệp lỗi được localize theo resource của controller.
