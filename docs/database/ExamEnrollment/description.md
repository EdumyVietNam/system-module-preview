# ExamEnrollment

**Bảng:** `ExamEnrollments`  
**Entity source:** [`ExamEnrollment.cs`](../../../Presentation.Models/Models/Core/ExamEnrollment.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Ghi danh đề thi bán lẻ.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `UserId` | `UserId` | `string` | `varchar(36)` | Không | — | Người dùng liên quan. |
| `ExamId` | `ExamId` | `int` | `integer` | Không | — | Đề thi liên quan. |
| `EnrolledAt` | `EnrolledAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm ghi danh. |
| `PaymentOrderId` | `PaymentOrderId` | `int?` | `integer` | Có | — | Đơn thanh toán liên quan. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |

**Primary key:** `UserId, ExamId`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `ExamId` | `Exams` | `Id` | `Exam` | N:1 | `Cascade` |
| `PaymentOrderId` | `PaymentOrders` | `Id` | `PaymentOrder` | N:1 | `SetNull` |
| `UserId` | `AspNetUsers` | `Id` | `User` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_ExamEnrollments_ExamId` | `ExamId` | Không | — |
| `IX_ExamEnrollments_PaymentOrderId` | `PaymentOrderId` | Không | — |
| `IX_ExamEnrollments_Status` | `Status` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
