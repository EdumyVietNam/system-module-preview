# VoucherGrantCampaignResult

**Bảng:** `VoucherGrantCampaignResults`  
**Entity source:** [`VoucherGrantCampaignResult.cs`](../../../Presentation.Models/Models/Core/VoucherGrantCampaignResult.cs)

## Chức năng

Lưu kết quả xử lý của từng user trong một đợt cấp voucher.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Ý nghĩa |
|---|---|---|---|---:|---|
| `CampaignId` | `CampaignId` | `int` | `integer` | Không | Đợt cấp voucher. |
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | User được đánh giá. |
| `Status` | `Status` | `VoucherGrantCampaignResultStatus` | `integer` | Không | Pending/Granted/AlreadyGranted/Skipped/Failed. |
| `ReasonCode` | `ReasonCode` | `string?` | `varchar(100)` | Có | Lý do bỏ qua hoặc lỗi. |
| `ProcessedAt` | `ProcessedAt` | `DateTime?` | `timestamp with time zone` | Có | Thời điểm xử lý kết quả. |
| `GrantedAt` | `GrantedAt` | `DateTime?` | `timestamp with time zone` | Có | Thời điểm tạo quyền thành công. |

**Primary key:** `CampaignId, UserId`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `CampaignId` | `VoucherGrantCampaigns` | `Id` | `Campaign` | N:1 | `Restrict` |
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Restrict` |

## Index

| Tên | Cột | Unique |
|---|---|---:|
| `IX_VoucherGrantCampaignResults_Status_CampaignId` | `Status, CampaignId` | Không |
| `IX_VoucherGrantCampaignResults_UserId` | `UserId` | Không |

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
