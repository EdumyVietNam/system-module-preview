# NotificationOutbox

**Bảng:** `NotificationOutbox`  
**Entity source:** [`NotificationOutbox.cs`](../../../Presentation.Models/Models/NotificationOutbox.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Hàng đợi transactional outbox cho worker thông báo.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `long` | `bigint` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `ActionUrl` | `ActionUrl` | `string` | `character varying(1000)` | Có | — | URL hành động. |
| `AttemptCount` | `AttemptCount` | `int` | `integer` | Không | — | Số lần thử. |
| `Content` | `Content` | `string` | `text` | Không | — | Nội dung. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `DeliveredAt` | `DeliveredAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `EntityId` | `EntityId` | `int?` | `integer` | Có | — | Id entity tham chiếu. |
| `EntityType` | `EntityType` | `string` | `character varying(50)` | Có | — | Loại entity tham chiếu. |
| `EventKey` | `EventKey` | `string` | `character varying(200)` | Không | — | Khóa sự kiện chống tạo trùng. |
| `LastError` | `LastError` | `string` | `text` | Có | — | Lỗi gần nhất. |
| `LeaseUntil` | `LeaseUntil` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm lease hết hạn. |
| `NextAttemptAt` | `NextAttemptAt` | `DateTime` | `timestamp with time zone` | Không | — | Lần thử kế tiếp. |
| `NotificationId` | `NotificationId` | `int?` | `integer` | Có | — | Thông báo liên quan. |
| `RecipientUserId` | `RecipientUserId` | `string` | `character varying(450)` | Không | — | Người nhận thông báo. |
| `SourceModule` | `SourceModule` | `string` | `character varying(30)` | Không | — | Module phát sinh sự kiện. |
| `TemplateData` | `TemplateData` | `string` | `jsonb` | Có | — | Dữ liệu template JSON. |
| `Title` | `Title` | `string` | `character varying(500)` | Không | — | Tiêu đề. |
| `TypeCode` | `TypeCode` | `string` | `character varying(100)` | Không | — | Mã loại thông báo. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

Không có foreign key được cấu hình trong EF model.


## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_NotificationOutbox_EventKey` | `EventKey` | Có | — |
| `IX_NotificationOutbox_SourceModule_NextAttemptAt_Id` | `SourceModule, NextAttemptAt, Id` | Không | `"DeliveredAt" IS NULL` |

## Ghi chú audit

- Không có FK EF tới recipient/entity/notification; đây là logical reference. Migration tạo trigger PostgreSQL `TR_NotificationOutbox_Notify`.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
