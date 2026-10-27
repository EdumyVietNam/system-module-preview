# ApplicationUser

**Bảng:** `AspNetUsers`  
**Entity source:** [`ApplicationUser.cs`](../../../Presentation.Models/Models/ApplicationUser.cs)  
**Base type:** `IdentityUser`

## Chức năng

Mở rộng ASP.NET Identity user với hồ sơ, liên kết catalog và các quan hệ nghiệp vụ.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `string` | `text` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `AccessFailedCount` | `AccessFailedCount` | `int` | `integer` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `Address` | `Address` | `string` | `text` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `AvatarUrl` | `AvatarUrl` | `string` | `text` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `ConcurrencyStamp` | `ConcurrencyStamp` | `string` | `text` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `DateOfBirth` | `DateOfBirth` | `DateTime?` | `timestamp with time zone` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `Email` | `Email` | `string` | `character varying(256)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `EmailConfirmed` | `EmailConfirmed` | `bool` | `boolean` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `FullName` | `FullName` | `string` | `text` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `Gender` | `Gender` | `Gender?` | `smallint` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `GoogleId` | `GoogleId` | `string` | `text` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `LastLoginAt` | `LastLoginAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `LevelId` | `LevelId` | `int?` | `integer` | Có | — | Trình độ/cấp độ. |
| `LockoutEnabled` | `LockoutEnabled` | `bool` | `boolean` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `LockoutEnd` | `LockoutEnd` | `DateTimeOffset?` | `timestamp with time zone` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `NormalizedEmail` | `NormalizedEmail` | `string` | `character varying(256)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `NormalizedUserName` | `NormalizedUserName` | `string` | `character varying(256)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `OccupationId` | `OccupationId` | `int?` | `integer` | Có | — | Ngành nghề liên quan. |
| `PasswordHash` | `PasswordHash` | `string` | `text` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `PhoneNumber` | `PhoneNumber` | `string` | `text` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `PhoneNumberConfirmed` | `PhoneNumberConfirmed` | `bool` | `boolean` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `ProvinceId` | `ProvinceId` | `int?` | `integer` | Có | — | Tỉnh/huyện/xã liên quan. |
| `SecurityStamp` | `SecurityStamp` | `string` | `text` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `TwoFactorEnabled` | `TwoFactorEnabled` | `bool` | `boolean` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |
| `UserName` | `UserName` | `string` | `character varying(256)` | Có | — | Thuộc tính nghiệp vụ của entity. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `LevelId` | `CAT_Levels` | `Id` | `Level` | N:1 | `SetNull` |
| `OccupationId` | `CAT_Occupations` | `Id` | `Occupation` | N:1 | `SetNull` |
| `ProvinceId` | `CAT_Provinces` | `Id` | `Province` | N:1 | `SetNull` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_AspNetUsers_CreatedAt` | `CreatedAt` | Không | — |
| `IX_AspNetUsers_GoogleId` | `GoogleId` | Có | — |
| `IX_AspNetUsers_LevelId` | `LevelId` | Không | — |
| `EmailIndex` | `NormalizedEmail` | Không | — |
| `UserNameIndex` | `NormalizedUserName` | Có | — |
| `IX_AspNetUsers_OccupationId` | `OccupationId` | Không | — |
| `IX_AspNetUsers_ProvinceId` | `ProvinceId` | Không | — |

## Ghi chú audit

- Kế thừa `IdentityUser`; các bảng Identity framework khác được mô tả tập trung trong overview.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
