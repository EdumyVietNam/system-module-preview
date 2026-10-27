# Notification

**Bảng:** `Notifications`  
**Entity source:** [`Notification.cs`](../../../Presentation.Models/Models/Notification.cs)  
**Base type:** `BaseEntity`

## Chức năng

Nội dung thông báo phát cho một hoặc nhiều người dùng.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `ActionUrl` | `ActionUrl` | `string` | `varchar(1000)` | Có | — | URL hành động. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `Content` | `Content` | `string` | `text` | Không | — | Nội dung. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `EntityId` | `EntityId` | `int?` | `integer` | Có | — | Id entity tham chiếu. |
| `EntityType` | `EntityType` | `string` | `varchar(50)` | Có | — | Loại entity tham chiếu. |
| `EventKey` | `EventKey` | `string` | `varchar(200)` | Có | — | Khóa sự kiện chống tạo trùng. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `IsGlobal` | `IsGlobal` | `bool` | `boolean` | Không | — | Thông báo toàn hệ thống. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `NotificationTypeId` | `NotificationTypeId` | `int` | `integer` | Không | — | Loại thông báo. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `TemplateData` | `TemplateData` | `string` | `jsonb` | Có | — | Dữ liệu template JSON. |
| `Title` | `Title` | `string` | `varchar(500)` | Không | — | Tiêu đề. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `NotificationTypeId` | `CAT_NotificationTypes` | `Id` | `NotificationType` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_Notifications_CreatedAt` | `CreatedAt` | Không | — |
| `IX_Notifications_EventKey` | `EventKey` | Có | — |
| `IX_Notifications_NotificationTypeId` | `NotificationTypeId` | Không | — |
| `IX_Notifications_EntityType_EntityId` | `EntityType, EntityId` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
