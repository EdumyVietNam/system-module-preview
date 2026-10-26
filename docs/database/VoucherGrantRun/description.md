# VoucherGrantRun

**Bảng:** `VoucherGrantRuns`  
**Entity source:** [`VoucherGrantRun.cs`](../../../Presentation.Models/Models/Core/VoucherGrantRun.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Một lần chạy campaign với request idempotency, lease và counters.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `AlreadyGrantedCount` | `AlreadyGrantedCount` | `int` | `integer` | Không | — | Số đã có quyền. |
| `CampaignId` | `CampaignId` | `int` | `integer` | Không | — | Campaign cấp voucher liên quan. |
| `CancellationRequestedAt` | `CancellationRequestedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm yêu cầu hủy. |
| `FailedCount` | `FailedCount` | `int` | `integer` | Không | — | Số lỗi. |
| `FinishedAt` | `FinishedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm kết thúc. |
| `GrantedCount` | `GrantedCount` | `int` | `integer` | Không | — | Số cấp thành công. |
| `LastError` | `LastError` | `string` | `text` | Có | — | Lỗi gần nhất. |
| `LeaseToken` | `LeaseToken` | `Guid?` | `uuid` | Có | — | Token lease worker. |
| `LeaseUntil` | `LeaseUntil` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm lease hết hạn. |
| `RequestFingerprint` | `RequestFingerprint` | `string` | `varchar(128)` | Không | — | Dấu vân tay request. |
| `RequestId` | `RequestId` | `Guid` | `uuid` | Không | — | Idempotency request. |
| `RequestedAt` | `RequestedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm yêu cầu. |
| `RequestedBy` | `RequestedBy` | `string` | `varchar(36)` | Không | — | Người yêu cầu. |
| `RulesSnapshot` | `RulesSnapshot` | `string` | `jsonb` | Không | — | Rule snapshot JSON. |
| `RulesVersion` | `RulesVersion` | `int` | `integer` | Không | — | Phiên bản rule. |
| `SkippedCount` | `SkippedCount` | `int` | `integer` | Không | — | Số bỏ qua. |
| `SnapshotAt` | `SnapshotAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm tạo snapshot. |
| `StartedAt` | `StartedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm bắt đầu xử lý. |
| `Status` | `Status` | `VoucherGrantRunStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `TotalRecipients` | `TotalRecipients` | `int` | `integer` | Không | — | Tổng người nhận. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `CampaignId` | `VoucherGrantCampaigns` | `Id` | `Campaign` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_VoucherGrantRuns_CampaignId_RequestId` | `CampaignId, RequestId` | Có | — |
| `IX_VoucherGrantRuns_Status_LeaseUntil_Id` | `Status, LeaseUntil, Id` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261023025120_AddVoucherGrantSchema`
