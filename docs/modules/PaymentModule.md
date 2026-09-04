# PaymentModule — Business Design Document

> **Phiên bản:** 2.0.0
> **Trạng thái:** Implemented
> **Cập nhật lần cuối:** 2026-09-04
> **ORM:** Entity Framework Core 8 + Npgsql (PostgreSQL)
> **Database:** `edumy-core-master` (dùng chung toàn hệ thống — do SystemManagementModule quản lý migration)
> **DI Container:** Autofac (assembly scanning)
> **Payment Gateway:** SePay (HMAC-SHA256 webhook + VietQR)

---

## Mục lục

1. [Overview](#1-overview)
2. [Kiến trúc](#2-kiến-trúc)
3. [Business Flow](#3-business-flow)
4. [Data Model](#4-data-model)
5. [API Endpoints](#5-api-endpoints)
6. [Webhook Security — Hàng rào 3 lớp](#6-webhook-security--hàng-rào-3-lớp)
7. [Business Rules](#7-business-rules)
8. [Status & State Machines](#8-status--state-machines)
9. [DI Registration](#9-di-registration)
10. [Deployment](#10-deployment)
11. [Known Limitations & Roadmap](#11-known-limitations--roadmap)

---

## 1. Overview

### 1.1 Mục đích

**PaymentModule** là module chịu trách nhiệm toàn bộ **vòng đời giao dịch thanh toán** trên nền tảng Edumy:

- **Khởi tạo đơn hàng** từ giỏ hàng (Enrollment/ExamEnrollment có `Status = InActive`)
- **Sinh mã QR VietQR** (NAPAS compatible) để khách hàng quét chuyển khoản
- **Nhận webhook từ SePay** (IPN) — xác thực HMAC-SHA256, chống replay
- **Kích hoạt quyền truy cập** khóa học/đề thi cho user khi tiền về
- **Đối soát giao dịch** phục vụ quản trị

### 1.2 Cấu phần cốt lõi

| Cố phần              | Vai trò                                                       |
| -------------------- | ------------------------------------------------------------- |
| **Backend (.NET 8)** | API server, business logic, DB access                         |
| **PostgreSQL**       | Lưu trữ đơn hàng, giao dịch, enrollment                       |
| **SePay**            | Nhận biến động số dư từ MB Bank, bóc tách mã đơn, bắn webhook |
| **VietQR (NAPAS)**   | Sinh mã QR chuẩn ngân hàng, tương thích 100% app ngân hàng    |
| **MB Bank**          | Ngân hàng đích (Mã BIN: `970422`, TK: `0838557433`)           |

### 1.3 Phạm vi

**Trong phạm vi:**

- Tạo đơn thanh toán từ giỏ hàng (`Enrollment` / `ExamEnrollment` có `Status = InActive`)
- Áp voucher giảm giá (phần trăm / tiền cố định)
- Tạo/trả QR VietQR
- Nhận & xác thực webhook SePay (HMAC-SHA256 + anti-replay)
- Match webhook → đơn; kích hoạt cart + tiêu voucher
- Tra cứu đơn hàng, trạng thái thanh toán

**Ngoài phạm vi:** rút tiền giảng viên, tỷ lệ ăn chia, đối soát theo kỳ, hoàn tiền tự động, tích hợp gateway khác

---

## 2. Kiến trúc

### 2.1 Sơ đồ phân lớp

```
Presentation.Payment.API     (Controllers, Middleware, Program.cs)
        │
Presentation.Services       (EntityServices<T> base + 9 service implementations)
        │
Presentation.Repository     (Repository<T> base + 9 repository implementations)
        │
Presentation.Context        (ApplicationDbContext — map bảng dùng chung DB)
        │
Presentation.Models         (Entity, DTO, ViewModel, Configuration)
        │
Presentation.Common         (Enum, Helpers: VietQrUrlBuilder, OrderCodeGenerator)
        │
CommonLibrary               (ReferenceChecker — generic FK checker)
```

### 2.2 Quy tắc

- **PaymentModule KHÔNG tạo migration** — chỉ map lại các bảng do SystemManagementModule quản lý
- Business logic sống chủ yếu trong **Controllers** (pattern generic repository + EntityServices)
- Autofac auto-scans assembly → tự động register Repository/Service không cần khai báo thủ công

---

## 3. Business Flow

### 3.1 Giai đoạn 1: Khởi tạo đơn hàng & Sinh mã QR

```
Frontend                     Backend (PaymentOrderController)
   │                                │
   │  POST /PaymentOrder/create     │
   │  { items, voucherCode }        │
   │ ──────────────────────────────>│
   │                                │ 1. Trích xuất UserId từ JWT
   │                                │ 2. LoadCartItems(): kiểm tra
   │                                │    Enrollment/ExamEnrollment
   │                                │    Status == InActive
   │                                │ 3. Validate Voucher (nếu có):
   │                                │    - Tồn tại, Active, hiệu lực
   │                                │    - Chưa dùng hết
   │                                │    - User sở hữu
   │                                │ 4. Tính SubTotal (dùng PromotionPrice nếu có)
   │                                │ 5. Tính TotalAmount = SubTotal - Discount
   │                                │ 6. Sinh PaymentCode (EDY + timestamp + random)
   │                                │ 7. Mở DB Transaction:
   │                                │    a. Lưu PaymentOrder (Pending)
   │                                │    b. Link Enrollment/ExamEnrollment → PaymentOrderId
   │                                │    c. Tiêu voucher (IsUsed=true, CurrentUsage+1)
   │                                │    d. Build QrUrl (VietQR API)
   │                                │    e. COMMIT
   │  { PaymentOrderVM + QrUrl }    │
   │<──────────────────────────────│
```

### 3.2 Giai đoạn 2: Thanh toán & Bóc tách dữ liệu

```
Khách hàng quét QR → App Ngân hàng → Chuyển khoản tới MB Bank
                                         │
                                    SePay nhận biến động số dư
                                         │
                                    SePay quét nội dung (tiền tố EDY)
                                    → Bóc tách PaymentCode + Số tiền
```

### 3.3 Giai đoạn 3: Xác thực Webhook (SePay → SepayController)

SePay POST webhook về `/payment-module/api/v2/Sepay/ipn`:

```
1. Đọc raw body (MemoryStream → byte[]) — bảo toàn encoding
2. Đọc header X-SePay-Timestamp → anti-replay (reject nếu lệch > 5 phút)
3. Đọc header X-SePay-Signature (sha256={hex})
4. Compute HMAC-SHA256(secretKey, "{timestamp}.{rawBody}")
5. So sánh chữ ký → nếu sai → HTTP 400
6. Parse JSON payload
7. Validate AccountNumber khớp cấu hình
8. Chỉ xử lý TransferType == "in"
```

### 3.4 Giai đoạn 4: Xử lý nghiệp vụ & Cập nhật trạng thái

```
SepayController.ReceiveWebhook():
   │
   │ 1. CHỐNG TRÙNG: GatewayTransactionId đã tồn tại?
   │    → Có → Trả 200 (Duplicate, bỏ qua)
   │
   │ 2. TÌM ĐƠN: PaymentOrder.Code == payload.Code
   │    → Không tìm thấy → Trả OK (Invalid order code)
   │
   │ 3. KIỂM TRA TRẠNG THÁI: Đơn đã Paid?
   │    → Rồi → Trả OK (Order already paid)
   │
   │ 4. ĐỐI SOÁT SỐ TIỀN: TransferAmount == TotalAmount?
   │    → Không khớp → Trả OK (Amount mismatch)
   │
   │ 5. MỞ DB TRANSACTION:
   │    a. Activation: Enrollment/ExamEnrollment → Status = Active
   │    b. Cập nhật PaymentOrder → Paid, PaidAt = now
   │    c. Tạo PaymentTransaction (audit trail)
   │    d. COMMIT
   │
   │ 6. Trả 200 OK cho SePay
```

---

## 4. Data Model

### 4.1 Các bảng chính

#### PaymentOrder (`PaymentOrders`)

| Field            | Type                       | Ghi chú                                     |
| ---------------- | -------------------------- | ------------------------------------------- |
| `Id`             | int PK                     | Auto-increment (từ BaseEntity)              |
| `Code`           | varchar(50) **UNIQUE**     | PaymentCode (VD: `EDY20260904123045A3B7K2`) |
| `UserId`         | varchar(36) FK→AspNetUsers | Chủ đơn (Restrict)                          |
| `SubTotal`       | decimal(18,2)              | Tổng trước giảm giá                         |
| `DiscountAmount` | decimal(18,2)              | Số tiền giảm                                |
| `TotalAmount`    | decimal(18,2)              | Số tiền phải trả                            |
| `VoucherId`      | int? FK→Vouchers           | Voucher áp dụng (SetNull)                   |
| `OrderStatus`    | int                        | Enum OrderStatus                            |
| `AccountNumber`  | varchar(50)                | Số tài khoản trong QR                       |
| `BankName`       | varchar(50)                | Ngân hàng trong QR                          |
| `QrUrl`          | varchar(1000)              | URL ảnh QR VietQR                           |
| `ExpiredAt`      | timestamp?                 | Hạn đơn                                     |
| `PaidAt`         | timestamp?                 | Thời điểm Paid                              |
| `CancelledAt`    | timestamp?                 | Thời điểm hủy                               |
| `CreatedAt`      | timestamp                  | UTC                                         |
| `CreatedBy`      | varchar(255)               | UserId tạo                                  |
| `Status`         | int                        | GeneralStatus                               |

Navigation: `User`, `Voucher`, `Transactions` (1-N), `Enrollments` (1-N), `ExamEnrollments` (1-N)

#### PaymentTransaction (`PaymentTransactions`)

| Field                  | Type                   | Ghi chú                       |
| ---------------------- | ---------------------- | ----------------------------- |
| `Id`                   | int PK                 | Auto-increment                |
| `PaymentOrderId`       | int? FK→PaymentOrders  | Đơn match được (SetNull)      |
| `GatewayTransactionId` | varchar(50) **UNIQUE** | ID từ SePay                   |
| `Gateway`              | varchar(50)            | Ngân hàng                     |
| `AccountNumber`        | varchar(50)            | TK nhận                       |
| `SubAccount`           | varchar(50)            | TK ảo (nếu có)                |
| `PaymentCode`          | varchar(100)           | Mã thanh toán bóc tách        |
| `Content`              | varchar(500)           | Nội dung chuyển khoản         |
| `TransferType`         | varchar(10)            | `in` / `out`                  |
| `TransferAmount`       | decimal(18,2)          | Số tiền                       |
| `ReferenceCode`        | varchar(100)           | Mã tham chiếu NH              |
| `TransactionDate`      | timestamp?             | Thời điểm GD NH               |
| `RawPayload`           | text                   | Toàn bộ JSON webhook          |
| `ProcessStatus`        | int                    | Enum TransactionProcessStatus |
| `ProcessedAt`          | timestamp?             | Thời điểm xử lý               |

#### Enrollment (`Enrollments`) — Bảng join, **không kế thừa BaseEntity**

| Field            | Type           | Ghi chú                                |
| ---------------- | -------------- | -------------------------------------- |
| `UserId`         | varchar(36) FK | Restrict                               |
| `CourseId`       | int FK         | Restrict                               |
| `EnrolledAt`     | timestamp      |                                        |
| `CompletedAt`    | timestamp?     |                                        |
| `Progress`       | decimal(5,2)   |                                        |
| `Status`         | int            | InActive=giỏ hàng, Active=đã kích hoạt |
| `PaymentOrderId` | int? FK        | SetNull                                |

**Composite PK:** `(UserId, CourseId)` — cấu hình trong OnModelCreating

#### ExamEnrollment (`ExamEnrollments`) — Bảng join, **không kế thừa BaseEntity**

| Field            | Type           | Ghi chú         |
| ---------------- | -------------- | --------------- |
| `UserId`         | varchar(36) FK | Restrict        |
| `ExamId`         | int FK         | Restrict        |
| `EnrolledAt`     | timestamp      |                 |
| `Status`         | int            | InActive/Active |
| `PaymentOrderId` | int? FK        | SetNull         |

**Composite PK:** `(UserId, ExamId)` — cấu hình trong OnModelCreating

#### UserVoucher (`UserVouchers`) — Bảng join, **không kế thừa BaseEntity**

| Field            | Type           | Ghi chú          |
| ---------------- | -------------- | ---------------- |
| `UserId`         | varchar(36) FK | Restrict         |
| `VoucherId`      | int FK         | Cascade          |
| `ExpireAt`       | timestamp?     | Hạn dùng cá nhân |
| `IsUsed`         | boolean        | Đã dùng          |
| `UsedAt`         | timestamp?     |                  |
| `PaymentOrderId` | int? FK        | SetNull          |
| `CreatedAt`      | timestamp      |                  |

**Composite PK:** `(UserId, VoucherId)` — cấu hình trong OnModelCreating

#### Voucher (`Vouchers`) — Kế thừa BaseEntity

| Field           | Type                    | Ghi chú                 |
| --------------- | ----------------------- | ----------------------- |
| `Id`            | int PK                  | Auto-increment          |
| `Code`          | varchar(50) **UNIQUE**  | Mã voucher              |
| `VoucherTypeId` | int FK→CAT_VoucherTypes | Loại voucher (Restrict) |
| `DiscountType`  | int                     | 0=% , 1=tiền cố định    |
| `DiscountValue` | decimal(18,2)           | Giá trị giảm            |
| `Condition`     | text?                   | Điều kiện (JSON)        |
| `MaxUsage`      | int                     | 0 = không giới hạn      |
| `CurrentUsage`  | int                     | Đã dùng                 |
| `StartDate`     | timestamp?              | Bắt đầu hiệu lực        |
| `EndDate`       | timestamp?              | Kết thúc hiệu lực       |
| `Status`        | int                     | GeneralStatus           |

#### Course (`Courses`) — Kế thừa BaseEntity (map từ SystemManagementModule)

| Field            | Type                           | Ghi chú                                |
| ---------------- | ------------------------------ | -------------------------------------- |
| `Id`             | int PK                         |                                        |
| `Title`          | varchar(255)                   |                                        |
| `Price`          | decimal(18,2)                  | Giá gốc                                |
| `PromotionPrice` | decimal?                       | Giá khuyến mãi (dùng để tính SubTotal) |
| `CourseTypeId`   | int                            |                                        |
| `CreatorId`      | varchar(36) FK→ApplicationUser |                                        |
| `BusinessStatus` | int                            | Draft/Published/Archived               |

#### Exam (`Exams`) — Kế thừa BaseEntity (map từ SystemManagementModule)

| Field            | Type                           | Ghi chú               |
| ---------------- | ------------------------------ | --------------------- |
| `Id`             | int PK                         |                       |
| `Title`          | varchar(255)                   |                       |
| `CourseId`       | int? FK→Course                 | null = đề thi độc lập |
| `Price`          | decimal(18,2)                  |                       |
| `PromotionPrice` | decimal?                       | Giá khuyến mãi        |
| `CreatorId`      | varchar(36) FK→ApplicationUser |                       |
| `BusinessStatus` | int                            |                       |

### 4.2 Sơ đồ quan hệ

```
ApplicationUser (AspNetUsers)
   ├── 1──N PaymentOrder (UserId)
   ├── 1──N Enrollment (UserId)
   ├── 1──N ExamEnrollment (UserId)
   └── 1──N UserVoucher (UserId)

PaymentOrder ──1──N── PaymentTransaction (PaymentOrderId)
PaymentOrder ──1──N── Enrollment (PaymentOrderId)
PaymentOrder ──1──N── ExamEnrollment (PaymentOrderId)
PaymentOrder ──N──1── Voucher (VoucherId)
Voucher ──N──1── CAT_VoucherType (VoucherTypeId)
Voucher ──1──N── UserVoucher (VoucherId)

Course ──1──N── Exam (CourseId)
```

### 4.3 Enums

```csharp
public enum OrderStatus
{
    Pending = 0, Paid = 1, Failed = 2, Cancelled = 3, Expired = 4
}

public enum TransactionProcessStatus
{
    Pending = 0, Matched = 1, Unmatched = 2, AmountMismatch = 3, Duplicate = 4, Ignored = 5
}

public enum GeneralStatus
{
    Deleted = -1, InActive = 0, Active = 1
}

public enum OrderItemType
{
    Course = 0, Exam = 1
}

public enum BusinessStatus
{
    Draft = 0, Published = 1, Archived = 2
}
```

---

## 5. API Endpoints

> **Base prefix:** `payment-module/api/v2`
> **Envelope:** `ResultModel { success: bool, data/error: ... }` (ReturnResponseAttribute)

| #   | Method | Route                                       | Auth               | Mô tả               |
| --- | ------ | ------------------------------------------- | ------------------ | ------------------- |
| 1   | POST   | `PaymentOrder/create`                       | JWT                | Tạo đơn thanh toán  |
| 2   | GET    | `PaymentOrder/GetOrderByCode/{code}`        | JWT                | Xem đơn theo mã     |
| 3   | GET    | `PaymentOrder/GetPaymentOrderStatus/{code}` | JWT                | Poll trạng thái đơn |
| 4   | POST   | `Sepay/ipn`                                 | **AllowAnonymous** | Webhook SePay (IPN) |
| 5   | GET    | `/health`                                   | **AllowAnonymous** | Health check        |

### 5.1 POST `PaymentOrder/create` — Tạo đơn

**Request:**

```json
{
    "items": [
        { "itemType": "Course", "itemId": 12 },
        { "itemType": "Exam", "itemId": 5 }
    ],
    "voucherCode": "EDU10OFF" // optional
}
```

**Response 200:**

```json
{
    "success": true,
    "data": {
        "id": 1001,
        "paymentCode": "EDY20260904123045A3B7K2",
        "subTotal": 300000.0,
        "discountAmount": 30000.0,
        "totalAmount": 270000.0,
        "voucherId": 3,
        "orderStatus": "Pending",
        "accountNumber": "0838557433",
        "bankName": "MB",
        "qrUrl": "https://img.vietqr.io/image/MB-0838557433-compact.png?amount=270000&addInfo=EDY20260904123045A3B7K2&accountName=",
        "expiredAt": "2026-09-04T12:45:45Z",
        "createdAt": "2026-09-04T12:30:45Z"
    }
}
```

**Validation:**

- Items không rỗng, mỗi item có `itemType ∈ {Course, Exam}` và `itemId > 0`
- Items phải có Enrollment/ExamEnrollment `Status == InActive` (chưa mua)
- Nếu có voucherCode: voucher tồn tại, Active, hiệu lực, chưa dùng hết, user sở hữu
- `TotalAmount > 0` sau khi trừ discount

### 5.2 GET `PaymentOrder/GetOrderByCode/{code}` — Xem đơn

**Response 200:**

```json
{
    "success": true,
    "data": {
        "id": 1001,
        "paymentCode": "EDY20260904123045A3B7K2",
        "subTotal": 300000.0,
        "discountAmount": 30000.0,
        "totalAmount": 270000.0,
        "orderStatus": "Paid",
        "paidAt": "2026-09-04T12:32:00Z",
        "expiredAt": null,
        "qrUrl": "https://...",
        "createdAt": "2026-09-04T12:30:45Z"
    }
}
```

### 5.3 GET `PaymentOrder/GetPaymentOrderStatus/{code}` — Poll trạng thái

Tự động đánh dấu Expired nếu `ExpiredAt < now` và status là `Pending`.

**Response 200:**

```json
{
    "success": true,
    "data": {
        "orderStatus": "Paid"
    }
}
```

### 5.4 POST `Sepay/ipn` — Webhook SePay

**Headers:**

- `X-SePay-Signature`: `sha256={hex_hmac}`
- `X-SePay-Timestamp`: Unix timestamp (seconds)

**Request body (JSON từ SePay):**

```json
{
    "id": 1680190835933,
    "gateway": "MBBank",
    "transactionDate": "2026-09-04 12:31:11",
    "accountNumber": "0838557433",
    "subAccount": "",
    "code": "EDY20260904123045A3B7K2",
    "content": "Chuyen tien",
    "transferType": "in",
    "transferAmount": 270000,
    "accumulated": 270000,
    "referenceCode": "VCLV8RXW",
    "description": ""
}
```

**Response 200 (luôn trả 200 khi đã xử lý):**

```json
{ "success": true, "message": "Webhook processed successfully" }
```

Các trường hợp khác:

- Duplicate webhook → `{ "success": true, "message": "Duplicate webhook ignored" }`
- Không tìm thấy đơn → `{ "success": false, "message": "Invalid order code" }`
- Số tiền không khớp → `{ "success": false, "message": "Amount mismatch" }`
- Sai chữ ký → HTTP 400 `{ "success": false, "message": "Invalid signature" }`
- Timestamp hết hạn → HTTP 400 `{ "success": false, "message": "Request expired" }`

---

## 6. Webhook Security — Hàng rào 3 lớp

### Lớp 1: Bảo toàn luồng dữ liệu (Raw Stream)

```
Request.Body → MemoryStream → byte[] (rawBytes)
→ Encoding.UTF8.GetString(rawBytes) → rawBody (string)
```

Sao chép trực tiếp byte[], ngăn sai lệch encoding so với việc đọc qua string.

### Lớp 2: Chống Replay Attack

```
Đọc header X-SePay-Timestamp (Unix seconds)
→ Tính drift = |DateTimeOffset.UtcNow - timestamp|
→ Nếu drift > 300s (5 phút) → REJECT
```

### Lớp 3: Xác thực chữ ký HMAC-SHA256

Theo [SePay Developer Docs](https://developer.sepay.vn/en/sepay-webhooks/xac-thuc):

```
1. Cắt tiền tố "sha256=" từ X-SePay-Signature
2. SecretKey từ appsettings (SePay:SecretKey)
3. Compute: HMAC-SHA256(SecretKey, "{timestamp}.{rawBody}")
4. Convert sang hex lowercase
5. So sánh với signature nhận được
6. Nếu khớp → request hợp lệ từ SePay, không bị can thiệp
```

---

## 7. Business Rules

| #     | Quy tắc                      | Chi tiết                                                                                                      |
| ----- | ---------------------------- | ------------------------------------------------------------------------------------------------------------- |
| BR-01 | PaymentCode duy nhất         | Format: `{prefix}{yyyyMMddHHmmss}{6 ký tự random}` (VD: `EDY20260904123045A3B7K2`). Unique index trên DB      |
| BR-02 | Thời hạn đơn                 | `ExpiredAt = CreatedAt + PaymentExpiryMinutes` (mặc định 15 phút)                                             |
| BR-03 | Match theo PaymentCode       | Webhook match khi: `Code == PaymentOrder.Code` AND `OrderStatus == Pending`                                   |
| BR-04 | Điều kiện thành công         | Đơn Paid khi: tìm thấy đơn, `TransferType == "in"`, `TransferAmount == TotalAmount`                           |
| BR-05 | Voucher — tồn tại & hiệu lực | `Status = Active`, trong khoảng `StartDate`–`EndDate`                                                         |
| BR-06 | Voucher — chưa dùng hết      | `CurrentUsage < MaxUsage` (nếu `MaxUsage > 0`)                                                                |
| BR-07 | Voucher — quyền sở hữu       | `UserVoucher` của chính user, `IsUsed == false`, chưa quá `ExpireAt`                                          |
| BR-08 | Tính DiscountAmount          | Type 0 (%): `min(SubTotal * DiscountValue / 100, SubTotal)`; Type 1 (cố định): `min(DiscountValue, SubTotal)` |
| BR-09 | TotalAmount                  | `TotalAmount = SubTotal - DiscountAmount`, luôn `>= 0`                                                        |
| BR-10 | Tiêu voucher                 | `UserVoucher.IsUsed = true`, `PaymentOrderId = order.Id`, `Voucher.CurrentUsage += 1` — cùng transaction      |
| BR-11 | Dedup webhook                | `GatewayTransactionId` unique. Trùng → bỏ qua, trả 200                                                        |
| BR-12 | Chống match nhiều lần        | Đơn `Paid`/`Cancelled`/`Expired` không match lại                                                              |
| BR-13 | Chủ quyền dữ liệu            | User chỉ xem đơn của mình. `LoadCartItems()` kiểm tra `UserId`                                                |
| BR-14 | ACID                         | Match + activation nằm trong 1 DB transaction; lỗi → rollback                                                 |
| BR-15 | Giá tính SubTotal            | Dùng `PromotionPrice` nếu có, không thì dùng `Price`. Chỉ tính items có `Price > 0`                           |
| BR-16 | QR code content              | `addInfo` trong QR là PaymentCode, được loại bỏ dấu tiếng Việt và URL-encode                                  |

---

## 8. Status & State Machines

### 8.1 PaymentOrder.OrderStatus

```
                    +-----------------+
                    |    Pending      |  ← đơn vừa tạo, chờ chuyển khoản
                    +--------+--------+
                             |
          +------------------+------------------+-----------------+
          |                  |                  |                 |
    Paid (match OK)   Expired (hết hạn)   Cancelled (user hủy)   Failed (dự phòng)
          |                  |
   kích hoạt cart      (chưa triển khai
   (Enrollment Active)  hoàn voucher)
```

### 8.2 PaymentTransaction.ProcessStatus

```
                  +-----------+
   webhook đến -->|  Pending  |--> Match OK --> Matched
                  +-----+-----+--> Không tìm đơn --> Unmatched
                        |       --> TransferType != "in" --> Ignored
                        |       --> TransferAmount != Total --> AmountMismatch
                        |       --> GatewayTransactionId trùng --> Duplicate
```

### 8.3 Enrollment/ExamEnrollment.Status

- `InActive (0)` = giỏ hàng (chưa thanh toán)
- `Active (1)` = đã kích hoạt (đơn Paid)

---

## 9. DI Registration

### 9.1 Autofac Modules

| Module             | Vai trò                              | Cách đăng ký                                                           |
| ------------------ | ------------------------------------ | ---------------------------------------------------------------------- |
| `EFModule`         | `HttpContextAccessor`, `MemoryCache` | `RegisterType`                                                         |
| `RepositoryModule` | Tất cả Repository                    | Assembly scan `Presentation.Repository` → `.AsImplementedInterfaces()` |
| `ServicesModule`   | Tất cả Service                       | Assembly scan `Presentation.Services` → `.AsImplementedInterfaces()`   |
| `CommonModule`     | ReferenceChecker, Helpers            | Assembly scan `CommonLibrary` + `Presentation.Common`                  |

### 9.2 MS DI Registration (Program.cs)

| Registration                                | Section                   |
| ------------------------------------------- | ------------------------- |
| `JwtConfiguration`                          | `Jwt`                     |
| `GoogleOAuthConfiguration`                  | `GoogleOAuth`             |
| `InternalApiConfiguration`                  | `InternalApi`             |
| `SePayConfiguration`                        | `SePay`                   |
| `AddDbContext<ApplicationDbContext>`        | PostgreSQL via Npgsql     |
| `AddIdentityCore<ApplicationUser>`          | + Roles + EF stores       |
| `AddAutoMapper`                             | `AutoMapperConfiguration` |
| `AddHttpClient<InternalNotificationClient>` | Timeout 3s                |

### 9.3 9 Repository + 9 Service pairs

| Entity               | Repository                     | Service                     |
| -------------------- | ------------------------------ | --------------------------- |
| `PaymentOrder`       | `PaymentOrderRepository`       | `PaymentOrderService`       |
| `PaymentTransaction` | `PaymentTransactionRepository` | `PaymentTransactionService` |
| `Enrollment`         | `EnrollmentRepository`         | `EnrollmentService`         |
| `ExamEnrollment`     | `ExamEnrollmentRepository`     | `ExamEnrollmentService`     |
| `UserVoucher`        | `UserVoucherRepository`        | `UserVoucherService`        |
| `Voucher`            | `VoucherRepository`            | `VoucherService`            |
| `CAT_VoucherType`    | `VoucherTypeRepository`        | `CatVoucherTypeService`     |
| `Course`             | `CourseRepository`             | `CourseService`             |
| `Exam`               | `ExamRepository`               | `ExamService`               |

---

## 10. Deployment

### 10.1 Docker

- **Base image:** `mcr.microsoft.com/dotnet/aspnet:8.0-alpine`
- **Port:** 5299
- **Health check:** `GET /health` → `{ "status": "healthy", "service": "payment" }`
- **User:** Non-root (`appuser:appgroup`, UID/GID 1001)

### 10.2 CI/CD (GitHub Actions)

| Workflow                  | Trigger                          | Chức năng                                                                         |
| ------------------------- | -------------------------------- | --------------------------------------------------------------------------------- |
| `ci.yaml`                 | Push/PR to `main`                | .NET build + format check + publish artifacts                                     |
| `docker-build.yml`        | Release published                | Multi-arch Docker build → GHCR (`edumyvietnam/edumy-payment`) → GitOps tag update |
| `pr-telegram-notify.yaml` | PR opened/closed on `dev`/`main` | Telegram notification                                                             |
| `release-please.yaml`     | After CI success on `main`       | Auto release PR + automerge + Telegram notify                                     |

### 10.3 Environment Variables

```bash
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:5299
ConnectionStrings__DbConnection=Host=...;Database=edumy-core-master;...
Jwt__SecretKey=...
SePay__SecretKey=...
```

---

## 11. Known Limitations & Roadmap

### 11.1 Hiện tại (v2.0)

- **Business logic sống trong Controllers** — chưa tách thành Service layer riêng (CheckoutService, WebhookService)
- **Chỉ 3 endpoints** — chưa có: tạo đơn admin, danh sách đơn, hủy đơn, CRUD voucher, CRUD transaction
- **Không có background job** auto-expire đơn Pending
- **Không có FluentValidation** — validation inline trong controller
- **Không có reprocess endpoint** cho admin xử lý lại giao dịch
- **Không có pagination/filtering** cho danh sách đơn

### 11.2 Roadmap

| Priority | Feature                        | Mô tả                                                                             |
| -------- | ------------------------------ | --------------------------------------------------------------------------------- |
| P0       | Tách Business Logic → Services | `CheckoutService`, `SePayWebhookService` tách riêng khỏi controller               |
| P1       | Danh sách đơn hàng             | `GET /PaymentOrder` (user) + `GET /PaymentOrder/admin` (admin) với paging, filter |
| P1       | Hủy đơn                        | `POST /PaymentOrder/{id}/cancel` — hoàn voucher                                   |
| P1       | Auto-expire đơn                | Background job mỗi 5 phút chuyển `Pending` quá hạn → `Expired`                    |
| P2       | FluentValidation               | `CreateOrderRequestValidator`, `SePayWebhookValidator`                            |
| P2       | Transaction controller         | Danh sách + chi tiết giao dịch cho admin                                          |
| P2       | Reprocess endpoint             | Admin xử lý lại giao dịch `Unmatched`/`AmountMismatch`                            |
| P3       | Voucher CRUD                   | Controller quản lý voucher cho admin                                              |
| P3       | Webhook interceptor            | Mirror webhook payload về SystemManagementModule qua InternalNotificationClient   |

---

## Phụ lục — Checklist Triển khai

- [x] `SePayConfiguration` + đăng ký `Configure` trong `Program.cs`
- [x] `OrderCodeGenerator` + `VietQrUrlBuilder` (Common/Helpers)
- [x] 9 Repository interfaces + implementations
- [x] 9 Service interfaces + implementations
- [x] `ApplicationDbContext` với đầy đủ `OnModelCreating` (composite keys cho join tables)
- [x] `PaymentOrderController` (create, getByCode, getStatus)
- [x] `SepayController` (webhook IPN với HMAC-SHA256)
- [x] Autofac modules (EF, Repository, Service, Common)
- [x] CI/CD workflows (CI, Docker build, Telegram notify, release-please)
- [ ] Tách Business Logic → Service layer
- [ ] Danh sách đơn hàng + chi tiết (FR-7)
- [ ] Hủy đơn + hoàn voucher (FR-8)
- [ ] Background job auto-expire (FR-9)
- [ ] FluentValidation validators
- [ ] Transaction controller (FR-10)
- [ ] Reprocess endpoint (FR-11)
- [ ] Unit test: AC-1 → AC-11
