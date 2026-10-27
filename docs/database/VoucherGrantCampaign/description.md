# VoucherGrantCampaign

**Bảng:** `VoucherGrantCampaigns`  
**Entity source:** [`VoucherGrantCampaign.cs`](../../../Presentation.Models/Models/Core/VoucherGrantCampaign.cs)  
**Base type:** `BaseEntity`

## Chức năng

Một đợt cấp voucher cụ thể và rule JSON do admin/maintainer khởi tạo.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `BusinessStatus` | `BusinessStatus` | `BusinessStatus` | `integer` | Không | `Draft (0)` | `Draft` là khởi tạo, `Published` là đã hoàn thành. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `Rules` | `Rules` | `string` | `jsonb` | Không | — | Rule JSON. |
| `RulesVersion` | `RulesVersion` | `int` | `integer` | Không | — | Phiên bản rule. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |
| `UpdatedBy` | `UpdatedBy` | `string` | `varchar(36)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `VoucherId` | `VoucherId` | `int` | `integer` | Không | — | Voucher liên quan. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `VoucherId` | `Vouchers` | `Id` | `Voucher` | N:1 | `Restrict` |
| `Id` | `VoucherGrantCampaignResults` | `CampaignId` | `Results` | 1:N | `Restrict` |
| `Id` | `UserVouchers` | `GrantCampaignId` | `UserVouchers` | 1:N | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_VoucherGrantCampaigns_Status` | `Status` | Không | — |
| `IX_VoucherGrantCampaigns_BusinessStatus` | `BusinessStatus` | Không | — |
| `IX_VoucherGrantCampaigns_VoucherId` | `VoucherId` | Không | — |

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
