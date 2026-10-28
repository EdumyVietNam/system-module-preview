# VoucherUsage

**Bảng:** `VoucherUsages`  
**Entity source:** [`VoucherUsage.cs`](../../../Presentation.Models/Models/Core/VoucherUsage.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Ledger reserve/consume/release quota voucher.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `long` | `bigint` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `ConsumedAt` | `ConsumedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `DiscountAmount` | `DiscountAmount` | `decimal` | `numeric(18,2)` | Không | — | Số tiền giảm. |
| `PaymentOrderId` | `PaymentOrderId` | `int` | `integer` | Không | — | Đơn thanh toán liên quan. |
| `ReleaseReason` | `ReleaseReason` | `string` | `text` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `ReleasedAt` | `ReleasedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `ReservedAt` | `ReservedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `ReservedUntil` | `ReservedUntil` | `DateTime?` | `timestamp with time zone` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `Status` | `Status` | `VoucherUsageStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |
| `UserVoucherId` | `UserVoucherId` | `long?` | `bigint` | Có | — | Grant cụ thể đã tạo lượt usage. |
| `VoucherId` | `VoucherId` | `int` | `integer` | Không | — | Voucher liên quan. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `PaymentOrderId` | `PaymentOrders` | `Id` | `PaymentOrder` | N:1 | `Restrict` |
| `VoucherId` | `Vouchers` | `Id` | `Voucher` | N:1 | `Restrict` |
| `UserVoucherId` | `UserVouchers` | `Id` | `UserVoucher` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_VoucherUsages_PaymentOrderId` | `PaymentOrderId` | Có | — |
| `IX_VoucherUsages_UserVoucherId_Status` | `UserVoucherId, Status` | Có | `"Status" IN (0, 1)` |
| `IX_VoucherUsages_VoucherId_Status_ReservedUntil` | `VoucherId, Status, ReservedUntil` | Không | — |

### Check constraint

| Tên | Điều kiện |
|---|---|
| `CK_VoucherUsages_DiscountAmount_NonNegative` | `"DiscountAmount" >= 0` |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration thay đổi grant: `20261028033533_AllowMultipleVoucherGrants`
