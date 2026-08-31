# Thiet ke Module System Management

> **Phien ban:** 3.0.0  
> **Trang thai:** Đang phát triển — đã có model + database + generic repository/service + business entities  
> **Cap nhat lan cuoi:** 2026-08-31  
> **Nguoi phu trach:** Quang Nhat Hung
> **Thay doi:** Chuyển MySQL → PostgreSQL, thêm business entities (Payment, Certificate, Comment, Notification, Q&A Chat), seed roles/admin via migration

---

## Muc luc

1. [Quan ly tai lieu](#1-quan-ly-tai-lieu)
2. [Gioi thieu Module](#2-gioi-thieu-module)
3. [Cong nghe su dung](#3-cong-nghe-su-dung)
4. [Tong quan kien truc](#4-tong-quan-kien-truc)
5. [Business Rules](#5-business-rules)
6. [Thiet ke Model](#6-thiet-ke-model)
7. [Thiet ke Database](#7-thiet-ke-database)
8. [Thiet ke API](#8-thiet-ke-api)
9. [Business Flow](#9-business-flow)
10. [Validation](#10-validation)
11. [Permission](#11-permission)
12. [Error Handling](#12-error-handling)
13. [Sequence](#13-sequence)
14. [Thiet ke thu muc](#14-thiet-ke-thu-muc)
15. [Thiet ke Service](#15-thiet-ke-service)
16. [Thiet ke Repository](#16-thiet-ke-repository)
17. [Implementation Notes](#17-implementation-notes)
18. [Open Questions](#18-open-questions)

---

## 1. Quản lý tài liệu

### 1.1 Lịch sử thay đổi

| Version | Ngày       | Tác giả       | Mô tả thay đổi                                                                                                                                                                                                                                                                                               |
| ------- | ---------- | ------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 1.0.0   | 2026-07-08 | Senior BA     | Tạo tài liệu BA cho System Management Module — 13 Shared Catalogs                                                                                                                                                                                                                                            |
| 2.0.0   | 2026-07-08 | Đội kiến trúc | Tái cấu trúc tài liệu: bổ sung kiến trúc, công nghệ, thiết kế thư mục/service/repository, nâng cấp Business Rules, Validation, Permission Matrix. Chuyển format theo chuẩn BA Enterprise.                                                                                                                    |
| 2.1.0   | 2026-07-10 | Senior BA     | Audit database thực tế: phát hiện DB = MySQL (không phải SQL Server), sửa column types (text→longtext, bit→tinyint(1), datetime→datetime(6)), ghi nhận chưa có bảng catalog nào tồn tại, bổ sung mục 7.3 Actual Database Audit                                                                               |
| 2.2.0   | 2026-07-12 | Đội kiến trúc | Audit & redesign entity: consolidate BaseEntity (Code, Name, Description, IsDefault, SortOrder), đổi FK tree về ParentId, thêm Fluent API indexes/delete behaviors, tạo migration InitialCreate, apply DB thành công                                                                                         |
| 3.0.0   | 2026-08-31 | Đội kiến trúc | Chuyển MySQL → PostgreSQL (Npgsql), thêm business entities (PaymentOrder, PaymentTransaction, Certificate, CourseComment, ExamComment), enums (BusinessStatus, OrderStatus, TransactionProcessStatus), hệ thống Notification (3 bảng), Q&A Chat (Conversation + ChatMessage), seed Roles/Admin via migration |

### 1.2 Người review

ok

### 1.3 Tài liệu tham khảo

| Tài liệu                       | Mô tả                                                         |
| ------------------------------ | ------------------------------------------------------------- |
| EntityStandards.md             | Chuẩn thiết kế entity toàn hệ thống                           |
| AuthenticationModule.md        | Module xác thực — format template cho tài liệu này            |
| API Standards.md               | Chuẩn thiết kế API chung                                      |
| Database Naming Conventions.md | Chuẩn đặt tên database                                        |
| `docs/database/overview.md`    | Chi tiết database: tables, indexes, migrations, CRUD examples |

---

## 2. Giới thiệu Module

### 2.1 Module Description

**System Management Module** chịu trách nhiệm quản lý toàn bộ danh mục dùng chung (Shared Master Data / Catalogs) của hệ thống LMS Edumy.

Đây là module nền tảng — các module nghiệp vụ khác tham chiếu dữ liệu từ module này để đảm bảo tính thống nhất dữ liệu toàn hệ thống.

### 2.2 Business Goal

- Cung cấp kho dữ liệu danh mục chuẩn hóa, dùng chung cho toàn hệ thống.
- Đảm bảo mỗi danh mục chỉ được quản lý tập trung tại một nơi duy nhất (Single Source of Truth).
- Cho phép các module khác tham chiếu (Read + Reference) mà không được tự ý tạo/sửa/xóa.
- Hỗ trợ phân quyền truy xuất theo vai trò.

### 2.3 Scope

- Quản lý CRUD + Search + Filter + Sort + Paging cho **13 danh mục** Shared Catalog.
- Soft Delete (Enable/Disable) cho tất cả danh mục.
- Import/Export dữ liệu danh mục.
- Bulk Delete, Restore.
- Audit Log (ghi lại ai tạo/sửa/xóa).
- Reference Check (không cho xóa nếu đang được tham chiếu).

### 2.4 Out of Scope

- Quản lý cấu hình hệ thống (SMTP, Redis, JWT, v.v.).
- Quản lý người dùng, role, permission (do module Authentication quản lý).
- Quản lý module cụ thể (Course, Lesson, Exam, v.v.).
- Import/Export file vật lý (chỉ thiết kế contract, không implement file service).
- Audit Log chi tiết (chỉ ghi CreatedBy, không log chi tiết từng field thay đổi).

### 2.5 Dependencies

| Module         | Kiểu quan hệ | Ghi chú                                                      |
| -------------- | ------------ | ------------------------------------------------------------ |
| Authentication | Bắt buộc     | Xác thực JWT cho tất cả API                                  |
| Course         | Tham chiếu   | CatalogCourseCategories, CatalogCourseTypes, CatalogLevels   |
| Lesson         | Tham chiếu   | CatalogSubjectCategories                                     |
| Document       | Tham chiếu   | CatalogDocumentTypes, CatalogDocumentCategories              |
| Exam           | Tham chiếu   | CatalogExamCategories                                        |
| Quiz           | Tham chiếu   | CatalogSubjectCategories                                     |
| Voucher        | Tham chiếu   | CatalogVoucherTypes                                          |
| Instructor     | Tham chiếu   | CatalogOccupations, CatalogInstructorApplicationRequirements |
| Certificate    | Tham chiếu   | CatalogLevels                                                |
| Order          | Tham chiếu   | CatalogVoucherTypes                                          |

### 2.6 Glossary

| Thuật ngữ              | Định nghĩa                                                |
| ---------------------- | --------------------------------------------------------- |
| **Catalog**            | Danh mục dùng chung, là tập dữ liệu master được chuẩn hóa |
| **Shared Master Data** | Dữ liệu gốc dùng chung, được quản lý tập trung            |
| **Soft Delete**        | Xóa mềm — chỉ set Status = Deleted (-1), không xóa vật lý |
| **Reference Check**    | Kiểm tra ràng buộc tham chiếu trước khi xóa               |
| **Bulk Delete**        | Xóa nhiều bản ghi cùng lúc                                |
| **IsDefault**          | Đánh dấu bản ghi mặc định (ưu tiên khi dropdown)          |
| **Sort Order**         | Thứ tự hiển thị (tăng dần)                                |

### 2.7 Assumptions

1. Tất cả catalog entity đều kế thừa `BaseEntity` (Id, Code, Name, Description, IsDefault, SortOrder, CreatedAt, CreatedBy, Status) — **đã implement**.
2. Mỗi catalog có trường `Code` là duy nhất (Unique), dùng để tham chiếu — **đã implement (Fluent API unique index)**.
3. Mỗi catalog có trường `Name` để hiển thị, không unique — **đã implement (index thường cho search)**.
4. Soft Delete được áp dụng cho tất cả catalog — **đã implement qua Status field**.
5. Module khác chỉ được **đọc + tham chiếu**, không được ghi vào catalog của module này — _chưa implement guard_.
6. API response được bọc trong `ResultModel` (Success, Error, Data) — **đã implement qua `ReturnResponseAttribute` + `ApiExceptionFilterAttribute`**.
7. Tất cả API yêu cầu JWT Bearer Token (global Authorize) — **đã implement trong Program.cs**.
8. Một số catalog có cấu trúc phân cấp Cha-Con (ParentId) — **đã implement (6 tree entities)**.

### 2.8 Danh sách Catalog

| #   | Entity Name / Table                                                              | Mô tả                                   | Có ParentId? | Có IsDefault? | Ghi chú                    |
| --- | -------------------------------------------------------------------------------- | --------------------------------------- | ------------ | ------------- | -------------------------- |
| 1   | `CAT_SubjectCategory` / `CAT_SubjectCategories`                                  | Danh mục môn học / chủ đề               | Có           | Có            | Phân cấp 2-3 cấp           |
| 2   | `CAT_DocumentType` / `CAT_DocumentTypes`                                         | Loại tài liệu (PDF, Video, v.v.)        | Không        | Có            |                            |
| 3   | `CAT_Province` / `CAT_Provinces`                                                 | Danh mục Tỉnh/Thành phố                 | Có           | Không         | Phân cấp Tỉnh → Huyện → Xã |
| 4   | `CAT_Occupation` / `CAT_Occupations`                                             | Danh mục Ngành nghề                     | Có           | Có            |                            |
| 5   | `CAT_DocumentCategory` / `CAT_DocumentCategories`                                | Danh mục Thể loại tài liệu              | Có           | Có            |                            |
| 6   | `CAT_CourseCategory` / `CAT_CourseCategories`                                    | Danh mục Thể loại khóa học              | Có           | Có            |                            |
| 7   | `CAT_CourseType` / `CAT_CourseTypes`                                             | Loại khóa học (Online/Offline/Hybrid)   | Không        | Có            |                            |
| 8   | `CAT_ExamCategory` / `CAT_ExamCategories`                                        | Danh mục Loại bài thi                   | Có           | Có            |                            |
| 9   | `CAT_VoucherType` / `CAT_VoucherTypes`                                           | Loại Voucher (Percent/Fixed)            | Không        | Có            |                            |
| 10  | `CAT_Tag` / `CAT_Tags`                                                           | Tag/Từ khóa                             | Không        | Không         | Dùng để gắn thẻ            |
| 11  | `CAT_InstructorApplicationRequirement` / `CAT_InstructorApplicationRequirements` | Yêu cầu khi đăng ký giảng viên          | Không        | Có            |                            |
| 12  | `CAT_Level` / `CAT_Levels`                                                       | Cấp độ (Beginner/Intermediate/Advanced) | Không        | Có            |                            |
| 13  | `CAT_GradingRule` / `CAT_GradingRules`                                           | Thang điểm / Quy tắc chấm điểm          | Không        | Có            | CHECK: MinScore ≤ MaxScore |

---

## 2.9 Implementation Status

| Layer                   | Thành phần                                           | Trạng thái  | Ghi chú                                                       |
| ----------------------- | ---------------------------------------------------- | ----------- | ------------------------------------------------------------- |
| **Models**              | 13 CAT entities + ApplicationUser + UserActionToken  | ✅ **Done** | Kế thừa BaseEntity, Fluent API config                         |
| **Models**              | BaseEntity (consolidated)                            | ✅ **Done** | Code, Name, Description, IsDefault, SortOrder                 |
| **Models**              | PaymentOrder, PaymentTransaction                     | ✅ **Done** | Enums: BusinessStatus, OrderStatus, TransactionProcessStatus  |
| **Models**              | Certificate, CourseComment, ExamComment              | ✅ **Done** | Business entities                                             |
| **Models**              | CAT_NotificationType, Notification, UserNotification | ✅ **Done** | Hệ thống thông báo                                            |
| **Models**              | Conversation, ChatMessage                            | ✅ **Done** | Q&A Chat giữa học viên và giảng viên                          |
| **DbContext**           | ApplicationDbContext                                 | ✅ **Done** | Full Fluent API (indexes, delete behaviors, check constraint) |
| **Database**            | Migration InitialCreate                              | ✅ **Done** | 21 bảng, đã apply lên PostgreSQL                              |
| **Database**            | Migration AddNotificationSeedRolesAndAdmin           | ✅ **Done** | Roles seed (4 roles) + Admin seed                             |
| **Database**            | Migration AddConversationAndChatMessage              | ✅ **Done** | 2 bảng Q&A Chat                                               |
| **Repository**          | Generic `IRepository<T>` + `Repository<T>`           | ✅ **Done** | Sync CRUD, `EnsureSingleIntegerPrimaryKey` guard              |
| **Service**             | Generic `IEntityServices<T>` + `EntityServices<T>`   | ✅ **Done** | CRUD + `IsDuplicateCode` (reflection-based)                   |
| **DI**                  | Autofac modules (EF, Repository, Services)           | ✅ **Done** | Auto-scan assembly                                            |
| **Controllers**         | 13 Catalog Controllers                               | ❌ **TODO** | Design in section 8                                           |
| **DTOs**                | Request/Response DTOs                                | ❌ **TODO** | Design in section 6.7                                         |
| **AutoMapper**          | Catalog Profiles                                     | ❌ **TODO** | Only `AutoMapperConfiguration.cs` exists                      |
| **FluentValidation**    | Validators                                           | ❌ **TODO** | Package có, chưa cấu hình                                     |
| **Business Exceptions** | Business Exception classes                           | ❌ **TODO** | Only `NotFoundException.cs` exists                            |
| **Custom Services**     | Catalog-specific business logic                      | ❌ **TODO** | Đang dùng generic `EntityServices<T>`                         |
| **API Layer**           | Search/Sort/Paging/Import/Export                     | ❌ **TODO** | Design in sections 9–13                                       |

---

## 3. Công nghệ sử dụng

### 3.1 Công nghệ nền tảng

| Công nghệ             | Phiên bản | Mục đích                                             |
| --------------------- | --------- | ---------------------------------------------------- |
| .NET                  | 8.0       | Runtime nền tảng                                     |
| ASP.NET Core          | 8.0       | Web framework                                        |
| Entity Framework Core | 8.0.x     | ORM                                                  |
| PostgreSQL            | 14+       | Database (qua Npgsql.EntityFrameworkCore.PostgreSQL) |
| AutoMapper            | 16.x      | Object mapping                                       |
| FluentValidation      | 11.x      | Input validation                                     |
| Autofac               | 8.x       | Dependency Injection (thay thế built-in DI)          |
| Swashbuckle           | 6.x       | API documentation (Swagger)                          |

### 3.2 Kiến trúc dự án

| Thành phần         | Số lượng project | Mô tả                                                                         |
| ------------------ | ---------------- | ----------------------------------------------------------------------------- |
| Clean Architecture | 8 projects       | API, Services, Repository, Context, Models, Common, Extensions, CommonLibrary |

### 3.3 Packages / NuGet

| Package                                               | Mục đích                                                 |
| ----------------------------------------------------- | -------------------------------------------------------- |
| `Microsoft.AspNetCore.Authentication.JwtBearer`       | JWT authentication (dùng chung từ Authentication Module) |
| `Microsoft.EntityFrameworkCore`                       | ORM framework                                            |
| `Npgsql.EntityFrameworkCore.PostgreSQL`               | PostgreSQL provider (v8.0)                               |
| `AutoMapper.Extensions.Microsoft.DependencyInjection` | AutoMapper DI integration                                |
| `FluentValidation.AspNetCore`                         | Input validation (chưa cấu hình active)                  |
| `Autofac.Extensions.DependencyInjection`              | DI container                                             |
| `Swashbuckle.AspNetCore`                              | Swagger generation                                       |

---

## 4. Tổng quan kiến trúc

### 4.1 Kiến trúc tổng thể

```
┌─────────────────────────────────────────────────────────────────────┐
│                      PRESENTATION LAYER                             │
│  ┌─────────────────────────────────────────────────────────────┐   │
│  │              SystemManagement.API (Controllers)             │   │
│  │  13 Controllers: CatalogSubjectCategories, DocumentTypes,   │   │
│  │  Provinces, ..., CatalogGradingRules                        │   │
│  └─────────────────────────────────────────────────────────────┘   │
├─────────────────────────────────────────────────────────────────────┤
│                      SERVICE LAYER                                  │
│  ┌─────────────────────────────────────────────────────────────┐   │
│  │          SystemManagement.Services                           │   │
│  │  ICatalogService<T> (generic) + ICatalogXxxService          │   │
│  │  CatalogService<T> (generic impl) + CatalogXxxService       │   │
│  │  Business rules, validation, orchestration                   │   │
│  └─────────────────────────────────────────────────────────────┘   │
├─────────────────────────────────────────────────────────────────────┤
│                      REPOSITORY LAYER                               │
│  ┌─────────────────────────────────────────────────────────────┐   │
│  │        SystemManagement.Repository                           │   │
│  │  IRepository<T> (generic CRUD)                              │   │
│  │  Repository<T> (generic implementation)                     │   │
│  │  Expression building, query composition                     │   │
│  └─────────────────────────────────────────────────────────────┘   │
├─────────────────────────────────────────────────────────────────────┤
│                      DATA ACCESS LAYER                              │
│  ┌─────────────────────────────────────────────────────────────┐   │
│  │        SystemManagement.Context                              │   │
│  │  DbContext (SystemManagementDbContext)                      │   │
│  │  Entity configurations (IEntityTypeConfiguration)           │   │
│  │  Migrations                                                  │   │
│  └─────────────────────────────────────────────────────────────┘   │
├─────────────────────────────────────────────────────────────────────┤
│                      SHARED KERNEL                                  │
│  ┌──────────────┐ ┌──────────────┐ ┌────────────────────────┐    │
│  │  Models      │ │  Common      │ │  CommonLibrary          │    │
│  │  (Entities,  │ │  (ResultModel│ │  (Shared utilities,     │    │
│  │   DTOs)      │ │  Exceptions) │ │   extension methods)    │    │
│  └──────────────┘ └──────────────┘ └────────────────────────┘    │
└─────────────────────────────────────────────────────────────────────┘
```

### 4.2 Luồng xử lý request

```
[HTTP Request]
    ↓
[Middleware: Authentication (JWT)]
    ↓
[Middleware: Authorization (Role)]
    ↓
[Controller Action]
    ├── ModelState validation (Data Annotations)
    ├── Gọi Service
    │       ├── FluentValidation (nếu có)
    │       ├── Business validation
    │       ├── Repository (generic CRUD)
    │       │       ↓ Entity Framework Core DbContext
    │       │       ↓ PostgreSQL (Npgsql)
    │       └── AutoMapper mapping
    └── Return ResultModel (Success/Error)
    ↓
[HTTP Response]
```

### 4.3 Data Flow giữa các module

```
AuthenticationModule                   SystemManagementModule
  ┌──────────────┐                       ┌──────────────────┐
  │  JWT Token   │───── Xác thực ──────▶ │  API Endpoints   │
  │  User/Role   │                       │  (13 Controllers) │
  └──────────────┘                       └────────┬─────────┘
                                                  │
                                                  ▼
                                    ┌──────────────────────────┐
                                     │     Database (PostgreSQL)  │
                                    │  ┌────────────────────┐  │
                                    │  │  CAT_* (13 tables) │  │
                                   │  └────────────────────┘  │
                                   └───────────┬──────────────┘
                                               │
                    ┌──────────────────────────┼──────────────────────────┐
                    ▼                          ▼                          ▼
            ┌──────────────┐          ┌──────────────┐          ┌──────────────┐
            │ CourseModule │          │  ExamModule  │          │  Document    │
            │ (reference   │          │ (reference   │          │  Module      │
            │  categories) │          │  categories) │          │  (reference) │
            └──────────────┘          └──────────────┘          └──────────────┘
                    ▲                          ▲                          ▲
                    │            ...           │            ...           │
            ┌───────┴────────┐      ┌─────────┴────────┐      ┌─────────┴────────┐
            │ VoucherModule  │      │ InstructorModule │      │ Certificate     │
            │ (reference     │      │ (reference occ,  │      │ Module          │
            │  voucher types)│      │  requirements)   │      │ (reference      │
            └────────────────┘      └──────────────────┘      │  levels)        │
                                                               └─────────────────┘
```

### 4.4 Quy tắc kiến trúc

| Rule ID  | Rule                                                                   |
| -------- | ---------------------------------------------------------------------- |
| ARCH-001 | Controller không chứa business logic — chỉ gọi Service.                |
| ARCH-002 | Service xử lý business rules, gọi Repository.                          |
| ARCH-003 | Repository chỉ chứa data access logic (query).                         |
| ARCH-004 | DTO mapping qua AutoMapper, không map thủ công.                        |
| ARCH-005 | Exception duy nhất xử lý qua `ApiExceptionFilterAttribute`.            |
| ARCH-006 | Response luôn wrap trong `ResultModel` qua `ReturnResponseAttribute`.  |
| ARCH-007 | Không throw `Exception` trực tiếp — dùng business exception class.     |
| ARCH-008 | Transaction được quản lý ở Service layer (Unit of Work qua DbContext). |

---

## 5. Business Rules

### 5.1 Quy tắc chung

| Rule ID | Rule                                                                                                                               | Áp dụng cho  |
| ------- | ---------------------------------------------------------------------------------------------------------------------------------- | ------------ |
| BR-001  | Tất cả catalog đều hỗ trợ **Soft Delete**. Không được xóa vật lý (Hard Delete).                                                    | Tất cả       |
| BR-002  | Không được xóa catalog nếu **đang được tham chiếu** bởi module khác (Reference Check).                                             | Tất cả       |
| BR-003  | **Code** là duy nhất trong phạm vi từng catalog (Unique per Catalog). Không phân biệt hoa thường.                                  | Tất cả       |
| BR-004  | **Code** không được thay đổi sau khi tạo.                                                                                          | Tất cả       |
| BR-005  | **Status** mặc định là `Active = 1`.                                                                                               | Tất cả       |
| BR-006  | **SortOrder** mặc định là `0`. Danh sách trả về sắp xếp theo SortOrder tăng dần, sau đó theo Id giảm dần (mới nhất lên đầu).       | Tất cả       |
| BR-007  | Khi **Disable** (Status = InActive), kiểm tra không có module nào đang reference đến bản ghi này.                                  | Tất cả       |
| BR-008  | Chỉ Admin mới được **xóa vĩnh viễn** (set Status = Deleted). Maintainer chỉ được Disable (Status = InActive).                      | Tất cả       |
| BR-009  | Tìm kiếm không dấu (không phân biệt hoa thường) trên trường `Name` và `Code`.                                                      | Tất cả       |
| BR-010  | Phân trang mặc định: PageSize = 20, PageIndex = 1. Status default filter: Active + InActive (không bao gồm Deleted).               | Tất cả       |
| BR-011  | Catalog có ParentId phải kiểm tra Parent tồn tại, không được tự tham chiếu.                                                        | Có ParentId  |
| BR-012  | Catalog có cấu trúc cây không được xóa Parent nếu còn Child.                                                                       | Có ParentId  |
| BR-013  | **IsDefault** = true chỉ được có **duy nhất 1 bản ghi** trong mỗi catalog. Khi set IsDefault, tự động bỏ IsDefault của bản ghi cũ. | Có IsDefault |
| BR-014  | Import dữ liệu phải kiểm tra trùng Code và validate toàn bộ dòng trước khi ghi.                                                    | Tất cả       |
| BR-015  | Export chỉ export các bản ghi có Status ≠ Deleted.                                                                                 | Tất cả       |

### 5.2 Quy tắc riêng

| Rule ID    | Rule                                                                                | Catalog           |
| ---------- | ----------------------------------------------------------------------------------- | ----------------- |
| BR-CS-001  | CatalogSubjectCategories: ParentId được phép null với cấp 1. Tối đa 3 cấp phân cấp. | SubjectCategories |
| BR-CP-001  | CatalogProvinces: ParentId = null là Tỉnh. Cấp 1 = Tỉnh, Cấp 2 = Huyện, Cấp 3 = Xã. | Provinces         |
| BR-CG-001  | CatalogGradingRules: MinScore ≤ MaxScore.                                           | GradingRules      |
| BR-CT-001  | CatalogTags: Không có ParentId, không có IsDefault.                                 | Tags              |
| BR-OCC-001 | CatalogOccupations: Giá trị cha-con mềm (ParentId optional).                        | Occupations       |

### 5.3 Quy tắc API Response

| Rule ID    | Rule                                                                     |
| ---------- | ------------------------------------------------------------------------ |
| BR-RES-001 | API thành công trả về `ResultModel.Success = true`, `Data` chứa kết quả. |
| BR-RES-002 | API lỗi trả về `ResultModel.Success = false`, `Error` chứa message lỗi.  |
| BR-RES-003 | Lỗi NotFound trả về 404.                                                 |
| BR-RES-004 | Lỗi Validation trả về 400.                                               |
| BR-RES-005 | Lỗi Unauthorized trả về 401.                                             |
| BR-RES-006 | Lỗi Forbidden trả về 403.                                                |
| BR-RES-007 | Lỗi Conflict/Duplicate trả về 409.                                       |
| BR-RES-008 | Lỗi Reference Exists trả về 409.                                         |

---

## 6. Thiết kế Model

### 6.1 BaseEntity (Kế thừa từ hệ thống) — Đã implement

```csharp
// File: Presentation.Models/BaseEntity.cs
public class BaseEntity : IBaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }                    // PK, Auto-increment

    [Required]
    [Column(TypeName = "varchar(50)")]
    public string Code { get; set; } = string.Empty; // Mã duy nhất (Unique)

    [Required]
    [Column(TypeName = "varchar(255)")]
    public string Name { get; set; } = string.Empty; // Tên hiển thị

    [Column(TypeName = "longtext")]
    public string? Description { get; set; }       // Mô tả

    [Column(TypeName = "tinyint(1)")]
    public bool IsDefault { get; set; } = false;   // Mặc định?

    public int SortOrder { get; set; } = 0;        // Thứ tự sắp xếp

    [Column(TypeName = "datetime(6)")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // Thời gian tạo

    [Column(TypeName = "varchar(255)")]
    public string? CreatedBy { get; set; } = "";   // Người tạo

    public GeneralStatus Status { get; set; } = GeneralStatus.Active; // Trạng thái
}
```

> **Lưu ý thiết kế:** Tất cả các field catalog (Code, Name, Description, IsDefault, SortOrder) được **consolidate vào một BaseEntity duy nhất**, không dùng kế thừa đa tầng (BaseCatalog → BaseTreeCatalog / BaseDefaultCatalog / BaseTreeDefaultCatalog như thiết kế BA ban đầu). Entity không có các field không cần thiết vẫn kế thừa chúng — đây là trade-off chấp nhận được để giữ thiết kế đơn giản, tránh phức tạp hóa inheritance hierarchy.

### 6.2–6.5 Abstract Catalog Hierarchy (Thiết kế BA — **không implement**)

Thiết kế BA ban đầu đề xuất 4 abstract class:

| Abstract Class           | Fields                             | Trạng thái                    |
| ------------------------ | ---------------------------------- | ----------------------------- |
| `BaseCatalog`            | Code, Name, Description, SortOrder | ➡️ Consolidate vào BaseEntity |
| `BaseTreeCatalog`        | + ParentId                         | ➡️ Consolidate vào BaseEntity |
| `BaseDefaultCatalog`     | + IsDefault                        | ➡️ Consolidate vào BaseEntity |
| `BaseTreeDefaultCatalog` | + ParentId, + IsDefault            | ➡️ Consolidate vào BaseEntity |

Quyết định thiết kế: **dùng single-level BaseEntity** thay vì đa tầng kế thừa. Entity không cần IsDefault (vd: CAT_Tag, CAT_Province) vẫn có field này nhưng bỏ qua khi xử lý business.

### 6.6 Chi tiết từng Catalog Entity

#### 6.6.1 CatalogSubjectCategory

| Field       | Type         | Nullable | Default    | Business Meaning     | Example                                   |
| ----------- | ------------ | -------- | ---------- | -------------------- | ----------------------------------------- |
| Id          | int          | No       | Auto       | Khóa chính           | 1                                         |
| Code        | varchar(50)  | No       | —          | Mã danh mục môn học  | "SUBJ-CS"                                 |
| Name        | varchar(255) | No       | —          | Tên danh mục môn học | "Khoa học máy tính"                       |
| Description | longtext     | Yes      | null       | Mô tả chi tiết       | "Các môn học về lập trình, thuật toán..." |
| ParentId    | int          | Yes      | null       | ID cha (cấp trên)    | null (cấp 1)                              |
| IsDefault   | tinyint(1)   | No       | 0          | Mặc định?            | false                                     |
| SortOrder   | int          | No       | 0          | Thứ tự               | 1                                         |
| Status      | int          | No       | 1 (Active) | Trạng thái           | 1                                         |
| CreatedAt   | datetime(6)  | No       | now        | Thời gian tạo        | 2026-07-08 10:00:00                       |
| CreatedBy   | varchar(255) | Yes      | ""         | Người tạo            | "admin@edumy.vn"                          |

#### 6.6.2 CatalogDocumentType

| Field       | Type         | Nullable | Default | Business Meaning  | Example                  |
| ----------- | ------------ | -------- | ------- | ----------------- | ------------------------ |
| Id          | int          | No       | Auto    | Khóa chính        | 1                        |
| Code        | varchar(50)  | No       | —       | Mã loại tài liệu  | "DOC-PDF"                |
| Name        | varchar(255) | No       | —       | Tên loại tài liệu | "PDF Document"           |
| Description | longtext     | Yes      | null    | Mô tả             | "Tài liệu định dạng PDF" |
| IsDefault   | tinyint(1)   | No       | 0       | Mặc định?         | true                     |
| SortOrder   | int          | No       | 0       | Thứ tự            | 1                        |
| Status      | int          | No       | 1       | Trạng thái        | 1                        |
| CreatedAt   | datetime(6)  | No       | now     | Thời gian tạo     | —                        |
| CreatedBy   | varchar(255) | Yes      | ""      | Người tạo         | —                        |

#### 6.6.3 CatalogProvince

| Field       | Type         | Nullable | Default | Business Meaning | Example         |
| ----------- | ------------ | -------- | ------- | ---------------- | --------------- |
| Id          | int          | No       | Auto    | Khóa chính       | 1               |
| Code        | varchar(50)  | No       | —       | Mã tỉnh/huyện/xã | "VN-HN"         |
| Name        | varchar(255) | No       | —       | Tên              | "Hà Nội"        |
| Description | longtext     | Yes      | null    | Mô tả            | "Thủ đô Hà Nội" |
| ParentId    | int          | Yes      | null    | ID cha           | null (Tỉnh)     |
| SortOrder   | int          | No       | 0       | Thứ tự           | 1               |
| Status      | int          | No       | 1       | Trạng thái       | 1               |
| CreatedAt   | datetime(6)  | No       | now     | —                | —               |
| CreatedBy   | varchar(255) | Yes      | ""      | —                | —               |

#### 6.6.4 CatalogOccupation

| Field       | Type         | Nullable | Default | Business Meaning | Example               |
| ----------- | ------------ | -------- | ------- | ---------------- | --------------------- |
| Id          | int          | No       | Auto    | Khóa chính       | 1                     |
| Code        | varchar(50)  | No       | —       | Mã ngành nghề    | "OCC-IT"              |
| Name        | varchar(255) | No       | —       | Tên ngành nghề   | "Công nghệ thông tin" |
| Description | longtext     | Yes      | null    | Mô tả            | "Lĩnh vực CNTT"       |
| ParentId    | int          | Yes      | null    | ID cha           | null (cấp 1)          |
| IsDefault   | tinyint(1)   | No       | 0       | Mặc định?        | false                 |
| SortOrder   | int          | No       | 0       | Thứ tự           | 1                     |
| Status      | int          | No       | 1       | Trạng thái       | 1                     |
| CreatedAt   | datetime(6)  | No       | now     | —                | —                     |
| CreatedBy   | varchar(255) | Yes      | ""      | —                | —                     |

#### 6.6.5 CatalogDocumentCategory

| Field       | Type         | Nullable | Default | Business Meaning     | Example             |
| ----------- | ------------ | -------- | ------- | -------------------- | ------------------- |
| Id          | int          | No       | Auto    | Khóa chính           | 1                   |
| Code        | varchar(50)  | No       | —       | Mã thể loại tài liệu | "DC-TECH"           |
| Name        | varchar(255) | No       | —       | Tên thể loại         | "Tài liệu kỹ thuật" |
| Description | longtext     | Yes      | null    | Mô tả                | —                   |
| ParentId    | int          | Yes      | null    | ID cha               | null (cấp 1)        |
| IsDefault   | tinyint(1)   | No       | 0       | Mặc định?            | false               |
| SortOrder   | int          | No       | 0       | Thứ tự               | 2                   |
| Status      | int          | No       | 1       | Trạng thái           | 1                   |
| CreatedAt   | datetime(6)  | No       | now     | —                    | —                   |
| CreatedBy   | varchar(255) | Yes      | ""      | —                    | —                   |

#### 6.6.6 CatalogCourseCategory

| Field       | Type         | Nullable | Default | Business Meaning     | Example                     |
| ----------- | ------------ | -------- | ------- | -------------------- | --------------------------- |
| Id          | int          | No       | Auto    | Khóa chính           | 1                           |
| Code        | varchar(50)  | No       | —       | Mã thể loại khóa học | "CC-PROG"                   |
| Name        | varchar(255) | No       | —       | Tên thể loại         | "Lập trình"                 |
| Description | longtext     | Yes      | null    | Mô tả                | "Các khóa học về lập trình" |
| ParentId    | int          | Yes      | null    | ID cha               | null (cấp 1)                |
| IsDefault   | tinyint(1)   | No       | 0       | Mặc định?            | false                       |
| SortOrder   | int          | No       | 0       | Thứ tự               | 1                           |
| Status      | int          | No       | 1       | Trạng thái           | 1                           |
| CreatedAt   | datetime(6)  | No       | now     | —                    | —                           |
| CreatedBy   | varchar(255) | Yes      | ""      | —                    | —                           |

#### 6.6.7 CatalogCourseType

| Field       | Type         | Nullable | Default | Business Meaning | Example               |
| ----------- | ------------ | -------- | ------- | ---------------- | --------------------- |
| Id          | int          | No       | Auto    | Khóa chính       | 1                     |
| Code        | varchar(50)  | No       | —       | Mã loại khóa học | "CT-ONLINE"           |
| Name        | varchar(255) | No       | —       | Tên loại         | "Online"              |
| Description | longtext     | Yes      | null    | Mô tả            | "Khóa học trực tuyến" |
| IsDefault   | tinyint(1)   | No       | 0       | Mặc định?        | true                  |
| SortOrder   | int          | No       | 0       | Thứ tự           | 1                     |
| Status      | int          | No       | 1       | Trạng thái       | 1                     |
| CreatedAt   | datetime(6)  | No       | now     | —                | —                     |
| CreatedBy   | varchar(255) | Yes      | ""      | —                | —                     |

#### 6.6.8 CatalogExamCategory

| Field       | Type         | Nullable | Default | Business Meaning | Example       |
| ----------- | ------------ | -------- | ------- | ---------------- | ------------- |
| Id          | int          | No       | Auto    | Khóa chính       | 1             |
| Code        | varchar(50)  | No       | —       | Mã loại bài thi  | "EX-MID"      |
| Name        | varchar(255) | No       | —       | Tên loại         | "Thi giữa kỳ" |
| Description | longtext     | Yes      | null    | Mô tả            | —             |
| ParentId    | int          | Yes      | null    | ID cha           | null          |
| IsDefault   | tinyint(1)   | No       | 0       | Mặc định?        | false         |
| SortOrder   | int          | No       | 0       | Thứ tự           | 1             |
| Status      | int          | No       | 1       | Trạng thái       | 1             |
| CreatedAt   | datetime(6)  | No       | now     | —                | —             |
| CreatedBy   | varchar(255) | Yes      | ""      | —                | —             |

#### 6.6.9 CatalogVoucherType

| Field       | Type         | Nullable | Default | Business Meaning | Example                   |
| ----------- | ------------ | -------- | ------- | ---------------- | ------------------------- |
| Id          | int          | No       | Auto    | Khóa chính       | 1                         |
| Code        | varchar(50)  | No       | —       | Mã loại voucher  | "VT-PERCENT"              |
| Name        | varchar(255) | No       | —       | Tên loại         | "Giảm theo %"             |
| Description | longtext     | Yes      | null    | Mô tả            | "Giảm giá theo phần trăm" |
| IsDefault   | tinyint(1)   | No       | 0       | Mặc định?        | true                      |
| SortOrder   | int          | No       | 0       | Thứ tự           | 1                         |
| Status      | int          | No       | 1       | Trạng thái       | 1                         |
| CreatedAt   | datetime(6)  | No       | now     | —                | —                         |
| CreatedBy   | varchar(255) | Yes      | ""      | —                | —                         |

#### 6.6.10 CatalogTag

| Field       | Type         | Nullable | Default | Business Meaning | Example            |
| ----------- | ------------ | -------- | ------- | ---------------- | ------------------ |
| Id          | int          | No       | Auto    | Khóa chính       | 1                  |
| Code        | varchar(50)  | No       | —       | Mã tag           | "TAG-PYTHON"       |
| Name        | varchar(255) | No       | —       | Tên tag          | "Python"           |
| Description | longtext     | Yes      | null    | Mô tả            | "Lập trình Python" |
| SortOrder   | int          | No       | 0       | Thứ tự           | 0                  |
| Status      | int          | No       | 1       | Trạng thái       | 1                  |
| CreatedAt   | datetime(6)  | No       | now     | —                | —                  |
| CreatedBy   | varchar(255) | Yes      | ""      | —                | —                  |

#### 6.6.11 CatalogInstructorApplicationRequirement

| Field       | Type         | Nullable | Default | Business Meaning | Example                        |
| ----------- | ------------ | -------- | ------- | ---------------- | ------------------------------ |
| Id          | int          | No       | Auto    | Khóa chính       | 1                              |
| Code        | varchar(50)  | No       | —       | Mã yêu cầu       | "REQ-CERT"                     |
| Name        | varchar(255) | No       | —       | Tên yêu cầu      | "Chứng chỉ giảng dạy"          |
| Description | longtext     | Yes      | null    | Mô tả            | "Yêu cầu có chứng chỉ sư phạm" |
| IsDefault   | tinyint(1)   | No       | 0       | Mặc định?        | true                           |
| SortOrder   | int          | No       | 0       | Thứ tự           | 1                              |
| Status      | int          | No       | 1       | Trạng thái       | 1                              |
| CreatedAt   | datetime(6)  | No       | now     | —                | —                              |
| CreatedBy   | varchar(255) | Yes      | ""      | —                | —                              |

#### 6.6.12 CatalogLevel

| Field       | Type         | Nullable | Default | Business Meaning | Example                      |
| ----------- | ------------ | -------- | ------- | ---------------- | ---------------------------- |
| Id          | int          | No       | Auto    | Khóa chính       | 1                            |
| Code        | varchar(50)  | No       | —       | Mã cấp độ        | "LVL-BEGIN"                  |
| Name        | varchar(255) | No       | —       | Tên cấp độ       | "Cơ bản"                     |
| Description | longtext     | Yes      | null    | Mô tả            | "Dành cho người mới bắt đầu" |
| IsDefault   | tinyint(1)   | No       | 0       | Mặc định?        | true                         |
| SortOrder   | int          | No       | 0       | Thứ tự           | 1                            |
| Status      | int          | No       | 1       | Trạng thái       | 1                            |
| CreatedAt   | datetime(6)  | No       | now     | —                | —                            |
| CreatedBy   | varchar(255) | Yes      | ""      | —                | —                            |

#### 6.6.13 CatalogGradingRule

| Field       | Type         | Nullable | Default | Business Meaning | Example                    |
| ----------- | ------------ | -------- | ------- | ---------------- | -------------------------- |
| Id          | int          | No       | Auto    | Khóa chính       | 1                          |
| Code        | varchar(50)  | No       | —       | Mã thang điểm    | "GR-4POINT"                |
| Name        | varchar(255) | No       | —       | Tên thang điểm   | "Thang điểm 4"             |
| Description | longtext     | Yes      | null    | Mô tả            | "Thang điểm đại học 4 bậc" |
| MinScore    | decimal(5,2) | No       | 0       | Điểm tối thiểu   | 0.00                       |
| MaxScore    | decimal(5,2) | No       | 10      | Điểm tối đa      | 10.00                      |
| IsPass      | tinyint(1)   | No       | 0       | Là điểm đạt?     | true                       |
| IsDefault   | tinyint(1)   | No       | 0       | Mặc định?        | true                       |
| SortOrder   | int          | No       | 0       | Thứ tự           | 1                          |
| Status      | int          | No       | 1       | Trạng thái       | 1                          |
| CreatedAt   | datetime(6)  | No       | now     | —                | —                          |
| CreatedBy   | varchar(255) | Yes      | ""      | —                | —                          |

### 6.7 DTO Design

#### 6.7.1 Request DTO mẫu (áp dụng cho tất cả catalog)

##### CreateRequest (Ví dụ với CatalogSubjectCategory)

```csharp
public class CatalogSubjectCategoryCreateRequest
{
    [Required(ErrorMessage = "Code là bắt buộc")]
    [MaxLength(50, ErrorMessage = "Code tối đa 50 ký tự")]
    [RegularExpression(@"^[A-Za-z0-9\-_]+$", ErrorMessage = "Code chỉ chứa chữ, số, gạch ngang, gạch dưới")]
    public string Code { get; set; }

    [Required(ErrorMessage = "Name là bắt buộc")]
    [MaxLength(255, ErrorMessage = "Name tối đa 255 ký tự")]
    public string Name { get; set; }

    public string? Description { get; set; }

    /// <summary>ID cha (null = cấp 1)</summary>
    public int? ParentId { get; set; }

    public bool IsDefault { get; set; }

    public int SortOrder { get; set; } = 0;
}
```

##### UpdateRequest

```csharp
public class CatalogSubjectCategoryUpdateRequest
{
    [Required]
    public int Id { get; set; }

    [Required(ErrorMessage = "Name là bắt buộc")]
    [MaxLength(255)]
    public string Name { get; set; }

    public string? Description { get; set; }

    public int? ParentId { get; set; }

    public bool IsDefault { get; set; }

    public int SortOrder { get; set; } = 0;
}
```

> **Lưu ý:** Trong UpdateRequest **KHÔNG** có Code — Code không được thay đổi sau khi tạo (BR-004).

##### DetailResponse

```csharp
public class CatalogSubjectCategoryDetailResponse
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public int? ParentId { get; set; }
    public string? ParentName { get; set; }       // Tên cha (hiển thị)
    public string? ParentCode { get; set; }        // Mã cha
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public List<CatalogSubjectCategoryDetailResponse>? Children { get; set; } // Con (cấu trúc cây)
}
```

##### ListResponse

```csharp
public class CatalogSubjectCategoryListResponse
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public int? ParentId { get; set; }
    public string? ParentName { get; set; }
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public int ChildrenCount { get; set; }         // Số lượng con (dùng cho cây)
}
```

##### DropdownResponse

```csharp
public class CatalogDropdownResponse
{
    public int Id { get; set; }
    public string Code { get; set; }
    public string Name { get; set; }
    public int? ParentId { get; set; }
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }
}
```

##### SearchRequest

```csharp
public class CatalogSearchRequest
{
    public string? Keyword { get; set; }           // Tìm kiếm theo Name + Code
    public int? Status { get; set; }               // Filter theo Status (1=Active, 0=InActive)
    public int? ParentId { get; set; }             // Filter theo Parent (null = root)
    public bool? IsDefault { get; set; }           // Filter IsDefault
    public string? SortBy { get; set; }            // Sort field: "sortOrder", "name", "createdAt"
    public string? SortDirection { get; set; }     // "asc" hoặc "desc"
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
```

##### PagingResponse

```csharp
public class PagingResponse<T>
{
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public int TotalPages { get; set; }
    public IEnumerable<T> Records { get; set; }
}
```

##### ImportRequest

```csharp
public class CatalogImportRequest
{
    [Required]
    public List<CatalogImportRow> Rows { get; set; }
}

public class CatalogImportRow
{
    [Required]
    public string Code { get; set; }
    [Required]
    public string Name { get; set; }
    public string? Description { get; set; }
    public int? ParentId { get; set; }
    public string? ParentCode { get; set; }        // Import bằng Code cha (dễ dùng hơn ID)
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; } = 0;
    public int Status { get; set; } = 1;
}
```

##### ImportResponse

```csharp
public class CatalogImportResponse
{
    public int TotalRows { get; set; }
    public int SuccessRows { get; set; }
    public int FailedRows { get; set; }
    public List<CatalogImportError> Errors { get; set; }
}

public class CatalogImportError
{
    public int RowIndex { get; set; }
    public string Code { get; set; }
    public string ErrorMessage { get; set; }
}
```

##### ExportResponse

```csharp
public class CatalogExportResponse
{
    public string FileName { get; set; }           // "CatalogSubjectCategories_20260708.xlsx"
    public byte[] FileContent { get; set; }        // File binary
    public string ContentType { get; set; }        // "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
}
```

### 6.8 Ma trận Request/Response theo từng Catalog

| Catalog                                 | Create | Update | Detail | List | Dropdown | Search | Import | Export |
| --------------------------------------- | ------ | ------ | ------ | ---- | -------- | ------ | ------ | ------ |
| CatalogSubjectCategory                  | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogDocumentType                     | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogProvince                         | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogOccupation                       | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogDocumentCategory                 | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogCourseCategory                   | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogCourseType                       | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogExamCategory                     | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogVoucherType                      | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogTag                              | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogInstructorApplicationRequirement | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogLevel                            | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |
| CatalogGradingRule                      | Có     | Có     | Có     | Có   | Có       | Có     | Có     | Có     |

---

## 7. Thiết kế Database

### 7.1 Entity Relationship Diagram (Text)

```
CAT_SubjectCategories
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── ParentId (FK → CAT_SubjectCategories.Id, int, NULL)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_DocumentTypes
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_Provinces
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── ParentId (FK → CAT_Provinces.Id, int, NULL)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_Occupations
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── ParentId (FK → CAT_Occupations.Id, int, NULL)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_DocumentCategories
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── ParentId (FK → CAT_DocumentCategories.Id, int, NULL)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_CourseCategories
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── ParentId (FK → CAT_CourseCategories.Id, int, NULL)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_CourseTypes
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_ExamCategories
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── ParentId (FK → CAT_ExamCategories.Id, int, NULL)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_VoucherTypes
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_Tags
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_InstructorApplicationRequirements
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_Levels
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)

CAT_GradingRules
├── Id (PK, int, AI)
├── Code (varchar(50), UQ, NN)
├── Name (varchar(255), NN)
├── Description (longtext, NULL)
├── MinScore (decimal(5,2), NN, default 0)
├── MaxScore (decimal(5,2), NN, default 10)
├── IsPass (tinyint(1), NN, default 0)
├── IsDefault (tinyint(1), NN, default 0)
├── SortOrder (int, NN, default 0)
├── Status (int, NN, default 1)
├── CreatedAt (datetime(6), NN)
└── CreatedBy (varchar(255), NULL)
```

### 7.2 Chi tiết Table

#### Table: CAT_SubjectCategories

| Column      | Type        | Length | Nullable | PK  | FK                       | Default | Unique | Index |
| ----------- | ----------- | ------ | -------- | --- | ------------------------ | ------- | ------ | ----- |
| Id          | int         | —      | No       | Yes | —                        | Auto    | —      | PK    |
| Code        | varchar     | 50     | No       | —   | —                        | —       | Yes    | UQ    |
| Name        | varchar     | 255    | No       | —   | —                        | —       | —      | IX    |
| Description | longtext    | —      | Yes      | —   | —                        | null    | —      | —     |
| ParentId    | int         | —      | Yes      | —   | CAT_SubjectCategories.Id | null    | —      | IX    |
| IsDefault   | tinyint(1)  | —      | No       | —   | —                        | 0       | —      | —     |
| SortOrder   | int         | —      | No       | —   | —                        | 0       | —      | —     |
| Status      | int         | —      | No       | —   | —                        | 1       | —      | IX    |
| CreatedAt   | datetime(6) | —      | No       | —   | —                        | now()   | —      | —     |
| CreatedBy   | varchar     | 255    | Yes      | —   | —                        | ""      | —      | —     |

**Relationships:**

- `ParentId` → FK → `CAT_SubjectCategories.Id` (Self-referencing)
- Được tham chiếu bởi Module Course (Course → SubjectCategoryId)

**Indexes:**

- PK: `Id`
- UQ: `Code`
- IX: `Name`, `ParentId`, `Status`

#### Table: CAT_Provinces

| Column      | Type        | Length | Nullable | PK               | FK   | Default | Unique | Index |
| ----------- | ----------- | ------ | -------- | ---------------- | ---- | ------- | ------ | ----- |
| Id          | int         | —      | No       | Yes              | —    | Auto    | —      | PK    |
| Code        | varchar     | 50     | No       | —                | —    | —       | Yes    | UQ    |
| Name        | varchar     | 255    | No       | —                | —    | —       | —      | IX    |
| Description | longtext    | —      | Yes      | —                | —    | null    | —      | —     |
| ParentId    | int         | —      | Yes      | CAT_Provinces.Id | null | —       | IX     |
| SortOrder   | int         | —      | No       | —                | —    | 0       | —      | —     |
| Status      | int         | —      | No       | —                | —    | 1       | —      | IX    |
| CreatedAt   | datetime(6) | —      | No       | —                | —    | now()   | —      | —     |
| CreatedBy   | varchar     | 255    | Yes      | —                | —    | ""      | —      | —     |

**Relationships:**

- `ParentId` → FK → `CAT_Provinces.Id` (Self-referencing)
- Cấu trúc cây 3 cấp: Tỉnh → Huyện → Xã

#### Table: CAT_GradingRules (Special — có thêm MinScore, MaxScore, IsPass)

| Column      | Type        | Length | Nullable | PK  | FK  | Default | Unique | Index                     |
| ----------- | ----------- | ------ | -------- | --- | --- | ------- | ------ | ------------------------- |
| Id          | int         | —      | No       | Yes | —   | Auto    | —      | PK                        |
| Code        | varchar     | 50     | No       | —   | —   | —       | Yes    | UQ                        |
| Name        | varchar     | 255    | No       | —   | —   | —       | —      | IX                        |
| Description | longtext    | —      | Yes      | —   | —   | null    | —      | —                         |
| MinScore    | decimal     | 5,2    | No       | —   | —   | 0.00    | —      | —                         |
| MaxScore    | decimal     | 5,2    | No       | —   | —   | 10.00   | —      | CK (MaxScore >= MinScore) |
| IsPass      | tinyint(1)  | —      | No       | —   | —   | 0       | —      | —                         |
| IsDefault   | tinyint(1)  | —      | No       | —   | —   | 0       | —      | —                         |
| SortOrder   | int         | —      | No       | —   | —   | 0       | —      | —                         |
| Status      | int         | —      | No       | —   | —   | 1       | —      | IX                        |
| CreatedAt   | datetime(6) | —      | No       | —   | —   | now()   | —      | —                         |
| CreatedBy   | varchar     | 255    | Yes      | —   | —   | ""      | —      | —                         |

**Check Constraint:** `MaxScore >= MinScore`

#### Các bảng còn lại

Tất cả các bảng sau đều có cấu trúc giống nhau (chỉ khác tên):

- **CAT_DocumentTypes** — không ParentId, có IsDefault
- **CAT_Occupations** — có ParentId, có IsDefault
- **CAT_DocumentCategories** — có ParentId, có IsDefault
- **CAT_CourseCategories** — có ParentId, có IsDefault
- **CAT_CourseTypes** — không ParentId, có IsDefault
- **CAT_ExamCategories** — có ParentId, có IsDefault
- **CAT_VoucherTypes** — không ParentId, có IsDefault
- **CAT_Tags** — không ParentId, không IsDefault
- **CAT_InstructorApplicationRequirements** — không ParentId, có IsDefault
- **CAT_Levels** — không ParentId, có IsDefault

### 7.3 Actual Database Audit (Trạng thái hiện tại)

#### Kết nối Database

| Thông tin    | Giá trị               |
| ------------ | --------------------- |
| **Host**     | db.nhathungdev.site   |
| **Port**     | 5432                  |
| **Database** | lxctpfwi_edumy_master |
| **Engine**   | PostgreSQL            |
| **Charset**  | UTF-8                 |

#### Các bảng hiện tại (Inventory) — Đã tạo qua migration

Toàn bộ các bảng đã được tạo qua các migration:

| #   | Table Name                              | Ghi chú                                      |
| --- | --------------------------------------- | -------------------------------------------- |
| 1   | `AspNetUsers`                           | Identity User (string PK)                    |
| 2   | `AspNetRoles`                           | Identity Role (seed via migration)           |
| 3   | `AspNetRoleClaims`                      | Identity Role Claims                         |
| 4   | `AspNetUserClaims`                      | Identity User Claims                         |
| 5   | `AspNetUserLogins`                      | Identity User Logins                         |
| 6   | `AspNetUserRoles`                       | Identity User-Role mapping                   |
| 7   | `AspNetUserTokens`                      | Identity User Tokens                         |
| 8   | `UserActionTokens`                      | Token quên mật khẩu, xác thực email          |
| 9   | `CAT_CourseCategories`                  | Danh mục khóa học (cây)                      |
| 10  | `CAT_CourseTypes`                       | Loại khóa học                                |
| 11  | `CAT_DocumentCategories`                | Danh mục tài liệu (cây)                      |
| 12  | `CAT_DocumentTypes`                     | Loại tài liệu                                |
| 13  | `CAT_ExamCategories`                    | Danh mục đề thi (cây)                        |
| 14  | `CAT_GradingRules`                      | Thang điểm (CHECK: MinScore ≤ MaxScore)      |
| 15  | `CAT_InstructorApplicationRequirements` | Yêu cầu giảng viên                           |
| 16  | `CAT_Levels`                            | Trình độ học vấn                             |
| 17  | `CAT_Occupations`                       | Ngành nghề (cây)                             |
| 18  | `CAT_Provinces`                         | Địa bàn hành chính (cây)                     |
| 19  | `CAT_SubjectCategories`                 | Danh mục môn học (cây)                       |
| 20  | `CAT_Tags`                              | Thẻ                                          |
| 21  | `CAT_VoucherTypes`                      | Loại voucher                                 |
| 22  | `Courses`                               | Khóa học                                     |
| 23  | `Sections`                              | Chương trong khóa học                        |
| 24  | `Lessons`                               | Bài học trong chương                         |
| 25  | `Exams`                                 | Đề thi                                       |
| 26  | `Questions`                             | Câu hỏi                                      |
| 27  | `Answers`                               | Đáp án                                       |
| 28  | `Enrollments`                           | Ghi danh khóa học                            |
| 29  | `ExamAttempts`                          | Lần thi của học viên                         |
| 30  | `ExamEnrollments`                       | Ghi danh đề thi bán lẻ                       |
| 31  | `Order`                                 | Đơn hàng                                     |
| 32  | `OrderItem`                             | Chi tiết đơn hàng                            |
| 33  | `Discount`                              | Mã giảm giá                                  |
| 34  | `PaymentOrder`                          | Đơn thanh toán                               |
| 35  | `PaymentTransaction`                    | Giao dịch thanh toán                         |
| 36  | `Certificate`                           | Chứng chỉ cấp cho học viên                   |
| 37  | `WishList`                              | Danh sách yêu thích                          |
| 38  | `CourseComment`                         | Bình luận đánh giá khóa học                  |
| 39  | `ExamComment`                           | Bình luận đánh giá đề thi                    |
| 40  | `UserDocument`                          | Tài liệu người dùng upload                   |
| 41  | `UserProfiles`                          | Hồ sơ người dùng                             |
| 42  | `RefreshToken`                          | Refresh token JWT                            |
| 43  | `InstructorRequest`                     | Yêu cầu trở thành giảng viên                 |
| 44  | `CAT_InstructorRequestStatus`           | Trạng thái yêu cầu giảng viên                |
| 45  | `CAT_CourseLevel`                       | Trình độ khóa học                            |
| 46  | `CAT_CourseStatus`                      | Trạng thái khóa học                          |
| 47  | `CAT_EnrollmentType`                    | Loại ghi danh                                |
| 48  | `CAT_PaymentMethod`                     | Phương thức thanh toán                       |
| 49  | `CAT_BusinessStatus`                    | Trạng thái kinh doanh                        |
| 50  | `CAT_NotificationType`                  | Loại thông báo (Icon, Color)                 |
| 51  | `Notifications`                         | Nội dung thông báo                           |
| 52  | `UserNotifications`                     | Trạng thái đọc của người dùng                |
| 53  | `Conversations`                         | Phòng chat (1-1 giữa học viên và giảng viên) |
| 54  | `ChatMessages`                          | Tin nhắn trong phòng chat                    |

#### Kiến trúc Indexes

Mỗi bảng CAT\_\* có:

- **Primary Key**: `Id` (int, auto-increment)
- **Unique Index**: `Code` (`IX_CAT_{Entity}_Code`)
- **Index**: `Name` (`IX_CAT_{Entity}_Name`)
- **Index**: `Status` (`IX_CAT_{Entity}_Status`)
- **Index** (tree entities): `ParentId` (`IX_CAT_{Entity}_ParentId`)

#### Check Constraint

```sql
-- CAT_GradingRules
CONSTRAINT CK_CAT_GradingRules_ScoreRange CHECK (MinScore <= MaxScore)
```

#### Delete Behaviors

| Relationship                                | Behavior  |
| ------------------------------------------- | --------- |
| UserActionToken → ApplicationUser           | CASCADE   |
| ApplicationUser → Province/Occupation/Level | SET NULL  |
| Tree entity → Parent (self)                 | NO ACTION |

#### Column Type Convention

| C# Type            | PostgreSQL Column Type     | Ghi chú                      |
| ------------------ | -------------------------- | ---------------------------- |
| `int`              | `integer`                  | Auto-increment cho PK        |
| `long`             | `bigint`                   | ChatMessage PK               |
| `string` (short)   | `varchar(50)`              | Code                         |
| `string` (medium)  | `varchar(255)`             | Name, CreatedBy              |
| `string` (long)    | `text`                     | Description, nội dung dài    |
| `bool`             | `boolean`                  | IsDefault, IsRead            |
| `byte` / `tinyint` | `smallint`                 | Gender, Type enum            |
| `DateTime`         | `timestamp with time zone` | CreatedAt, UpdatedAt         |
| `decimal`          | `decimal(5,2)`             | MinScore, MaxScore           |
| `enum` (int)       | `integer`                  | GeneralStatus (lưu dạng int) |

> **Lưu ý:** Không có DEFAULT value ở cấp PostgreSQL. Default value được xử lý hoàn toàn ở C# Entity class (vd: `Status = GeneralStatus.Active`, `CreatedAt = DateTime.UtcNow`).

### 7.4 Database Recommendations — Đã áp dụng

| Item                    | Recommendation                                                          | Status |
| ----------------------- | ----------------------------------------------------------------------- | ------ |
| **Storage Engine**      | PostgreSQL                                                              | ✅ OK  |
| **Charset**             | UTF-8                                                                   | ✅ OK  |
| **Migration Tool**      | EF Core Migrations (5 migrations applied)                               | ✅ OK  |
| **Table Naming**        | PascalCase + CAT\_ prefix                                               | ✅ OK  |
| **Column Naming**       | PascalCase: `CreatedAt`, `SortOrder`, `IsDefault`                       | ✅ OK  |
| **Soft Delete**         | Status = -1 (Deleted), không xóa vật lý                                 | ✅ OK  |
| **Self-referencing FK** | On Delete: NoAction (không cascade)                                     | ✅ OK  |
| **Audit**               | CreatedAt, UpdatedAt tự động gán qua SaveChangesAsync (DateTime.UtcNow) | ✅ OK  |
| **Identity PK**         | `integer` auto-increment (các bảng catalog)                             | ✅ OK  |
| **Default Values**      | Xử lý ở C# Entity class, không set DEFAULT ở PostgreSQL                 | ✅ OK  |
| **Seed Roles/Admin**    | Via migration (RoleConfiguration + UserConfiguration)                   | ✅ OK  |

---

## 8. Thiết kế API

### 8.1 API Base URL

```
Base URL: /api
Content-Type: application/json
Authentication: Bearer JWT
Response Envelope: ResultModel
```

### 8.2 API Endpoint Mapping

Mỗi catalog có **14 endpoints** (CRUD + mở rộng).

#### Catalog Subject Categories

| #   | Method | Endpoint                                        | Description                       | Permission  |
| --- | ------ | ----------------------------------------------- | --------------------------------- | ----------- |
| 1   | GET    | `/api/catalog-subject-categories`               | List (phân trang, search, filter) | Viewer+     |
| 2   | GET    | `/api/catalog-subject-categories/{id}`          | Detail                            | Viewer+     |
| 3   | POST   | `/api/catalog-subject-categories`               | Create                            | Maintainer+ |
| 4   | PUT    | `/api/catalog-subject-categories/{id}`          | Update                            | Maintainer+ |
| 5   | PATCH  | `/api/catalog-subject-categories/{id}/status`   | Change Status (Active/InActive)   | Maintainer+ |
| 6   | DELETE | `/api/catalog-subject-categories/{id}`          | Soft Delete (Status=Deleted)      | Admin       |
| 7   | POST   | `/api/catalog-subject-categories/bulk-delete`   | Bulk Delete                       | Admin       |
| 8   | POST   | `/api/catalog-subject-categories/{id}/restore`  | Restore (Status=Active)           | Admin       |
| 9   | GET    | `/api/catalog-subject-categories/dropdown`      | Dropdown (danh sách cho combobox) | Viewer+     |
| 10  | GET    | `/api/catalog-subject-categories/tree`          | Tree (cấu trúc cây đầy đủ)        | Viewer+     |
| 11  | POST   | `/api/catalog-subject-categories/import`        | Import                            | Maintainer+ |
| 12  | GET    | `/api/catalog-subject-categories/export`        | Export                            | Viewer+     |
| 13  | GET    | `/api/catalog-subject-categories/check-code`    | Check Code tồn tại                | Maintainer+ |
| 14  | GET    | `/api/catalog-subject-categories/{id}/children` | Lấy danh sách con trực tiếp       | Viewer+     |

#### Catalog DocumentTypes (Catalog không cây, không ParentId)

| #   | Method | Endpoint                                   | Permission  |
| --- | ------ | ------------------------------------------ | ----------- |
| 1   | GET    | `/api/catalog-document-types`              | Viewer+     |
| 2   | GET    | `/api/catalog-document-types/{id}`         | Viewer+     |
| 3   | POST   | `/api/catalog-document-types`              | Maintainer+ |
| 4   | PUT    | `/api/catalog-document-types/{id}`         | Maintainer+ |
| 5   | PATCH  | `/api/catalog-document-types/{id}/status`  | Maintainer+ |
| 6   | DELETE | `/api/catalog-document-types/{id}`         | Admin       |
| 7   | POST   | `/api/catalog-document-types/bulk-delete`  | Admin       |
| 8   | POST   | `/api/catalog-document-types/{id}/restore` | Admin       |
| 9   | GET    | `/api/catalog-document-types/dropdown`     | Viewer+     |
| 10  | POST   | `/api/catalog-document-types/import`       | Maintainer+ |
| 11  | GET    | `/api/catalog-document-types/export`       | Viewer+     |
| 12  | GET    | `/api/catalog-document-types/check-code`   | Maintainer+ |

> **Không có:** tree, children (vì không có ParentId)

#### Catalog Provinces

| #   | Method | Endpoint                               | Permission  |
| --- | ------ | -------------------------------------- | ----------- |
| 1   | GET    | `/api/catalog-provinces`               | Viewer+     |
| 2   | GET    | `/api/catalog-provinces/{id}`          | Viewer+     |
| 3   | POST   | `/api/catalog-provinces`               | Maintainer+ |
| 4   | PUT    | `/api/catalog-provinces/{id}`          | Maintainer+ |
| 5   | PATCH  | `/api/catalog-provinces/{id}/status`   | Maintainer+ |
| 6   | DELETE | `/api/catalog-provinces/{id}`          | Admin       |
| 7   | POST   | `/api/catalog-provinces/bulk-delete`   | Admin       |
| 8   | POST   | `/api/catalog-provinces/{id}/restore`  | Admin       |
| 9   | GET    | `/api/catalog-provinces/dropdown`      | Viewer+     |
| 10  | GET    | `/api/catalog-provinces/tree`          | Viewer+     |
| 11  | POST   | `/api/catalog-provinces/import`        | Maintainer+ |
| 12  | GET    | `/api/catalog-provinces/export`        | Viewer+     |
| 13  | GET    | `/api/catalog-provinces/check-code`    | Maintainer+ |
| 14  | GET    | `/api/catalog-provinces/{id}/children` | Viewer+     |

#### Catalog Occupations

| #    | Method                           | Endpoint                     | Permission |
| ---- | -------------------------------- | ---------------------------- | ---------- |
| 1-14 | (Giống CatalogSubjectCategories) | /api/catalog-occupations/... | —          |

#### Catalog DocumentCategories

| #    | Method                           | Endpoint                             | Permission |
| ---- | -------------------------------- | ------------------------------------ | ---------- |
| 1-14 | (Giống CatalogSubjectCategories) | /api/catalog-document-categories/... | —          |

#### Catalog CourseCategories

| #    | Method                           | Endpoint                           | Permission |
| ---- | -------------------------------- | ---------------------------------- | ---------- |
| 1-14 | (Giống CatalogSubjectCategories) | /api/catalog-course-categories/... | —          |

#### Catalog CourseTypes (không cây)

| #    | Method                       | Endpoint                      | Permission |
| ---- | ---------------------------- | ----------------------------- | ---------- |
| 1-12 | (Giống CatalogDocumentTypes) | /api/catalog-course-types/... | —          |

#### Catalog ExamCategories

| #    | Method                           | Endpoint                         | Permission |
| ---- | -------------------------------- | -------------------------------- | ---------- |
| 1-14 | (Giống CatalogSubjectCategories) | /api/catalog-exam-categories/... | —          |

#### Catalog VoucherTypes (không cây)

| #    | Method                       | Endpoint                       | Permission |
| ---- | ---------------------------- | ------------------------------ | ---------- |
| 1-12 | (Giống CatalogDocumentTypes) | /api/catalog-voucher-types/... | —          |

#### Catalog Tags (không cây, không IsDefault)

| #   | Method | Endpoint                       | Permission  |
| --- | ------ | ------------------------------ | ----------- |
| 1   | GET    | /api/catalog-tags              | Viewer+     |
| 2   | GET    | /api/catalog-tags/{id}         | Viewer+     |
| 3   | POST   | /api/catalog-tags              | Maintainer+ |
| 4   | PUT    | /api/catalog-tags/{id}         | Maintainer+ |
| 5   | PATCH  | /api/catalog-tags/{id}/status  | Maintainer+ |
| 6   | DELETE | /api/catalog-tags/{id}         | Admin       |
| 7   | POST   | /api/catalog-tags/bulk-delete  | Admin       |
| 8   | POST   | /api/catalog-tags/{id}/restore | Admin       |
| 9   | GET    | /api/catalog-tags/dropdown     | Viewer+     |
| 10  | POST   | /api/catalog-tags/import       | Maintainer+ |
| 11  | GET    | /api/catalog-tags/export       | Viewer+     |
| 12  | GET    | /api/catalog-tags/check-code   | Maintainer+ |

#### Catalog InstructorApplicationRequirements (không cây)

| #    | Method                       | Endpoint                                             | Permission |
| ---- | ---------------------------- | ---------------------------------------------------- | ---------- |
| 1-12 | (Giống CatalogDocumentTypes) | /api/catalog-instructor-application-requirements/... | —          |

#### Catalog Levels (không cây)

| #    | Method                       | Endpoint                | Permission |
| ---- | ---------------------------- | ----------------------- | ---------- |
| 1-12 | (Giống CatalogDocumentTypes) | /api/catalog-levels/... | —          |

#### Catalog GradingRules (không cây)

| #    | Method                       | Endpoint                       | Permission |
| ---- | ---------------------------- | ------------------------------ | ---------- |
| 1-12 | (Giống CatalogDocumentTypes) | /api/catalog-grading-rules/... | —          |

### 8.3 Chi tiết API (mẫu cho CatalogSubjectCategory)

#### 8.3.1 GET List (có phân trang + tìm kiếm)

```
GET /api/catalog-subject-categories?keyword=toan&status=1&pageIndex=1&pageSize=20&sortBy=sortOrder&sortDirection=asc
```

**Response 200:**

```json
{
    "success": true,
    "error": "",
    "data": {
        "pageIndex": 1,
        "pageSize": 20,
        "totalRecords": 5,
        "totalPages": 1,
        "records": [
            {
                "id": 1,
                "code": "SUBJ-MATH",
                "name": "Toán học",
                "description": "Các môn toán",
                "parentId": null,
                "parentName": null,
                "isDefault": false,
                "sortOrder": 1,
                "status": 1,
                "createdAt": "2026-07-08T10:00:00",
                "childrenCount": 3
            }
        ]
    }
}
```

**Query Parameters:**
| Param | Type | Required | Description |
|-------|------|----------|-------------|
| keyword | string | No | Tìm kiếm theo Name, Code (không dấu) |
| status | int | No | 1=Active, 0=InActive, -1=Deleted. Mặc định: Active+InActive |
| parentId | int | No | Lọc theo ParentId (null = root) |
| isDefault | bool | No | Lọc IsDefault |
| pageIndex | int | No | Mặc định 1 |
| pageSize | int | No | Mặc định 20, tối đa 100 |
| sortBy | string | No | sortOrder, name, createdAt, code. Mặc định: sortOrder |
| sortDirection | string | No | asc, desc. Mặc định: asc |

**Error Status:**

- 401: Unauthorized
- 403: Forbidden

#### 8.3.2 GET Detail

```
GET /api/catalog-subject-categories/{id}
```

**Path Parameter:** `id` (int, required)

**Response 200:**

```json
{
    "success": true,
    "data": {
        "id": 1,
        "code": "SUBJ-MATH",
        "name": "Toán học",
        "description": "Các môn toán",
        "parentId": null,
        "parentName": null,
        "parentCode": null,
        "isDefault": false,
        "sortOrder": 1,
        "status": 1,
        "createdAt": "2026-07-08T10:00:00",
        "createdBy": "admin@edumy.vn",
        "children": [
            {
                "id": 2,
                "code": "SUBJ-ALG",
                "name": "Đại số",
                "parentId": 1,
                "parentName": "Toán học",
                "children": []
            }
        ]
    }
}
```

**Error Status:**

- 404: Not Found — `{ "success": false, "error": "CatalogSubjectCategory không tìm thấy với Id = {id}" }`
- 401: Unauthorized

#### 8.3.3 POST Create

```
POST /api/catalog-subject-categories
```

**Request Body:**

```json
{
    "code": "SUBJ-CALC",
    "name": "Giải tích",
    "description": "Các môn giải tích",
    "parentId": 1,
    "isDefault": false,
    "sortOrder": 2
}
```

**Validation Rules:**
| Field | Rule | Error Message |
|-------|------|---------------|
| code | Required, Max 50, Regex: `^[A-Za-z0-9\-_]+$` | Code là bắt buộc / Code tối đa 50 ký tự / Code không hợp lệ |
| name | Required, Max 255 | Name là bắt buộc / Name tối đa 255 ký tự |
| parentId | Phải tồn tại (nếu có) | CatalogSubjectCategory cha không tồn tại |
| code | Duplicate Check | Code đã tồn tại |

**Response 201:**

```json
{
    "success": true,
    "error": "",
    "data": true
}
```

**Error Status:**

- 400: Validation Error — `{ "success": false, "error": "Code đã tồn tại" }`
- 400: Parent not found — `{ "success": false, "error": "CatalogSubjectCategory cha không tồn tại với Id = {parentId}" }`
- 409: Duplicate Code — `{ "success": false, "error": "Code 'SUBJ-CALC' đã tồn tại" }`

#### 8.3.4 PUT Update

```
PUT /api/catalog-subject-categories/{id}
```

**Path Parameter:** `id` (int, required)

**Request Body:**

```json
{
    "name": "Giải tích nâng cao",
    "description": "Các môn giải tích nâng cao",
    "parentId": 1,
    "isDefault": false,
    "sortOrder": 2
}
```

> **Lưu ý:** Code không có trong Update. Code không thay đổi.

**Validation Rules:**
| Field | Rule | Error Message |
|-------|------|---------------|
| name | Required, Max 255 | — |
| parentId | Phải tồn tại (nếu có) | — |
| parentId | Không được tự tham chiếu | ParentId không thể trùng với Id |

**Response 200:**

```json
{
    "success": true,
    "error": "",
    "data": true
}
```

**Error Status:**

- 400: Self-reference
- 404: Not Found

#### 8.3.5 PATCH Status

```
PATCH /api/catalog-subject-categories/{id}/status
```

**Request Body:**

```json
{
    "status": 0
}
```

| Value | Meaning             |
| ----- | ------------------- |
| 1     | Active              |
| 0     | InActive            |
| -1    | Deleted (chỉ Admin) |

**Validation:**

- Chỉ cho phép chuyển Active ↔ InActive qua PATCH Status.
- Muốn Deleted → dùng DELETE endpoint.
- Kiểm tra Reference trước khi set InActive.

**Response 200:**

```json
{
    "success": true,
    "data": true
}
```

**Error Status:**

- 400: Đang được tham chiếu, không thể InActive
- 404: Not Found

#### 8.3.6 DELETE (Soft Delete)

```
DELETE /api/catalog-subject-categories/{id}
```

**Path Parameter:** `id` (int, required)

**Business Logic:**

1. Kiểm tra entity tồn tại.
2. Kiểm tra Reference (nếu có module tham chiếu → từ chối).
3. Kiểm tra có Child không (nếu có ParentId và còn con → từ chối).
4. Set `Status = -1 (Deleted)`.
5. Lưu.

**Response 200:**

```json
{
    "success": true,
    "data": true
}
```

**Error Status:**

- 400: Đang được tham chiếu
- 400: Còn danh mục con
- 404: Not Found

#### 8.3.7 POST Bulk Delete

```
POST /api/catalog-subject-categories/bulk-delete
```

**Request Body:**

```json
{
    "ids": [1, 2, 3]
}
```

**Response:**

```json
{
    "success": true,
    "data": {
        "successIds": [1, 3],
        "failedIds": { "2": "Đang được tham chiếu bởi Course" }
    }
}
```

#### 8.3.8 POST Restore

```
POST /api/catalog-subject-categories/{id}/restore
```

**Business Logic:**

1. Kiểm tra entity tồn tại và Status = Deleted.
2. Set `Status = 1 (Active)`.
3. Lưu.

**Response 200:**

```json
{
    "success": true,
    "data": true
}
```

**Error:**

- 400: Entity không ở trạng thái Deleted.
- 404: Not Found.

#### 8.3.9 GET Dropdown

```
GET /api/catalog-subject-categories/dropdown?parentId=1&isDefault=true
```

**Query Parameters:**
| Param | Type | Required | Description |
|-------|------|----------|-------------|
| parentId | int | No | Lọc theo cha |
| isDefault | bool | No | Lọc mặc định |

**Response 200:**

```json
{
    "success": true,
    "data": [
        {
            "id": 1,
            "code": "SUBJ-MATH",
            "name": "Toán học",
            "parentId": null,
            "isDefault": false,
            "sortOrder": 1
        }
    ]
}
```

#### 8.3.10 GET Tree

```
GET /api/catalog-subject-categories/tree?status=1
```

**Response 200:**

```json
{
    "success": true,
    "data": [
        {
            "id": 1,
            "code": "SUBJ-MATH",
            "name": "Toán học",
            "parentId": null,
            "children": [
                {
                    "id": 2,
                    "code": "SUBJ-ALG",
                    "name": "Đại số",
                    "parentId": 1,
                    "children": [
                        {
                            "id": 5,
                            "code": "SUBJ-LIN-ALG",
                            "name": "Đại số tuyến tính",
                            "parentId": 2,
                            "children": []
                        }
                    ]
                }
            ]
        }
    ]
}
```

#### 8.3.11 POST Import

```
POST /api/catalog-subject-categories/import
```

**Request Body:**

```json
{
    "rows": [
        {
            "code": "SUBJ-CALC",
            "name": "Giải tích",
            "description": "Môn giải tích",
            "parentCode": "SUBJ-MATH",
            "isDefault": false,
            "sortOrder": 3
        }
    ]
}
```

**Business Logic:**

1. Validate tất cả dòng trước (transaction).
2. Nếu có `parentCode`, tìm ID từ Code.
3. Kiểm tra Code duplicate.
4. Nếu 1 dòng lỗi → rollback toàn bộ (hoặc partial import tùy config).

**Response 200:**

```json
{
    "success": true,
    "data": {
        "totalRows": 10,
        "successRows": 8,
        "failedRows": 2,
        "errors": [
            {
                "rowIndex": 3,
                "code": "SUBJ-DUP",
                "errorMessage": "Code đã tồn tại"
            },
            {
                "rowIndex": 7,
                "code": "SUBJ-BAD",
                "errorMessage": "ParentCode không tồn tại"
            }
        ]
    }
}
```

#### 8.3.12 GET Export

```
GET /api/catalog-subject-categories/export?status=1&keyword=toan
```

**Query Parameters:**
| Param | Type | Required | Description |
|-------|------|----------|-------------|
| keyword | string | No | Lọc theo từ khóa |
| status | int | No | Lọc theo status |

**Response 200:** File binary (Excel .xlsx).

#### 8.3.13 GET Check Code

```
GET /api/catalog-subject-categories/check-code?code=SUBJ-MATH&excludeId=1
```

**Query Parameters:**
| Param | Type | Required | Description |
|-------|------|----------|-------------|
| code | string | Yes | Code cần kiểm tra |
| excludeId | int | No | ID cần loại trừ (khi update) |

**Response:**

```json
{
    "success": true,
    "data": {
        "exists": true,
        "usedBy": "CatalogSubjectCategory Id=5"
    }
}
```

#### 8.3.14 GET Children

```
GET /api/catalog-subject-categories/{id}/children
```

**Response 200:**

```json
{
    "success": true,
    "data": [
        {
            "id": 2,
            "code": "SUBJ-ALG",
            "name": "Đại số",
            "parentId": 1,
            "sortOrder": 1,
            "status": 1,
            "childrenCount": 2
        }
    ]
}
```

### 8.4 Tổng hợp Endpoints

| Catalog                           | Endpoints | Tree? | ParentId? | IsDefault? | Special                    |
| --------------------------------- | --------- | ----- | --------- | ---------- | -------------------------- |
| SubjectCategories                 | 14        | Yes   | Yes       | Yes        | —                          |
| DocumentTypes                     | 12        | No    | No        | Yes        | —                          |
| Provinces                         | 14        | Yes   | Yes       | No         | 3 cấp cố định              |
| Occupations                       | 14        | Yes   | Yes       | Yes        | —                          |
| DocumentCategories                | 14        | Yes   | Yes       | Yes        | —                          |
| CourseCategories                  | 14        | Yes   | Yes       | Yes        | —                          |
| CourseTypes                       | 12        | No    | No        | Yes        | —                          |
| ExamCategories                    | 14        | Yes   | Yes       | Yes        | —                          |
| VoucherTypes                      | 12        | No    | No        | Yes        | —                          |
| Tags                              | 12        | No    | No        | No         | Không IsDefault            |
| InstructorApplicationRequirements | 12        | No    | No        | Yes        | —                          |
| Levels                            | 12        | No    | No        | Yes        | —                          |
| GradingRules                      | 12        | No    | No        | Yes        | MinScore, MaxScore, IsPass |

---

## 9. Business Flow

### 9.1 Create Flow

**Actor:** Maintainer, Admin

**Input:** CreateRequest (Code, Name, Description, ParentId, IsDefault, SortOrder)

**Processing:**

1. Validate required fields (Code, Name).
2. Validate Code format (regex).
3. Normalize Code (trim, uppercase hóa).
4. Kiểm tra Code duplicate → nếu có → báo lỗi 409.
5. Nếu ParentId có giá trị:
    - Kiểm tra Parent tồn tại và Status ≠ Deleted.
    - Kiểm tra không tự tham chiếu (ParentId ≠ Id mới).
    - Nếu catalog có giới hạn cấp (vd: SubjectCategories max 3 cấp), kiểm tra độ sâu.
6. Nếu IsDefault = true:
    - Tìm bản ghi IsDefault hiện tại → set IsDefault = false.
7. Map CreateRequest → Entity.
8. Gán CreatedAt = now, CreatedBy = current user.
9. Gán Status = Active.
10. Add entity → SaveChanges.

**Output:** Entity mới với Id.

**Failure Cases:**

- Code đã tồn tại → 409 Conflict.
- ParentId không tồn tại → 400 Bad Request.
- Vượt quá độ sâu cây cho phép → 400 Bad Request.
- Code không đúng format → 400 Bad Request.

### 9.2 Update Flow

**Actor:** Maintainer, Admin

**Input:** Id (path), UpdateRequest (Name, Description, ParentId, IsDefault, SortOrder)

**Processing:**

1. Kiểm tra entity tồn tại (Id) → nếu không → 404.
2. Kiểm tra Status ≠ Deleted → nếu Deleted → 400.
3. Nếu ParentId có giá trị:
    - Kiểm tra Parent tồn tại.
    - Kiểm tra không tự tham chiếu (ParentId ≠ Id đang update).
    - Kiểm tra không tạo vòng lặp (Parent không phải con của entity hiện tại).
4. Nếu IsDefault thay đổi:
    - Nếu IsDefault mới = true → bỏ IsDefault của bản ghi cũ.
5. Update các field được phép.
6. Gán CreatedBy không thay đổi (giữ nguyên).
7. Update entity → SaveChanges.

**Output:** true.

**Failure Cases:**

- Entity không tồn tại → 404.
- Entity đã Deleted → 400.
- ParentId không tồn tại → 400.
- Tự tham chiếu → 400.
- Vòng lặp Parent-Child → 400.

### 9.3 Delete Flow (Soft Delete)

**Actor:** Admin

**Input:** Id (path)

**Processing:**

1. Kiểm tra entity tồn tại → nếu không → 404.
2. Kiểm tra Status ≠ Deleted → nếu đã Deleted → 400.
3. **Reference Check:** kiểm tra các module khác có đang tham chiếu entity này không.
    - Nếu có → báo lỗi 409 "Không thể xóa. Đang được tham chiếu bởi ...".
4. **Child Check:** nếu catalog có ParentId, kiểm tra còn Child không.
    - Nếu còn Child → báo lỗi 400 "Không thể xóa danh mục cha. Còn {n} danh mục con."
5. Set Status = Deleted (-1).
6. SaveChanges.

**Output:** true.

**Failure Cases:**

- Entity không tồn tại → 404.
- Đã Deleted → 400.
- Đang được tham chiếu → 409.
- Còn Child → 400.

### 9.4 Status Change Flow (Active ↔ InActive)

**Actor:** Maintainer, Admin

**Input:** Id (path), StatusChangeRequest (status: 0 hoặc 1)

**Processing:**

1. Kiểm tra entity tồn tại → nếu không → 404.
2. Kiểm tra Status ≠ Deleted → nếu Deleted → 400.
3. Nếu chuyển sang InActive (0):
    - **Reference Check:** kiểm tra module khác có tham chiếu không.
    - Nếu có → 409 "Không thể InActive. Đang được tham chiếu bởi ...".
4. Update Status.
5. SaveChanges.

**Output:** true.

**Failure Cases:**

- Entity không tồn tại → 404.
- Đã Deleted → 400.
- Đang được tham chiếu (khi InActive) → 409.

### 9.5 Restore Flow

**Actor:** Admin

**Input:** Id (path)

**Processing:**

1. Kiểm tra entity tồn tại → nếu không → 404.
2. Kiểm tra Status == Deleted → nếu không → 400 "Entity không ở trạng thái Deleted".
3. Set Status = Active (1).
4. SaveChanges.

**Output:** true.

**Failure Cases:**

- Entity không tồn tại → 404.
- Status ≠ Deleted → 400.

### 9.6 Search Flow

**Actor:** Viewer, Maintainer, Admin

**Input:** SearchRequest (keyword, status, parentId, isDefault, pageIndex, pageSize, sortBy, sortDirection)

**Processing:**

1. Xây dựng query động:
    - Status filter mặc định: Active + InActive (nếu không truyền status).
    - Nếu có keyword → tìm kiếm LIKE trên Name và Code (không dấu).
    - Nếu có parentId → filter theo ParentId (null = root).
    - Nếu có isDefault → filter IsDefault.
2. Sort:
    - Mặc định: SortOrder ASC, Id DESC.
    - Nếu có sortBy/sortDirection → apply.
3. Phân trang: Skip + Take.
4. Map entity → ListResponse (bao gồm ChildrenCount cho catalog cây).
5. Trả về PagingResponse.

**Output:** PagingResponse<ListResponse>.

**Failure Cases:**

- PageSize > 100 → 400.

### 9.7 Import Flow

**Actor:** Maintainer, Admin

**Input:** ImportRequest (list of rows)

**Processing:**

1. Validate Rows không rỗng → nếu rỗng → 400.
2. Duyệt từng dòng, validate:
    - Code, Name required.
    - Code format.
    - Code duplicate trong file (kiểm tra nội bộ).
    - Code duplicate trong DB.
    - ParentCode có tồn tại trong DB (nếu có).
3. Nếu tất cả đều valid → transaction:
    - Insert hoặc Update từng dòng (tùy config: upsert hoặc chỉ insert).
    - Nếu IsDefault → bỏ IsDefault cũ.
4. Nếu có lỗi → rollback (hoặc partial import tùy config).

**Output:** ImportResponse (totalRows, successRows, failedRows, errors).

**Failure Cases:**

- File rỗng → 400.
- Dòng lỗi → trả về danh sách lỗi.

### 9.8 Export Flow

**Actor:** Viewer, Maintainer, Admin

**Input:** keyword, status (query params)

**Processing:**

1. Query dữ liệu theo filter (Status ≠ Deleted).
2. Map entity → ExportRow.
3. Sinh file Excel (.xlsx) với các cột: Code, Name, Description, ParentCode, IsDefault, SortOrder, Status.
4. Trả về file.

**Output:** File Excel binary.

---

## 10. Validation

### 10.1 Field Validation Matrix

| Field       | Type    | Required | MaxLength | MinLength | Regex               | Additional                   |
| ----------- | ------- | -------- | --------- | --------- | ------------------- | ---------------------------- |
| Code        | string  | Yes      | 50        | 1         | `^[A-Za-z0-9\-_]+$` | Unique, không đổi sau tạo    |
| Name        | string  | Yes      | 255       | 1         | —                   | —                            |
| Description | string  | No       | 4000      | —         | —                   | —                            |
| ParentId    | int?    | No       | —         | —         | —                   | Phải tồn tại, không self-ref |
| IsDefault   | bool    | No       | —         | —         | —                   | Only one true per catalog    |
| SortOrder   | int     | No       | —         | 0         | —                   | ≥ 0                          |
| Status      | int     | Yes      | —         | —         | —                   | Chỉ: -1, 0, 1                |
| MinScore    | decimal | Yes      | —         | 0         | —                   | ≥ 0                          |
| MaxScore    | decimal | Yes      | —         | 0         | —                   | ≥ MinScore                   |
| IsPass      | bool    | No       | —         | —         | —                   | —                            |

### 10.2 Business Validation Rules Detail

| Validation ID | Rule                                         | Error Message                                              | HTTP Status |
| ------------- | -------------------------------------------- | ---------------------------------------------------------- | ----------- |
| VAL-001       | Code không được để trống                     | "Code là bắt buộc"                                         | 400         |
| VAL-002       | Code tối đa 50 ký tự                         | "Code tối đa 50 ký tự"                                     | 400         |
| VAL-003       | Code chỉ chứa chữ, số, gạch ngang, gạch dưới | "Code không hợp lệ. Chỉ chấp nhận chữ, số, -, \_"          | 400         |
| VAL-004       | Code đã tồn tại trong DB                     | "Code '{code}' đã tồn tại"                                 | 409         |
| VAL-005       | Name không được để trống                     | "Name là bắt buộc"                                         | 400         |
| VAL-006       | Name tối đa 255 ký tự                        | "Name tối đa 255 ký tự"                                    | 400         |
| VAL-007       | ParentId không tồn tại                       | "{EntityName} cha không tồn tại với Id = {parentId}"       | 400         |
| VAL-008       | ParentId tự tham chiếu                       | "ParentId không thể trùng với Id"                          | 400         |
| VAL-009       | Vòng lặp Parent-Child                        | "Không thể tạo vòng lặp Parent-Child"                      | 400         |
| VAL-010       | Vượt quá độ sâu tối đa                       | "Chỉ được phép tối đa {maxLevel} cấp"                      | 400         |
| VAL-011       | Còn Child, không thể xóa                     | "Không thể xóa. Còn {count} danh mục con"                  | 400         |
| VAL-012       | Đang được tham chiếu, không thể xóa          | "Không thể xóa. Đang được tham chiếu bởi {module}"         | 409         |
| VAL-013       | Đang được tham chiếu, không thể InActive     | "Không thể vô hiệu hóa. Đang được tham chiếu bởi {module}" | 409         |
| VAL-014       | Entity đã Deleted                            | "Entity đã ở trạng thái Deleted"                           | 400         |
| VAL-015       | Entity không ở trạng thái Deleted            | "Entity không ở trạng thái Deleted để Restore"             | 400         |
| VAL-016       | SortOrder không được âm                      | "SortOrder phải >= 0"                                      | 400         |
| VAL-017       | MaxScore phải >= MinScore                    | "MaxScore phải lớn hơn hoặc bằng MinScore"                 | 400         |
| VAL-018       | Import rows không được rỗng                  | "Danh sách import không được rỗng"                         | 400         |
| VAL-019       | PageSize vượt quá giới hạn                   | "PageSize tối đa 100"                                      | 400         |

### 10.3 Validation Layer Architecture

Validation được thực hiện ở 2 tầng:

1. **Controller Layer** (ModelState):
    - DataAnnotation trên DTO (Required, MaxLength, RegularExpression).
    - Kiểm tra `ModelState.IsValid` đầu mỗi action.

2. **Service Layer** (Business Validation):
    - Duplicate check (Code).
    - Reference check.
    - Parent/Child validation.
    - Transactional consistency.

---

## 11. Permission

### 11.1 Role Definitions

| Role           | Mô tả                                                                        |
| -------------- | ---------------------------------------------------------------------------- |
| **Admin**      | Quyền cao nhất. Full CRUD + Delete + Restore + Import/Export.                |
| **Maintainer** | Quyền quản trị danh mục. Create, Update, Disable, Import. Không được Delete. |
| **Viewer**     | Chỉ đọc. View list, detail, dropdown, export.                                |

### 11.2 Permission Matrix

| Action                         | Admin | Maintainer | Viewer |
| ------------------------------ | ----- | ---------- | ------ |
| GET List (Search)              | ✓     | ✓          | ✓      |
| GET Detail                     | ✓     | ✓          | ✓      |
| GET Dropdown                   | ✓     | ✓          | ✓      |
| GET Tree                       | ✓     | ✓          | ✓      |
| GET Children                   | ✓     | ✓          | ✓      |
| GET Export                     | ✓     | ✓          | ✓      |
| GET Check Code                 | ✓     | ✓          | ✓      |
| POST Create                    | ✓     | ✓          | ✗      |
| PUT Update                     | ✓     | ✓          | ✗      |
| PATCH Status (Active/InActive) | ✓     | ✓          | ✗      |
| DELETE (Soft Delete)           | ✓     | ✗          | ✗      |
| POST Bulk Delete               | ✓     | ✗          | ✗      |
| POST Restore                   | ✓     | ✗          | ✗      |
| POST Import                    | ✓     | ✓          | ✗      |

### 11.3 Authorization Implementation Note

- Sử dụng global `[Authorize]` filter (đã cấu hình trong Program.cs).
- Trong Controller, dùng `[Authorize(Roles = "Admin,Maintainer")]` cho các endpoint yêu cầu Maintainer+.
- Dùng `[Authorize(Roles = "Admin")]` cho Delete/Restore.
- Các endpoint GET có thể dùng `[AllowAnonymous]` nếu catalog cần public (ví dụ: provinces, tags). Mặc định là authenticated.

---

## 12. Error Handling

### 12.1 Error Codes & HTTP Status

| HTTP Status | Error Code       | Ý nghĩa                                 | Xử lý                     |
| ----------- | ---------------- | --------------------------------------- | ------------------------- |
| 400         | VALIDATION_ERROR | Lỗi validate dữ liệu đầu vào            | Trả về message lỗi cụ thể |
| 401         | UNAUTHORIZED     | Chưa đăng nhập                          | Middleware xử lý          |
| 403         | FORBIDDEN        | Không có quyền                          | Middleware xử lý          |
| 404         | NOT_FOUND        | Entity không tồn tại                    | Throw NotFoundException   |
| 409         | CONFLICT         | Xung đột dữ liệu (duplicate, reference) | Trả về message cụ thể     |
| 500         | INTERNAL_ERROR   | Lỗi hệ thống                            | Log + trả về 500          |

### 12.2 Business Exceptions

| Exception                    | Khi nào throw        | Message mẫu                                             |
| ---------------------------- | -------------------- | ------------------------------------------------------- |
| `NotFoundException`          | Entity không tồn tại | "CatalogSubjectCategory không tìm thấy với Id = 99"     |
| `DuplicateCodeException`     | Code đã tồn tại      | "Code 'SUBJ-MATH' đã tồn tại"                           |
| `ReferenceExistsException`   | Đang được tham chiếu | "Không thể xóa. Đang được tham chiếu bởi Course (Id=5)" |
| `ChildExistsException`       | Còn danh mục con     | "Không thể xóa. Còn 3 danh mục con"                     |
| `InvalidParentException`     | ParentId lỗi         | "CatalogSubjectCategory cha không tồn tại với Id = 99"  |
| `SelfReferenceException`     | Tự tham chiếu        | "ParentId không thể trùng với Id"                       |
| `CircularReferenceException` | Vòng lặp cha con     | "Không thể tạo vòng lặp Parent-Child"                   |
| `InvalidStatusException`     | Status không hợp lệ  | "Entity đã ở trạng thái Deleted"                        |
| `MaxLevelExceededException`  | Vượt quá độ sâu      | "Chỉ được phép tối đa 3 cấp"                            |
| `InvalidScoreRangeException` | MinScore > MaxScore  | "MaxScore phải lớn hơn hoặc bằng MinScore"              |

### 12.3 Exception Handling Flow

```
Controller Action
    → Service Method
        → Business Validation Fail → throw BusinessException
            → ApiExceptionFilterAttribute bắt
                → Xác định HTTP Status
                → Wrap trong ResultModel { Success=false, Error=message }
                → Trả về response
        → Success → return Ok(data)
            → ReturnResponseAttribute wrap trong ResultModel { Success=true, Data=data }
```

### 12.4 Error Response Format

```json
// Validation Error (400)
{
    "success": false,
    "error": "Code là bắt buộc; Name tối đa 255 ký tự"
}

// Not Found (404)
{
    "success": false,
    "error": "CatalogSubjectCategory không tìm thấy với Id = 99"
}

// Conflict (409)
{
    "success": false,
    "error": "Code 'SUBJ-MATH' đã tồn tại"
}

// Reference Exists (409)
{
    "success": false,
    "error": "Không thể xóa. Đang được tham chiếu bởi module Course"
}

// Forbidden (403)
{
    "success": false,
    "error": "Bạn không có quyền thực hiện hành động này"
}
```

---

## 13. Sequence

### 13.1 Create Sequence

```
[Client]                    [Controller]                [Service]                   [Repository]            [Database]
    |                            |                          |                           |                       |
    |--- POST CreateRequest ---->|                          |                           |                       |
    |                            |--- Validate ModelState --|                           |                       |
    |                            |     (nếu lỗi → 400)      |                           |                       |
    |                            |                          |                           |                       |
    |                            |--- CheckDuplicate(code)->|                           |                       |
    |                            |                          |--- IsDuplicateCode() ---->|                       |
    |                            |                          |<-- bool ------------------|                       |
    |                            |     (nếu duplicate → 409)|                           |                       |
    |                            |                          |                           |                       |
    |                            |--- ValidateParentId() -->|                           |                       |
    |                            |                          |--- GetById(parentId) ---->|                       |
    |                            |                          |<-- entity ----------------|                       |
    |                            |     (nếu invalid → 400)  |                           |                       |
    |                            |                          |                           |                       |
    |                            |--- HandleIsDefault() --->|                           |                       |
    |                            |                          |--- Get(isDefault=true) --->|                       |
    |                            |                          |<-- oldDefault ------------|                       |
    |                            |                          |--- Update(oldDefault) ---->|                       |
    |                            |                          |                           |                       |
    |                            |--- Map & Add ----------->|                           |                       |
    |                            |                          |--- Add(entity) ----------->|                       |
    |                            |                          |--- SaveChanges() --------->|--- INSERT ---------->|
    |                            |                          |                           |                       |
    |<-- 201 { success: true } --|                          |                           |                       |
```

### 13.2 Delete Sequence

```
[Client]                  [Controller]              [Service]                 [Repository]          [Database]
    |                          |                        |                         |                     |
    |--- DELETE /{id} -------->|                        |                         |                     |
    |                          |--- GetById(id) ------->|                         |                     |
    |                          |                        |--- GetById ------------->|                     |
    |                          |                        |<-- entity --------------|                     |
    |                          |   (null → 404)         |                         |                     |
    |                          |                        |                         |                     |
    |                          |--- CheckReference(id)->|                         |                     |
    |                          |                        |--- Query reference ----->|                     |
    |                          |                        |<-- count ---------------|                     |
    |                          |   (>0 → 409)           |                         |                     |
    |                          |                        |                         |                     |
    |                          |--- CheckChildren(id) ->|                         |                     |
    |                          |                        |--- GetMany(parentId) --->|                     |
    |                          |                        |<-- children ------------|                     |
    |                          |   (>0 → 400)           |                         |                     |
    |                          |                        |                         |                     |
    |                          |--- SoftDelete -------->|                         |                     |
    |                          |                        |--- Update(Status=-1) --->|                     |
    |                          |                        |--- SaveChanges() ------->|--- UPDATE --------->|
    |                          |                        |                         |                     |
    |<-- 200 { success: true } |                        |                         |                     |
```

### 13.3 Search/Paging Sequence

```
[Client]                  [Controller]              [Service]                 [Repository]          [Database]
    |                          |                        |                         |                     |
    |--- GET /?keyword=&... -->|                        |                         |                     |
    |                          |--- BuildExpression --->|                         |                     |
    |                          |                        |                         |                     |
    |                          |--- Count ------------>|                         |                     |
    |                          |                        |--- Count(where) -------->|                     |
    |                          |                        |<-- total ---------------|                     |
    |                          |                        |                         |                     |
    |                          |--- Query ------------->|                         |                     |
    |                          |                        |--- GetMany(where,       |                     |
    |                          |                        |         orderBy,        |                     |
    |                          |                        |         skip, take) ---->|                     |
    |                          |                        |<-- entities ------------|                     |
    |                          |                        |                         |                     |
    |                          |--- Map to DTO -------->|                         |                     |
    |                          |                        |                         |                     |
    |<-- 200 { data: {        |                        |                         |                     |
    |    records: [...],      |                        |                         |                     |
    |    totalRecords: N } }  |                        |                         |                     |
```

### 13.4 Import Sequence

```
[Client]                  [Controller]              [Service]                 [Repository]          [Database]
    |                          |                        |                         |                     |
    |--- POST Import --------->|                        |                         |                     |
    |                          |--- ValidateRows ------->|                         |                     |
    |                          |                        |--- Check duplicate      |                     |
    |                          |                        |    trong file           |                     |
    |                          |                        |--- Check duplicate DB ->|                     |
    |                          |                        |<-- results -------------|                     |
    |                          |                        |                         |                     |
    |                          |   (nếu lỗi → trả về    |                         |                     |
    |                          |    ImportResponse với   |                         |                     |
    |                          |    danh sách lỗi)       |                         |                     |
    |                          |                        |                         |                     |
    |                          |--- BeginTransaction --->|                         |                     |
    |                          |                        |--- AddRange ------------>|                     |
    |                          |                        |--- SaveChanges() ------->|--- INSERT BULK ---->|
    |                          |                        |--- Commit ------------->|                     |
    |                          |                        |                         |                     |
    |<-- 200 { data: {        |                        |                         |                     |
    |    totalRows: N,        |                        |                         |                     |
    |    successRows: N,      |                        |                         |                     |
    |    failedRows: N } }    |                        |                         |                     |
```

---

## 14. Thiết kế thư mục

### 14.1 Cấu trúc Controllers

```
Presentation.SystemManagement.API/Controllers/
├── CatalogSubjectCategoriesController.cs
├── CatalogDocumentTypesController.cs
├── CatalogProvincesController.cs
├── CatalogOccupationsController.cs
├── CatalogDocumentCategoriesController.cs
├── CatalogCourseCategoriesController.cs
├── CatalogCourseTypesController.cs
├── CatalogExamCategoriesController.cs
├── CatalogVoucherTypesController.cs
├── CatalogTagsController.cs
├── CatalogInstructorApplicationRequirementsController.cs
├── CatalogLevelsController.cs
└── CatalogGradingRulesController.cs
```

### 14.2 Cấu trúc Services

```
Presentation.Services/Interfaces/
├── ICatalogService.cs                          # Generic interface
├── ICatalogSubjectCategoryService.cs
├── ICatalogDocumentTypeService.cs
├── ICatalogProvinceService.cs
├── ICatalogOccupationService.cs
├── ICatalogDocumentCategoryService.cs
├── ICatalogCourseCategoryService.cs
├── ICatalogCourseTypeService.cs
├── ICatalogExamCategoryService.cs
├── ICatalogVoucherTypeService.cs
├── ICatalogTagService.cs
├── ICatalogInstructorApplicationRequirementService.cs
├── ICatalogLevelService.cs
└── ICatalogGradingRuleService.cs

Presentation.Services/Services/
├── CatalogService.cs                          # Generic implementation
├── CatalogSubjectCategoryService.cs
├── CatalogDocumentTypeService.cs
├── CatalogProvinceService.cs
├── CatalogOccupationService.cs
├── CatalogDocumentCategoryService.cs
├── CatalogCourseCategoryService.cs
├── CatalogCourseTypeService.cs
├── CatalogExamCategoryService.cs
├── CatalogVoucherTypeService.cs
├── CatalogTagService.cs
├── CatalogInstructorApplicationRequirementService.cs
├── CatalogLevelService.cs
└── CatalogGradingRuleService.cs
```

### 14.3 Cấu trúc Models

```
Presentation.Models/
├── CatalogSubjectCategory/
│   ├── CatalogSubjectCategory.cs              # Entity
│   ├── CatalogSubjectCategoryCreateRequest.cs
│   ├── CatalogSubjectCategoryUpdateRequest.cs
│   ├── CatalogSubjectCategoryDetailResponse.cs
│   ├── CatalogSubjectCategoryListResponse.cs
│   ├── CatalogSubjectCategoryDropdownResponse.cs
│   ├── CatalogSubjectCategoryTreeResponse.cs
│   ├── CatalogSubjectCategorySearchRequest.cs
│   ├── CatalogSubjectCategoryImportRequest.cs
│   └── CatalogSubjectCategoryImportResponse.cs
├── CatalogDocumentType/
│   └── (tương tự 10 files)
├── CatalogProvince/
│   └── (tương tự — không IsDefault)
├── CatalogOccupation/
│   └── (tương tự 10 files)
├── CatalogDocumentCategory/
│   └── (tương tự 10 files)
├── CatalogCourseCategory/
│   └── (tương tự 10 files)
├── CatalogCourseType/
│   └── (tương tự 9 files — không tree)
├── CatalogExamCategory/
│   └── (tương tự 10 files)
├── CatalogVoucherType/
│   └── (tương tự 9 files)
├── CatalogTag/
│   └── (tương tự 8 files — không IsDefault, không tree)
├── CatalogInstructorApplicationRequirement/
│   └── (tương tự 9 files)
├── CatalogLevel/
│   └── (tương tự 9 files)
├── CatalogGradingRule/
│   └── (tương tự 9 files + MinScore, MaxScore, IsPass)
└── Common/
    ├── CatalogSearchRequest.cs
    ├── PagingResponse.cs
    ├── CatalogImportRequest.cs
    ├── CatalogImportResponse.cs
    ├── CatalogExportResponse.cs
    ├── BulkDeleteRequest.cs
    ├── BulkDeleteResponse.cs
    ├── StatusChangeRequest.cs
    └── CheckCodeResponse.cs
```

### 14.4 Cấu trúc Extensions

```
Presentation.Extensions/AutoMapper/
├── CatalogSubjectCategoryProfile.cs
├── CatalogDocumentTypeProfile.cs
├── CatalogProvinceProfile.cs
├── CatalogOccupationProfile.cs
├── CatalogDocumentCategoryProfile.cs
├── CatalogCourseCategoryProfile.cs
├── CatalogCourseTypeProfile.cs
├── CatalogExamCategoryProfile.cs
├── CatalogVoucherTypeProfile.cs
├── CatalogTagProfile.cs
├── CatalogInstructorApplicationRequirementProfile.cs
├── CatalogLevelProfile.cs
└── CatalogGradingRuleProfile.cs

Presentation.Extensions/Exceptions/
├── DuplicateCodeException.cs
├── ReferenceExistsException.cs
├── ChildExistsException.cs
├── InvalidParentException.cs
├── SelfReferenceException.cs
├── CircularReferenceException.cs
├── InvalidStatusException.cs
├── MaxLevelExceededException.cs
└── InvalidScoreRangeException.cs

Presentation.Extensions/Filters/
├── ApiExceptionFilterAttribute.cs
└── ReturnResponseAttribute.cs
```

---

## 15. Thiết kế Service

### 15.1 Generic Service Interface

```csharp
public interface ICatalogService<T> : IEntityServices<T> where T : BaseCatalog
{
    Task<PagingResponse<TListResponse>> SearchAsync(TSearchRequest request);
    Task<List<TDropdownResponse>> GetDropdownAsync(int? parentId, bool? isDefault);
    Task<List<TTreeResponse>> GetTreeAsync(int? status);
    Task<List<TListResponse>> GetChildrenAsync(int parentId);
    Task<bool> SoftDeleteAsync(int id);
    Task<BulkDeleteResponse> BulkDeleteAsync(List<int> ids);
    Task<bool> RestoreAsync(int id);
    Task<bool> StatusChangeAsync(int id, int newStatus);
    Task<ImportResponse> ImportAsync(ImportRequest request);
    Task<byte[]> ExportAsync(string keyword, int? status);
    Task<CheckCodeResponse> CheckCodeExistsAsync(string code, int? excludeId);
}
```

### 15.2 Generic Service Implementation

```csharp
public class CatalogService<T> : EntityServices<T>, ICatalogService<T>
    where T : BaseCatalog
{
    private readonly IRepository<T> _repository;
    private readonly IMapper _mapper;

    // Common business methods
    public virtual async Task<PagingResponse<TListResponse>> SearchAsync(...) { }
    public virtual async Task<List<TDropdownResponse>> GetDropdownAsync(...) { }
    public virtual async Task<bool> SoftDeleteAsync(int id)
    {
        // 1. Check entity exists
        // 2. Check reference (if any)
        // 3. Check children (if tree catalog)
        // 4. Set Status = Deleted
    }
    // ... các method khác
}
```

### 15.3 Catalog-Specific Services

Mỗi catalog có 1 interface + implementation riêng, kế thừa generic:

```csharp
// Interface
public interface ICatalogSubjectCategoryService
    : ICatalogService<CatalogSubjectCategory> { }

// Implementation
public class CatalogSubjectCategoryService
    : CatalogService<CatalogSubjectCategory>, ICatalogSubjectCategoryService
{
    public CatalogSubjectCategoryService(
        IRepository<CatalogSubjectCategory> repository,
        IMapper mapper) : base(repository, mapper) { }
}
```

Catalog-specific logic (override khi cần):

- **CatalogSubjectCategoryService**: Override SoftDelete để check max depth (3 cấp)
- **CatalogProvinceService**: Override để validate cấu trúc Tỉnh → Huyện → Xã
- **CatalogGradingRuleService**: Override Create/Update để validate MinScore ≤ MaxScore
- **CatalogTagService**: Override để bỏ qua IsDefault/ParentId logic

### 15.4 Controller Design

```csharp
[ApiController]
[Route("api/catalog-subject-categories")]
[Authorize]
public class CatalogSubjectCategoriesController : ControllerBase
{
    private readonly ICatalogSubjectCategoryService _service;

    public CatalogSubjectCategoriesController(ICatalogSubjectCategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] CatalogSearchRequest request)
    {
        var result = await _service.SearchAsync(request);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Maintainer")]
    public async Task<IActionResult> Create(CatalogSubjectCategoryCreateRequest request)
    {
        var result = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = result }, result);
    }

    // ... các action khác
}
```

---

## 16. Thiết kế Repository

### 16.1 Generic Repository Interface

```csharp
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task<List<T>> GetManyAsync(Expression<Func<T, bool>> predicate);
    Task<PagingResult<T>> GetPagedAsync(
        Expression<Func<T, bool>>? predicate,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy,
        int pageIndex, int pageSize);
    IQueryable<T> AsQueryable();
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    Task<T> AddAsync(T entity);
    Task AddRangeAsync(List<T> entities);
    Task UpdateAsync(T entity);
    Task UpdateRangeAsync(List<T> entities);
    Task DeleteAsync(int id);
}
```

### 16.2 Generic Repository Implementation

```csharp
public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly SystemManagementDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(SystemManagementDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual IQueryable<T> AsQueryable()
    {
        return _dbSet.AsQueryable();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<PagingResult<T>> GetPagedAsync(
        Expression<Func<T, bool>>? predicate,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy,
        int pageIndex, int pageSize)
    {
        var query = AsQueryable();
        if (predicate != null) query = query.Where(predicate);
        if (orderBy != null) query = orderBy(query);

        var total = await query.CountAsync();
        var items = await query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagingResult<T>
        {
            Items = items,
            Total = total,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }

    // ... các method CRUD khác
}
```

### 16.3 Query Composition cho Catalog Tree

Đối với catalog có cấu trúc cây, không cần repository riêng — xử lý trong Service layer:

```csharp
// Trong CatalogService.GetTreeAsync:
public async Task<List<TTreeResponse>> GetTreeAsync(int? status)
{
    // 1. Get all records (filtered by status)
    var allRecords = await _repository.GetManyAsync(
        x => status == null || x.Status == status.Value);

    // 2. Build tree in memory
    var lookup = allRecords.ToLookup(x => x.ParentId);
    var roots = lookup[null].ToList();

    return BuildTree(roots, lookup);
}

private List<TTreeResponse> BuildTree(
    List<T> nodes, ILookup<int?, T> lookup)
{
    return nodes.Select(node =>
    {
        var children = lookup[node.Id].ToList();
        return new TTreeResponse
        {
            Id = node.Id,
            Code = node.Code,
            Name = node.Name,
            ParentId = node.ParentId,
            Children = children.Any()
                ? BuildTree(children, lookup)
                : new List<TTreeResponse>()
        };
    }).ToList();
}
```

---

## 17. Implementation Notes

### 17.1 Validation Layer

- Dùng `FluentValidation` cho CreateRequest, UpdateRequest, ImportRequest.
- Tạo validator cho mỗi request type.
- Business validation (duplicate, reference) trong Service layer.

### 17.2 Mapping

- Tạo AutoMapper profile cho mỗi catalog: `Entity → DetailResponse`, `Entity → ListResponse`, `CreateRequest → Entity`.
- Tránh ánh xạ thủ công.

### 17.3 Soft Delete Pattern

- Không dùng `repository.Delete()` (Remove entity).
- Luôn set `entity.Status = GeneralStatus.Deleted` và `repository.Update(entity)`.
- Global query filter chỉ áp dụng cho `ApplicationUser` (trong `OnModelCreating`).
- CAT entities hiện không có global filter — `IsDuplicateCode` tự động loại trừ `Status == Deleted` ở service layer. Controller/service cần tự filter khi query.

### 17.4 Audit

- `CreatedAt` và `UpdatedAt` tự động gán qua `SaveChangesAsync` override trong `ApplicationDbContext` — dùng `DateTime.UtcNow`.
- Xử lý cho tất cả entity: `BaseEntity` (13 CAT + UserActionToken) + `ApplicationUser`.
- `CreatedBy` lấy từ HTTP Context User — hiện tại chưa implement (luôn set = "").
- `CreatedAt` chỉ gán khi `EntityState.Added`. `UpdatedAt` gán khi cả Added lẫn Modified.

### 17.5 Concurrency

- Không có optimistic concurrency hiện tại.
- Nếu cần, thêm `[Timestamp]` / `[ConcurrencyCheck]` vào entity.
- Transaction: Import và các thao tác bulk cần dùng transaction.

### 17.6 Reference Check Strategy

- Reference Check là trách nhiệm của **module đích** (module tham chiếu cung cấp API check).
- SystemManagement module gọi API check của module khác (qua HTTP client hoặc shared interface).
- **Hoặc:** mỗi module đăng ký reference endpoint, SystemManagement module gọi đồng bộ trước khi xóa.
- **Fallback:** Nếu chưa có module khác, Reference Check luôn trả về "không có reference".

### 17.7 IsDefault Handling

- Khi set IsDefault = true:
    1. Tìm bản ghi hiện tại có IsDefault = true trong cùng catalog.
    2. Set IsDefault = false cho bản ghi cũ.
    3. Set IsDefault = true cho bản ghi mới.
    4. Tất cả trong 1 transaction.

### 17.8 Tree Structure Handling

- Lưu parentId đơn giản (Adjacency List).
- Khi get Tree:
    1. Query tất cả bản ghi (Status ≠ Deleted).
    2. Build tree trong memory (C# recursive).
- Nếu dữ liệu lớn (>1000 records), cân nhắc cache hoặc Materialized Path.

---

## 18. Open Questions

Dưới đây là danh sách các câu hỏi BA cần xác nhận với Business Owner / Product Owner trước khi implement.

### Q-001: Reference Check Mechanism

**Câu hỏi:** Cơ chế Reference Check hoạt động như thế nào?

- Module khác có cung cấp API để SystemManagement module gọi kiểm tra không?
- Hay SystemManagement module tự query cross-module?
- Hay tạm thời bỏ qua Reference Check?

### Q-002: Catalog Subject Categories — Max Depth

**Câu hỏi:** CatalogSubjectCategories cho phép tối đa mấy cấp? (Đề xuất: 3 cấp)

- Cấp 1: Khoa học tự nhiên
- Cấp 2: Toán học
- Cấp 3: Đại số, Giải tích, Hình học

### Q-003: Catalog Provinces — Static hay Dynamic?

**Câu hỏi:** Dữ liệu Tỉnh/Huyện/Xã có được nhập thủ công qua UI hay lấy từ nguồn dữ liệu có sẵn (API của Tổng cục Thống kê / import từ file chuẩn)?

- Nếu là import → có cần import theo định dạng chuẩn không?
- Có cần đồng bộ với API chính phủ không?

### Q-004: Catalog Tags — Có cần phân loại Tag Group không?

**Câu hỏi:** Hiện tại CatalogTags không có ParentId và IsDefault. Có cần phân nhóm tag (ví dụ: Tag kỹ năng, Tag ngôn ngữ, Tag công cụ)?

- Nếu cần → thêm trường GroupName hoặc tạo TagGroups riêng.

### Q-005: Import — Partial hay All-or-Nothing?

**Câu hỏi:** Khi import nhiều dòng, nếu 1 dòng lỗi thì:

- Rollback toàn bộ (All-or-Nothing)?
- Hay import các dòng đúng, bỏ qua dòng sai (Partial)?

### Q-006: IsDefault Conflict

**Câu hỏi:** Nếu Maintainer tạo Catalog mới với IsDefault = true, tự động bỏ IsDefault của bản ghi cũ. Hành vi này đã đúng chưa?

- Hay cần có confirm step?

### Q-007: GradingRules — IsPass Logic

**Câu hỏi:** CatalogGradingRules có IsPass = true cho điểm đạt. Một bộ thang điểm có thể có nhiều mức IsPass không?

- Ví dụ: Điểm A (8-10) → đạt, B (6-7) → đạt, C (4-5) → đạt, D (<4) → không đạt.
- Nếu có → IsPass là thuộc tính của từng mức, không phải của cả bộ.

### Q-008: Multi-language Support

**Câu hỏi:** Các catalog có cần hỗ trợ đa ngôn ngữ (tiếng Việt, tiếng Anh) không?

- Nếu có → cần TranslationJson field (như EntityStandards.md mô tả).
- Hiện tại BaseEntity không có TranslationJson → cần thêm.

### Q-009: Export Format

**Câu hỏi:** Export cần định dạng file nào?

- Excel (.xlsx) — đề xuất.
- CSV?
- PDF?

### Q-010: CreatedBy Format

**Câu hỏi:** CreatedBy lưu dưới dạng gì?

- UserId (GUID)?
- Email?
- Username?
- FullName?

### Q-011: Audit Log

**Câu hỏi:** Có cần Audit Log chi tiết (log lại thay đổi của từng field) không?

- Hay chỉ cần CreatedAt/CreatedBy là đủ?
- Nếu cần audit chi tiết → module riêng hay tích hợp trong service?

### Q-012: Catalog — Admin có cần tùy chỉnh SortOrder sau khi tạo không?

**Câu hỏi:** SortOrder có thể thay đổi qua Update không? Hay chỉ set 1 lần lúc tạo?

- (Đề xuất: có thể thay đổi qua Update)

### Q-013: GradingRules — Conflict khi MinScore/MaxScore overlap?

**Câu hỏi:** Các mức điểm trong CatalogGradingRules có được phép overlap không?

- Ví dụ: Mức 1 (0-4), Mức 2 (4-7), Mức 3 (7-10). 4 và 7 bị overlap.
- Hay phải mutually exclusive? (0-3.99, 4-6.99, 7-10)

---

> **End of Document**
