# VoucherAdminAudit

**Bảng:** `VoucherAdminAudits`  
**Entity source:** [`VoucherAdminAudit.cs`](../../../Presentation.Models/Models/Core/VoucherAdminAudit.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Audit log thao tác quản trị voucher.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `long` | `bigint` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `Action` | `Action` | `string` | `varchar(100)` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `ActorUserId` | `ActorUserId` | `string` | `varchar(36)` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `ChangesJson` | `ChangesJson` | `string` | `jsonb` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `EntityId` | `EntityId` | `int?` | `integer` | Có | — | Id entity tham chiếu. |
| `EntityType` | `EntityType` | `string` | `varchar(100)` | Không | — | Loại entity tham chiếu. |
| `Reason` | `Reason` | `string` | `text` | Có | — | Thuộc tính nghiệp vụ của entity. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

Không có foreign key được cấu hình trong EF model.


## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_VoucherAdminAudits_ActorUserId_CreatedAt` | `ActorUserId, CreatedAt` | Không | — |
| `IX_VoucherAdminAudits_EntityType_EntityId_CreatedAt` | `EntityType, EntityId, CreatedAt` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261023025120_AddVoucherGrantSchema`
