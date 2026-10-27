# Enrollment

**Bảng:** `Enrollments`  
**Entity source:** [`Enrollment.cs`](../../../Presentation.Models/Models/Core/Enrollment.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Ghi danh người dùng vào khóa học.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |
| `CourseId` | `CourseId` | `int` | `integer` | Không | — | Khóa học liên quan. |
| `CompletedAt` | `CompletedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm hoàn thành. |
| `EnrolledAt` | `EnrolledAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm ghi danh. |
| `IsCertificateIssued` | `IsCertificateIssued` | `bool` | `boolean` | Không | — | Đã cấp chứng chỉ. |
| `PaymentOrderId` | `PaymentOrderId` | `int?` | `integer` | Có | — | Đơn thanh toán liên quan. |
| `Progress` | `Progress` | `decimal` | `numeric(5,2)` | Không | — | Tiến độ. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |

**Primary key:** `UserId, CourseId`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `CourseId` | `Courses` | `Id` | `Course` | N:1 | `Cascade` |
| `PaymentOrderId` | `PaymentOrders` | `Id` | `PaymentOrder` | N:1 | `SetNull` |
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_Enrollments_CourseId` | `CourseId` | Không | — |
| `IX_Enrollments_PaymentOrderId` | `PaymentOrderId` | Không | — |
| `IX_Enrollments_Status` | `Status` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
