# VoucherGrantRules

**Bảng:** `VoucherGrantRules`  
**Entity source:** [`VoucherGrantRules.cs`](../../../Presentation.Models/Models/Core/VoucherGrantRules.cs)  
**Base type:** `BaseEntity`

## Chức năng

Bộ điều kiện typed của một campaign cấp voucher. Mỗi campaign có tối đa một row rule thông qua unique `CampaignId`.

## Cột điều kiện

Các range lưu cặp cột `*_Min` và `*_Max`: `EnrolledCourses`, `EnrolledExams`, `EnrolledProductsTotal`, `CertificateCount`, `PublishedCourses`, `PublishedExams` và `PublishedProductsTotal`. Điều kiện `PaidAmount` lưu `Min`, `Max`, `PaidFromUtc` và `PaidToUtc`.

`RulesVersion` lưu phiên bản cấu trúc điều kiện. Các field dùng chung của `BaseEntity` phục vụ audit và soft delete.

## Quan hệ

| FK local | Bảng đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|
| `CampaignId` | `VoucherGrantCampaigns.Id` | `Campaign` | 1:1 | `Restrict` |

## Index

| Tên | Cột | Unique |
|---|---|---:|
| `IX_VoucherGrantRules_CampaignId` | `CampaignId` | Có |
| `IX_VoucherGrantRules_Status` | `Status` | Không |

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/20261027075554_RefactorVoucherGrantRules.cs`
