# UserVoucher

**Bảng:** `UserVouchers`  
**Entity source:** [`UserVoucher.cs`](../../../Presentation.Models/Models/Core/UserVoucher.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Quyền voucher được cấp cho người dùng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `long` | `bigint` | Không | Identity | Khóa riêng của từng lần cấp voucher. |
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |
| `VoucherId` | `VoucherId` | `int` | `integer` | Không | — | Voucher liên quan. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `ExpireAt` | `ExpireAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm voucher hết hạn. |
| `GrantCampaignId` | `GrantCampaignId` | `int?` | `integer` | Có | — | Đợt cấp voucher đã tạo quyền này. |
| `GrantSource` | `GrantSource` | `VoucherGrantSource` | `integer` | Không | — | Nguồn cấp voucher. |
| `GrantedBy` | `GrantedBy` | `string` | `varchar(36)` | Có | — | Người cấp. |
| `IsUsed` | `IsUsed` | `bool` | `boolean` | Không | — | Đã sử dụng. |
| `PaymentOrderId` | `PaymentOrderId` | `int?` | `integer` | Có | — | Đơn thanh toán liên quan. |
| `RevokeReason` | `RevokeReason` | `string` | `text` | Có | — | Lý do thu hồi. |
| `RevokedAt` | `RevokedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm thu hồi. |
| `RevokedBy` | `RevokedBy` | `string` | `varchar(36)` | Có | — | Người thu hồi. |
| `UsedAt` | `UsedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm sử dụng. |

**Primary key:** `Id`.

Mỗi user có thể có nhiều bản ghi cho cùng một voucher. Grant bị thu hồi hoặc đã dùng
được giữ lại để audit; một lần cấp lại tạo bản ghi mới.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `PaymentOrderId` | `PaymentOrders` | `Id` | `PaymentOrder` | N:1 | `SetNull` |
| `GrantCampaignId` | `VoucherGrantCampaigns` | `Id` | `GrantCampaign` | N:1 | `Restrict` |
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Restrict` |
| `VoucherId` | `Vouchers` | `Id` | `Voucher` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_UserVouchers_GrantCampaignId` | `GrantCampaignId` | Không | — |
| `IX_UserVouchers_PaymentOrderId` | `PaymentOrderId` | Không | — |
| `IX_UserVouchers_VoucherId` | `VoucherId` | Không | — |
| `IX_UserVouchers_UserId_VoucherId` | `UserId, VoucherId` | Không | — |

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration thay đổi grant: `20261028033533_AllowMultipleVoucherGrants`
