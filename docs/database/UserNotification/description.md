# UserNotification

**Bảng:** `UserNotifications`  
**Entity source:** [`UserNotification.cs`](../../../Presentation.Models/Models/UserNotification.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Bảng nối người dùng và thông báo, lưu trạng thái đọc.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |
| `NotificationId` | `NotificationId` | `int` | `integer` | Không | — | Thông báo liên quan. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `IsRead` | `IsRead` | `bool` | `boolean` | Không | — | Đã đọc hay chưa. |
| `ReadAt` | `ReadAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm đọc. |

**Primary key:** `UserId, NotificationId`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `NotificationId` | `Notifications` | `Id` | `Notification` | N:1 | `Cascade` |
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Cascade` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_UserNotifications_IsRead` | `IsRead` | Không | — |
| `IX_UserNotifications_NotificationId` | `NotificationId` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
