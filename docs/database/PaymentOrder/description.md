# PaymentOrder

**Bảng:** `PaymentOrders`  
**Entity source:** [`PaymentOrder.cs`](../../../Presentation.Models/Models/Core/PaymentOrder.cs)  
**Base type:** `BaseEntity`

## Chức năng

Đơn thanh toán và snapshot/idempotency của checkout.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `AccountNumber` | `AccountNumber` | `string` | `varchar(50)` | Có | — | Số tài khoản nhận tiền. |
| `BankName` | `BankName` | `string` | `varchar(50)` | Có | — | Tên ngân hàng. |
| `CancelledAt` | `CancelledAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm hủy. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `DiscountAmount` | `DiscountAmount` | `decimal` | `numeric(18,2)` | Không | — | Số tiền giảm. |
| `ExpiredAt` | `ExpiredAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm hết hạn đơn. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `ItemsComplete` | `ItemsComplete` | `bool` | `boolean` | Không | — | Đã snapshot đủ item. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `OrderStatus` | `OrderStatus` | `OrderStatus` | `integer` | Không | — | Trạng thái đơn. |
| `PaidAt` | `PaidAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm thanh toán. |
| `QrUrl` | `QrUrl` | `string` | `varchar(1000)` | Có | — | URL QR. |
| `RequestFingerprint` | `RequestFingerprint` | `string` | `varchar(128)` | Có | — | Dấu vân tay request. |
| `RequestId` | `RequestId` | `Guid?` | `uuid` | Có | — | Idempotency request. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `SubTotal` | `SubTotal` | `decimal` | `numeric(18,2)` | Không | — | Tổng trước giảm. |
| `TotalAmount` | `TotalAmount` | `decimal` | `numeric(18,2)` | Không | — | Tổng phải trả. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |
| `VoucherCodeSnapshot` | `VoucherCodeSnapshot` | `string` | `varchar(100)` | Có | — | Mã voucher snapshot. |
| `VoucherId` | `VoucherId` | `int?` | `integer` | Có | — | Voucher liên quan. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Restrict` |
| `VoucherId` | `Vouchers` | `Id` | `Voucher` | N:1 | `SetNull` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_PaymentOrders_Code` | `Code` | Có | — |
| `IX_PaymentOrders_OrderStatus` | `OrderStatus` | Không | — |
| `IX_PaymentOrders_UserId` | `UserId` | Không | — |
| `IX_PaymentOrders_VoucherId` | `VoucherId` | Không | — |
| `IX_PaymentOrders_UserId_RequestId` | `UserId, RequestId` | Có | `"RequestId" IS NOT NULL` |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
