# Voucher

**Bảng:** `Vouchers`  
**Entity source:** [`Voucher.cs`](../../../Presentation.Models/Models/Core/Voucher.cs)  
**Base type:** `BaseEntity`

## Chức năng

Chương trình voucher, quota và điều kiện giảm.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `Condition` | `Condition` | `string` | `text` | Có | — | Điều kiện áp dụng. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `CurrentUsage` | `CurrentUsage` | `int` | `integer` | Không | — | Số lượt đã dùng. |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `DiscountType` | `DiscountType` | `int` | `integer` | Không | — | Loại giảm giá. |
| `DiscountValue` | `DiscountValue` | `decimal` | `numeric(18,2)` | Không | — | Giá trị giảm. |
| `EndDate` | `EndDate` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm kết thúc hiệu lực. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `MaxDiscountAmount` | `MaxDiscountAmount` | `decimal?` | `numeric(18,2)` | Có | — | Mức giảm tối đa. |
| `MaxUsage` | `MaxUsage` | `int` | `integer` | Không | — | Hạn mức sử dụng. |
| `MinOrderAmount` | `MinOrderAmount` | `decimal` | `numeric(18,2)` | Không | — | Giá trị đơn tối thiểu. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `ReservedUsage` | `ReservedUsage` | `int` | `integer` | Không | — | Số lượt đang giữ. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `StartDate` | `StartDate` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm bắt đầu hiệu lực. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |
| `VoucherTypeId` | `VoucherTypeId` | `int` | `integer` | Không | — | Thuộc tính nghiệp vụ của entity. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `VoucherTypeId` | `CAT_VoucherTypes` | `Id` | `VoucherType` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_Vouchers_Code` | `Code` | Có | — |
| `IX_Vouchers_Status` | `Status` | Không | — |
| `IX_Vouchers_VoucherTypeId` | `VoucherTypeId` | Không | — |

### Check constraint

| Tên | Điều kiện |
|---|---|
| `CK_Vouchers_MaxDiscountAmount_NonNegative` | `"MaxDiscountAmount" IS NULL OR "MaxDiscountAmount" > 0` |
| `CK_Vouchers_MaxUsage_Quota` | `"MaxUsage" = 0 OR "CurrentUsage" + "ReservedUsage" <= "MaxUsage"` |
| `CK_Vouchers_MinOrderAmount_NonNegative` | `"MinOrderAmount" >= 0` |
| `CK_Vouchers_UsageCounters_NonNegative` | `"CurrentUsage" >= 0 AND "ReservedUsage" >= 0` |

## Ghi chú audit

- Migration còn tạo expression unique index `IX_Vouchers_Code_Normalized` trên `UPPER(BTRIM(Code))`; index này không xuất hiện trong EF snapshot.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
