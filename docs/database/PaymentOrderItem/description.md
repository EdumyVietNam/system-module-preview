# PaymentOrderItem

**Bảng:** `PaymentOrderItems`  
**Entity source:** [`PaymentOrderItem.cs`](../../../Presentation.Models/Models/Core/PaymentOrderItem.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Snapshot sản phẩm tại thời điểm tạo đơn.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `PaymentOrderId` | `PaymentOrderId` | `int` | `integer` | Không | — | Đơn thanh toán liên quan. |
| `ItemType` | `ItemType` | `OrderItemType` | `integer` | Không | — | Loại sản phẩm. |
| `ItemId` | `ItemId` | `int` | `integer` | Không | — | Id sản phẩm. |
| `CreatorIdSnapshot` | `CreatorIdSnapshot` | `string` | `varchar(36)` | Có | — | Instructor snapshot. |
| `DiscountAmount` | `DiscountAmount` | `decimal?` | `numeric(18,2)` | Có | — | Số tiền giảm. |
| `NetAmount` | `NetAmount` | `decimal?` | `numeric(18,2)` | Có | — | Giá ròng snapshot. |
| `Title` | `Title` | `string` | `text` | Không | — | Tiêu đề. |
| `UnitPrice` | `UnitPrice` | `decimal?` | `numeric(18,2)` | Có | — | Đơn giá snapshot. |

**Primary key:** `PaymentOrderId, ItemType, ItemId`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `PaymentOrderId` | `PaymentOrders` | `Id` | `PaymentOrder` | N:1 | `Cascade` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| — | — | — | — |

## Ghi chú audit

- `ItemType` + `ItemId` là polymorphic snapshot; không có FK trực tiếp tới `Course`/`Exam`.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
