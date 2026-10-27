# PaymentTransaction

**Bảng:** `PaymentTransactions`  
**Entity source:** [`PaymentTransaction.cs`](../../../Presentation.Models/Models/Core/PaymentTransaction.cs)  
**Base type:** `BaseEntity`

## Chức năng

Nhật ký webhook/giao dịch thanh toán.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `AccountNumber` | `AccountNumber` | `string` | `varchar(50)` | Có | — | Số tài khoản nhận tiền. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `Content` | `Content` | `string` | `varchar(500)` | Có | — | Nội dung. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `Gateway` | `Gateway` | `string` | `varchar(50)` | Có | — | Cổng/ngân hàng. |
| `GatewayTransactionId` | `GatewayTransactionId` | `string` | `varchar(50)` | Không | — | Id giao dịch cổng thanh toán. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `PaymentCode` | `PaymentCode` | `string` | `varchar(100)` | Có | — | Mã thanh toán. |
| `PaymentOrderId` | `PaymentOrderId` | `int?` | `integer` | Có | — | Đơn thanh toán liên quan. |
| `ProcessStatus` | `ProcessStatus` | `TransactionProcessStatus` | `integer` | Không | — | Trạng thái xử lý. |
| `ProcessedAt` | `ProcessedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm xử lý. |
| `RawPayload` | `RawPayload` | `string` | `text` | Có | — | Payload webhook gốc. |
| `ReferenceCode` | `ReferenceCode` | `string` | `varchar(100)` | Có | — | Mã tham chiếu. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `SubAccount` | `SubAccount` | `string` | `varchar(50)` | Có | — | Tài khoản phụ. |
| `TransactionDate` | `TransactionDate` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm giao dịch. |
| `TransferAmount` | `TransferAmount` | `decimal` | `numeric(18,2)` | Không | — | Số tiền chuyển. |
| `TransferType` | `TransferType` | `string` | `varchar(10)` | Có | — | Loại chuyển khoản. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `PaymentOrderId` | `PaymentOrders` | `Id` | `PaymentOrder` | N:1 | `SetNull` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_PaymentTransactions_GatewayTransactionId` | `GatewayTransactionId` | Có | — |
| `IX_PaymentTransactions_PaymentCode` | `PaymentCode` | Không | — |
| `IX_PaymentTransactions_PaymentOrderId` | `PaymentOrderId` | Không | — |
| `IX_PaymentTransactions_ProcessStatus` | `ProcessStatus` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
