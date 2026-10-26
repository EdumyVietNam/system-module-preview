# VoucherGrantRecipient

**Bảng:** `VoucherGrantRecipients`  
**Entity source:** [`VoucherGrantRecipient.cs`](../../../Presentation.Models/Models/Core/VoucherGrantRecipient.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Snapshot điều kiện và kết quả xử lý từng recipient.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `RunId` | `RunId` | `int` | `integer` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |
| `AttemptCount` | `AttemptCount` | `int` | `integer` | Không | — | Số lần thử. |
| `CertificateCount` | `CertificateCount` | `int` | `integer` | Không | — | Số chứng chỉ. |
| `EnrolledCourses` | `EnrolledCourses` | `int` | `integer` | Không | — | Số khóa đã ghi danh. |
| `EnrolledExams` | `EnrolledExams` | `int` | `integer` | Không | — | Số đề đã ghi danh. |
| `EnrolledProductsTotal` | `EnrolledProductsTotal` | `int` | `integer` | Không | — | Tổng sản phẩm đã ghi danh. |
| `GrantedAt` | `GrantedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cấp. |
| `NextAttemptAt` | `NextAttemptAt` | `DateTime?` | `timestamp with time zone` | Có | — | Lần thử kế tiếp. |
| `PaidAmount` | `PaidAmount` | `decimal` | `numeric(18,2)` | Không | — | Tổng tiền đã trả. |
| `PublishedCourses` | `PublishedCourses` | `int` | `integer` | Không | — | Số khóa đã xuất bản. |
| `PublishedExams` | `PublishedExams` | `int` | `integer` | Không | — | Số đề đã xuất bản. |
| `PublishedProductsTotal` | `PublishedProductsTotal` | `int` | `integer` | Không | — | Tổng sản phẩm đã xuất bản. |
| `ReasonCode` | `ReasonCode` | `string` | `varchar(100)` | Có | — | Mã lý do. |
| `Status` | `Status` | `VoucherGrantRecipientStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |

**Primary key:** `RunId, UserId`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `RunId` | `VoucherGrantRuns` | `Id` | `Run` | N:1 | `Restrict` |
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_VoucherGrantRecipients_UserId` | `UserId` | Không | — |
| `IX_VoucherGrantRecipients_Status_NextAttemptAt_RunId` | `Status, NextAttemptAt, RunId` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261023025120_AddVoucherGrantSchema`
