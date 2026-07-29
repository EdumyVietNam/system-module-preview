# Thiet ke Module Course Management

> **Phien ban:** 2.0.0  
> **Trang thai:** Ban nhap — mo ta day du nghiep vu & thiet ke  
> **Cap nhat lan cuoi:** 2026-07-23  
> **Nguoi phu trach:** Doi kien truc  
> **Thay doi:** Tai cau truc toan bo theo chuan module Authentication, mo ta day du nghiep vu, kien truc, entity, API

---

## Muc luc

1. [Quan ly tai lieu](#1-quan-ly-tai-lieu)
2. [Gioi thieu](#2-gioi-thieu)
3. [Cong nghe su dung](#3-cong-nghe-su-dung)
4. [Tong quan kien truc](#4-tong-quan-kien-truc)
5. [Co che Authentication & Authorization](#5-co-che-authentication--authorization)
6. [Quan ly khoa hoc (Course)](#6-quan-ly-khoa-hoc-course)
7. [Cau truc hoc lieu (Section → Lesson)](#7-cau-truc-hoc-lieu-section--lesson)
8. [Da phuong tien (Video, PDF, Slide, Article)](#8-da-phuong-tien-video-pdf-slide-article)
9. [Quan ly trang thai khoa hoc](#9-quan-ly-trang-thai-khoa-hoc)
10. [Cloud Storage](#10-cloud-storage)
11. [Ngan hang cau hoi (Question Bank)](#11-ngan-hang-cau-hoi-question-bank)
12. [Bai kiem tra (Exam)](#12-bai-kiem-tra-exam)
13. [Chap diem (Grading)](#13-chap-diem-grading)
14. [Thong ke ket qua](#14-thong-ke-ket-qua)
15. [Phan quyen & Authorization Matrix](#15-phan-quyen--authorization-matrix)
16. [Thiet ke Database](#16-thiet-ke-database)
17. [Thiet ke API](#17-thiet-ke-api)
18. [Quy tac Validation](#18-quy-tac-validation)
19. [Ma loi & Error Handling](#19-ma-loi--error-handling)
20. [Xu ly dong thoi & Consistency](#20-xu-ly-dong-thoi--consistency)
21. [So do Sequence](#21-so-do-sequence)
22. [So do trang thai](#22-so-do-trang-thai)
23. [Thiet ke thu muc](#23-thiet-ke-thu-muc)
24. [Thiet ke Entity](#24-thiet-ke-entity)
25. [Thiet ke DTO](#25-thiet-ke-dto)
26. [Thiet ke Service](#26-thiet-ke-service)
27. [Thiet ke Repository](#27-thiet-ke-repository)
28. [Cau hinh](#28-cau-hinh)
29. [Best Practices & Luu y phat trien](#29-best-practices--luu-y-phat-trien)

---

## 1. Quan ly tai lieu

### 1.1 Lich su chinh sua

| Phien ban | Ngay       | Tac gia       | Thay doi                                                                                                                     |
| --------- | ---------- | ------------- | ---------------------------------------------------------------------------------------------------------------------------- |
| 1.0.0     | 2026-07-07 | Doi kien truc | Ban nhap dau tien (so luoc)                                                                                                  |
| 2.0.0     | 2026-07-23 | Doi kien truc | Tai cau truc: mo ta day du nghiep vu, entity, API, validation, sequence, error codes. Format theo chuan AuthenticationModule |

### 1.2 Nguoi danh gia

| Vai tro                | Ten |
| ---------------------- | --- |
| Solution Architect     | TBD |
| Lead Backend Engineer  | TBD |
| Lead Frontend Engineer | TBD |
| QA Lead                | TBD |
| DevOps Lead            | TBD |

### 1.3 Tai lieu tham khao

| Tham chieu              | Mo ta                                                            |
| ----------------------- | ---------------------------------------------------------------- |
| He thong danh muc (CAT) | He thong danh muc dung chung do `SystemManagementModule` quan ly |
| AuthenticationModule.md | Module xac thuc — format template cho tai lieu nay               |
| Cau truc thu muc du an  | `docs/rules/FolderStructure.md`                                  |
| Chuan Code du an        | `docs/rules/CodingStandards.md`                                  |
| Chuan DTO du an         | `docs/rules/DtoStandards.md`                                     |
| Chuan Entity du an      | `docs/rules/EntityStandards.md`                                  |
| API Response du an      | `docs/rules/ApiResponse.md`                                      |
| Exception Handling      | `docs/rules/ExceptionHandling.md`                                |
| Middleware du an        | `docs/rules/Middleware.md`                                       |
| Mapping du an           | `docs/rules/Mapping.md`                                          |
| Localization du an      | `docs/rules/Localization.md`                                     |
| Validation du an        | `docs/rules/Validation.md`                                       |
| Security du an          | `docs/rules/Security.md`                                         |
| Database du an          | `docs/rules/Database.md`                                         |
| Architecture du an      | `docs/rules/Architecture.md`                                     |

---

## 2. Gioi thieu

### 2.1 Muc dich

Module **Course Management** cung cap backend API quan ly toan bo vong doi khoa hoc tren nen tang Edumy, bao gom:

- Tao lap, cau hinh, xuat ban khoa hoc
- To chuc noi dung hoc lieu theo cau truc Section → Lesson
- Quan ly da phuong tien (video, PDF, slide, bai viet)
- Ngan hang cau hoi voi 4 dinh dang
- Tao de thi, to chuc thi, chap diem tu dong & thu cong
- Thong ke, bao cao ket qua hoc tap

Day la module trung tam cua he thong, ket noi giang vien (nguoi tao noi dung) voi hoc vien (nguoi tieu thu noi dung).

### 2.2 Pham vi

Tai lieu nay bao gom thiet kef ky thuat day du cua Module Course Management:

- **Quan ly khoa hoc**: CRUD, cau truc Section/Lesson, metadata, thumbnail
- **Quan ly da phuong tien**: Upload video, PDF, slide; luu tru tren cloud (Supabase)
- **Quan ly trang thai**: Draft → Review → Published → Archived
- **Ngan hang cau hoi**: CRUD 4 dinh dang (trac nghiem 1 dap an, nhieu dap an, Dung/Sai, Tu luan)
- **Ngan hang de thi**: Chon cau hoi, cau hinh tham so, xao tron
- **To chuc thi**: Dem nguoc thoi gian thuc, tu dong thu bai, tu dong luu nhap
- **Chap diem**: Tu dong (trac nghiem, Dung/Sai) + Thu cong (tu luan)
- **Thong ke**: Diem so, bieu do phan bo, ty le hoan thanh
- **Ghi danh khoa hoc**: Enrollment, theo doi tien trinh
- **Voucher & Khuyen mai**: Ap dung ma giam gia cho khoa hoc
- **Authorization**: Phan quyen theo Role (Admin, Maintainer, Instructor, User)

### 2.3 Ngoai pham vi

- Quan ly nguoi dung, role, permission co ban (do AuthenticationModule dam nhan)
- Quan ly danh muc dung chung (CAT\_\* — do SystemManagementModule dam nhan)
- Quan ly cau hinh he thong (SMTP, JWT, ...)
- Thanh toan & don hang
- Certificate/chung chi
- Lich hoc truc tiep (live class)
- Forum thao luan
- Hoc lieu offline (download)

### 2.4 Kien truc module trong he thong Edumy

```
AuthenticationModule (xac thuc, phan quyen)
    |
    v
SystemManagementModule (danh muc dung chung CAT_*)
    |
    v
CourseManagementModule (quan ly khoa hoc, thi cu, chap diem)  <--- Module nay
    |
    v
OrderModule (thanh toan, don hang) ---> Voucher (dung chung DB)
```

**Nguyen tac:**

- CourseManagementModule doc danh muc tu `CAT_*` (read-only) — khong tao/sua/xoa
- CourseManagementModule doc nguoi dung tu `AspNetUsers` (read) — thong tin nguoi dung
- CourseManagementModule ghi nhan Enrollment, tien trinh, diem so vao DB dung chung

### 2.5 Muc tieu thiet ke

| Muc tieu        | Mo ta                                                           |
| --------------- | --------------------------------------------------------------- |
| Comprehensive   | Quan ly toan bo vong doi khoa hoc tu tao lap den chap diem      |
| Scalability     | Ho tro so luong khoa hoc va hoc vien lon                        |
| Maintainability | Clean Architecture, SOLID, generic repository/service           |
| Performance     | Toi uu truy van EF Core, su dung Index hop ly                   |
| Localization    | Ho tro tieng Viet va tieng Anh                                  |
| Security        | Authorization theo role, kiem tra quyen so huu (resource-based) |

---

## 3. Cong nghe su dung

### 3.1 Runtime & Framework

| Thanh phan    | Cong nghe        | Phien ban        |
| ------------- | ---------------- | ---------------- |
| Runtime       | .NET             | 8.0              |
| Framework     | ASP.NET Core     | 8.0              |
| Ngon ngu      | C#               | 12.0             |
| Database      | MySQL            | 8.0+             |
| ORM           | EF Core          | Qua Pomelo 8.0.2 |
| Cloud Storage | Supabase Storage | -                |

### 3.2 NuGet Packages

| Package                                           | Phien ban | Muc dich                    |
| ------------------------------------------------- | --------- | --------------------------- |
| AutoMapper                                        | 16.1.1    | Object mapping Entity ↔ DTO |
| FluentValidation.AspNetCore                       | 11.3.1    | Request validation          |
| Microsoft.AspNetCore.Authentication.JwtBearer     | 8.0.11    | JWT authentication          |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.11    | ASP.NET Core Identity       |
| Microsoft.AspNetCore.Localization                 | 2.3.11    | Request localization        |
| Microsoft.Extensions.Localization                 | 10.0.9    | String localization         |
| Pomelo.EntityFrameworkCore.MySql                  | 8.0.2     | MySQL EF Core provider      |
| Serilog.AspNetCore                                | 10.0.0    | Structured logging          |
| Swashbuckle.AspNetCore                            | 6.6.2     | Swagger/OpenAPI             |
| supabase-csharp                                   | 0.16.2    | Supabase Storage client     |
| SixLabors.ImageSharp                              | 3.1.11    | Image processing (WebP)     |
| Autofac                                           | 8.3.0     | DI container                |
| Autofac.Extensions.DependencyInjection            | 10.0.0    | Autofac + ASP.NET Core      |
| Google.Apis.Auth                                  | 1.75.0    | Google OAuth                |

### 3.3 Cong cu phat trien

| Cong cu              | Muc dich                             |
| -------------------- | ------------------------------------ |
| Swagger / Swagger UI | Tai lieu API va kiem thu             |
| Serilog              | Structured logging ra console + file |
| FluentValidation     | Request validation                   |
| AutoMapper           | Entity-to-DTO mapping                |
| Autofac              | Dependency injection                 |
| ImageSharp           | Xu ly anh (resize, convert WebP)     |
| Supabase CLI         | Quan ly cloud storage                |

---

## 4. Tong quan kien truc

### 4.1 Cac lop Clean Architecture

```
Presentation.CourseManagement.API
(Controllers, Program.cs, Resources, Middleware Pipeline)

Presentation.Extensions
(Autofac Modules, AutoMapper Profiles, Middlewares, Exceptions)

Presentation.Services
(Service Interfaces & Implementations, Business Logic, DTOs, Validators)

Presentation.Repository
(Repository Interfaces & Implementations, Unit of Work)

Presentation.Context
(EF Core DbContext, Entity Configurations, Migrations)

Presentation.Models
(Entities, Enums, Response Models, Configurations)

Presentation.Common
(Shared Helpers, Constants, Attributes)

CommonLibrary
(Standalone Shared Utilities — ReferenceChecker, ...)
```

### 4.2 Dependency Flow

```
API -> Extensions -> Services -> Repository -> Context -> Common
                                        |
                                     Models
```

**Quy tac:**

- API tham chieu den tat ca Project
- Extensions tham chieu den Context, Models, Repository, Services, Common
- Services tham chieu den Repository, Models, Common
- Repository tham chieu den Context, Models
- Context tham chieu den Common
- Models khong tham chieu Project noi bo nao
- Common khong tham chieu Project noi bo nao
- Services KHONG duoc tham chieu API
- Repository KHONG duoc tham chieu Services
- Models KHONG duoc tham chieu Context, Repository, hoac Services

### 4.3 Luong du lieu tong quan

```
Client (FE App)
    |
    v
[Authorize] JWT Bearer
    |
    v
Controllers (xac thuc + phan quyen)
    |
    v
Services (business logic, validation)
    |
    v
Repository (generic CRUD, query)
    |
    v
DbContext (EF Core -> MySQL)
    |
    v
Database: lxctpfwi_edumy_master
```

### 4.4 Quan he voi module khac

| Module                 | Quan he                             | Ghi chu                                                                                              |
| ---------------------- | ----------------------------------- | ---------------------------------------------------------------------------------------------------- |
| AuthenticationModule   | JWT claims (`sub`) -> Lay userId    | Doc `ApplicationUser` tu DB dung chung                                                               |
| SystemManagementModule | Doc danh muc `CAT_*` (read-only)    | Cac bang: CAT_CourseType, CAT_SubjectCategory, CAT_Tag, CAT_DocumentType, CAT_Level, CAT_GradingRule |
| OrderModule (future)   | Ghi nhan Enrollment khi co don hang | `Enrollment` la bang dung chung                                                                      |

**Important:** Tat ca module dung chung 1 database `lxctpfwi_edumy_master`. Can dam bao:

- Cac entity cua moi module khong conflict ve ten bang
- Migration duoc quan ly rieng cho tung module
- Foreign key references phai ton tai truoc khi tao bang tham chieu

---

## 5. Co che Authentication & Authorization

### 5.1 Authentication

Module CourseManagement su dung **JWT Bearer Authentication** chia se voi toan he thong:

| Co che           | Mo ta                                          |
| ---------------- | ---------------------------------------------- |
| Token            | JWT Access Token + Refresh Token (stateless)   |
| Lay userId       | Tu claim `sub` trong JWT                       |
| Kiem tra token   | Middleware `UseAuthentication` trong Pipeline  |
| Global authorize | `AuthorizeFilter` mac dinh cho tat ca endpoint |

**Cau truc JWT claim toi thieu:**

```json
{
    "sub": "usr_a1b2c3d4",
    "iat": 1700000000,
    "exp": 1700000900,
    "iss": "Edumy.AuthenticationModule",
    "aud": "Edumy.API"
}
```

**Quy tac:** Chi co claim `sub` (userId). Role duoc kiem tra tu Identity tai thoi diem request.

### 5.2 Authorization

| Chien luoc     | Trien khai                          | Su dung                                   |
| -------------- | ----------------------------------- | ----------------------------------------- |
| Role-based     | `[Authorize(Roles = "Admin")]`      | Kiem soat o muc API endpoint              |
| Resource-based | Custom handler (kiem tra CreatorId) | Giang vien chi sua duoc khoa hoc cua minh |

**Kiem tra quyen so huu (resource-based):**

- Instructor chi duoc CRUD khoa hoc, cau hoi, de thi do ho tao
- Admin/Maintainer duoc CRUD toan bo
- User chi duoc xem khoa hoc da ghi danh, lam bai thi duoc gan

### 5.3 Lay thong tin nguoi dung hien tai

```
HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value  -> userId (string)
```

Su dung `IHttpContextAccessor` trong Service de lay userId cua nguoi dung dang thuc hien request. Inject qua DI:

```csharp
public class CourseService : ICourseService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    private string CurrentUserId =>
        _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
}
```

---

## 6. Quan ly khoa hoc (Course)

### 6.1 Tong quan

Course la don vi noi dung chinh cua he thong. Moi khoa hoc duoc tao boi Instructor, co metadata day du, va co vong doi trang thai.

### 6.2 Thong tin khoa hoc

| Truong            | Kieu           | Bat buoc | Mo ta                                       |
| ----------------- | -------------- | -------- | ------------------------------------------- |
| Title             | string         | Co       | Tieu de khoa hoc (toi da 255 ky tu)         |
| Code              | string         | Co       | Ma duy nhat (tu dong sinh hoac nhap tay)    |
| Description       | longtext       | Khong    | Mo ta chi tiet (HTML/Markdown)              |
| Price             | decimal(18,2)  | Co       | Gia ban (VND)                               |
| PromotionPrice    | decimal(18,2)? | Khong    | Gia khuyen mai                              |
| ThumbnailUrl      | varchar(500)?  | Khong    | URL anh dai dien (upload -> Supabase)       |
| CourseTypeId      | int            | Co       | FK -> CAT_CourseType (Online/Offline/Blend) |
| SubjectCategoryId | int?           | Khong    | FK -> CAT_SubjectCategory                   |
| TagId             | int?           | Khong    | FK -> CAT_Tag                               |
| CreatorId         | string         | Co       | FK -> AspNetUsers.Id (Instructor tao)       |
| Status            | GeneralStatus  | Co       | Active = da xuat ban, InActive = nhap       |
| CourseStatus      | CourseStatus   | Co       | Draft / Review / Published / Archived       |

### 6.3 Cac nghiep vu chinh

#### Tao khoa hoc (Draft)

1. Instructor nhap thong tin co ban: Title, Description, Price, CourseType
2. He thong tu dong gan `CreatorId` = userId hien tai
3. Khoa hoc duoc tao o trang thai **Draft**
4. Chua the publish neu thieu noi dung (section, lesson)

#### Cap nhat khoa hoc

- Instructor co the cap nhat thong tin o bat ky trang thai nao
- Khi khoa hoc o Published, can tao ban ghi `CourseVersion` (optional)

#### Xoa khoa hoc (soft delete)

- `Status = GeneralStatus.Deleted`
- Chi xoa duoc khi khong co Enrollment active
- Khoa hoc da xoa co the duoc restore (Admin)

#### Xuat ban khoa hoc

1. Kiem tra dieu kien xuat ban:
    - Co it nhat 1 Section
    - Co it nhat 1 Lesson trong Section
    - Co Thumbnail
    - Co gia > 0 hoac mien phi
2. Chuyen trang thai **Draft -> Published**
3. Hoc vien co the thay va ghi danh

### 6.4 Business Rules

| Rule                                                 | Mo ta                            |
| ---------------------------------------------------- | -------------------------------- |
| Khoa hoc phai co it nhat 1 Section truoc khi publish | Validation trong Service         |
| Chi Instructor tao moi duoc sua/xoa                  | Resource-based authorization     |
| Khong the xoa khoa hoc co Enrollment                 | ReferenceCheck truoc khi xoa     |
| Price >= 0, PromotionPrice < Price (neu co)          | Validation trong DTO             |
| Code la duy nhat (unique)                            | Check qua `IsDuplicateCode`      |
| Thumbnail phai la anh (jpeg, png, webp)              | Validation + ImageProcessingUtil |

### 6.5 Ghi danh khoa hoc (Enrollment)

Enrollment ghi nhan viec hoc vien dang ky tham gia khoa hoc.

| Truong      | Kieu          | Mo ta                                  |
| ----------- | ------------- | -------------------------------------- |
| UserId      | string        | FK -> AspNetUsers.Id (hoc vien)        |
| CourseId    | int           | FK -> Course.Id                        |
| EnrolledAt  | DateTime      | Thoi diem ghi danh                     |
| CompletedAt | DateTime?     | Thoi diem hoan thanh                   |
| Progress    | decimal(5,2)  | 0.00-100.00%                           |
| Status      | GeneralStatus | Active = enrolled, InActive = gio hang |

**Composite PK:** (UserId, CourseId)

**Nghiep vu:**

- Hoc vien chi co the ghi danh khi khoa hoc o trang thai Published
- Progress tu dong cap nhat khi hoan thanh Lesson
- Khi 100% Lesson hoan thanh -> CompletedAt = Now
- Khong the ghi danh trung lap

---

## 7. Cau truc hoc lieu (Section → Lesson)

### 7.1 Tong quan

Khoa hoc duoc to chuc theo he thong phan cap 2 cap:

```
Course
  +-- Section 1 (vi du: "Chuong 1: Gioi thieu")
  |     +-- Lesson 1 (Video: "Gioi thieu tong quan")
  |     +-- Lesson 2 (Article: "Tai lieu doc them")
  |     +-- Lesson 3 (Quiz: "Kiem tra nhanh")
  +-- Section 2
        +-- Lesson 4 (Video: "Chu de 2.1")
```

### 7.2 Section

| Truong   | Kieu   | Mo ta                         |
| -------- | ------ | ----------------------------- |
| Id       | int    | PK                            |
| CourseId | int    | FK -> Course.Id (Cascade)     |
| Title    | string | Tieu de section               |
| Order    | int    | Thu tu sap xep (bat dau tu 1) |

**Business Rules:**

- Order la duy nhat trong cung 1 Course (unique per CourseId)
- Khi xoa Section, cac Lesson trong do cung bi xoa (Cascade)
- Co the reorder sections (swap Order)
- Section khong co noi dung truc tiep — chi la container

### 7.3 Lesson

| Truong    | Kieu       | Mo ta                             |
| --------- | ---------- | --------------------------------- |
| Id        | int        | PK                                |
| SectionId | int        | FK -> CourseSection.Id (Cascade)  |
| Title     | string     | Tieu de bai hoc                   |
| Order     | int        | Thu tu trong Section              |
| Type      | LessonType | Video / Document / Article / Quiz |
| Duration  | int?       | Thoi gian du kien (phut)          |

**LessonType enum:**

| Gia tri      | Y nghia                            |
| ------------ | ---------------------------------- |
| 0 = Video    | Bai hoc video (MP4, YouTube embed) |
| 1 = Document | Tai lieu PDF, Slide                |
| 2 = Article  | Bai viet van ban (Markdown)        |
| 3 = Quiz     | Bai kiem tra nhanh (embedded exam) |

**Business Rules:**

- Moi Lesson chi co 1 Type — quyet dinh bang content detail tuong ung
- Order la duy nhat trong cung 1 Section
- Khi xoa Lesson, content detail (Video/Resource/Article) bi xoa theo (Cascade)
- Co the reorder lessons trong cung Section
- Lesson loai Quiz khong bat buoc co noi dung text

---

## 8. Da phuong tien (Video, PDF, Slide, Article)

### 8.1 Tong quan

Moi Lesson co dung 1 loai noi dung. Tuong ung voi moi loai la 1 bang detail rieng.

```
Lesson (Type = Video)    --- 1:1 ---> Video
Lesson (Type = Document) --- 1:1 ---> Resource (PDF/Slide)
Lesson (Type = Article)  --- 1:1 ---> Article
Lesson (Type = Quiz)     --- 1:1 ---> (khong co bang detail — dung ExamId)
```

### 8.2 Video (Lesson Type = Video)

| Truong       | Kieu    | Mo ta                                |
| ------------ | ------- | ------------------------------------ |
| Id           | int     | PK                                   |
| LessonId     | int     | FK -> Lesson.Id (Cascade, Unique)    |
| Title        | string  | Tieu de video                        |
| Url          | string? | URL video tu Supabase Storage        |
| YoutubeEmbed | string? | HTML embed code tu YouTube           |
| HasStorage   | bool?   | Video co luu tren Supabase hay khong |
| Duration     | int?    | Thoi luong video (giay)              |

**Business Rules:**

- Ho tro 2 nguon: Upload len Supabase hoac nhung YouTube
- Khi `Url` co gia tri, video duoc luu tru tren Supabase
- Khi `YoutubeEmbed` co gia tri, video duoc nhung tu YouTube
- It nhat 1 trong 2 truong phai co gia tri

### 8.3 Resource (Lesson Type = Document)

| Truong         | Kieu   | Mo ta                                    |
| -------------- | ------ | ---------------------------------------- |
| Id             | int    | PK                                       |
| LessonId       | int    | FK -> Lesson.Id (Cascade, Unique)        |
| Title          | string | Tieu de tai lieu                         |
| Url            | string | URL file (Supabase Storage)              |
| DocumentTypeId | int?   | FK -> CAT_DocumentType (PDF, Slide, ...) |
| FileSize       | long?  | Kich thuoc file (bytes)                  |

**Business Rules:**

- File duoc upload len Supabase Storage, luu URL vao `Url`
- DocumentTypeId phan biet PDF vs Slide (tham chieu CAT_DocumentType)

### 8.4 Article (Lesson Type = Article)

| Truong   | Kieu              | Mo ta                             |
| -------- | ----------------- | --------------------------------- |
| Id       | int               | PK                                |
| LessonId | int               | FK -> Lesson.Id (Cascade, Unique) |
| Content  | string (longtext) | Noi dung bai viet (Markdown)      |

**Business Rules:**

- Noi dung luu dinh dang Markdown
- Frontend render Markdown thanh HTML
- Co the chua hinh anh (image URL tu Supabase)

### 8.5 Video & Resource Upload Flow

```
1. Instructor chon file (MP4 / PDF / PPT / image)
2. FE gui file qua endpoint upload (multipart/form-data)
3. Service nhan file:
   a. Kiem tra dinh dang (MIME type)
   b. Neu la anh: ProcessToWebPAsync (resize, convert)
   c. Upload len Supabase Storage -> nhan URL
4. Luu URL vao Entity (Video.Url / Resource.Url)
5. Tra ve public URL ve FE
```

**Kich thuoc gioi han:**

- Video: toi da 500MB (cau hinh trong Supabase)
- PDF/Slide: toi da 50MB
- Image thumbnail: resize ve max 1024px, convert WebP

---

## 9. Quan ly trang thai khoa hoc

### 9.1 So do trang thai

```
               +-----------+
               |   Draft   |  (moi tao, chua hoan thien)
               +-----+-----+
                     |
           Giang vien gui duyet
                     |
                     v
               +-----------+
        +----->|  Review   |  (cho Admin/Moderator duyet)
        |      +-----+-----+
        |            |
        |     Admin duyet     Admin tu choi (co ly do)
        |            |                     |
        |            v                     v
        |     +-----------+        +-----------+
        |     | Published |        |   Draft   |  (chinh sua lai)
        |     +-----+-----+        +-----------+
        |           |
        |    Het han / Instructor unpublish
        |           |
        |           v
        |     +-----------+
        +-----| Archived  |  (an khoi he thong, co the restore)
              +-----------+
                     |
               Admin xoa mem
                     |
                     v
              +-----------+
              |  Deleted  |  (soft delete)
              +-----------+
```

### 9.2 CourseStatus enum

| Gia tri       | Mo ta       | Hanh dong duoc phep           |
| ------------- | ----------- | ----------------------------- |
| 0 = Draft     | Ban nhap    | Instructor edit, xem truoc    |
| 1 = Review    | Cho duyet   | Admin duyet/tu choi           |
| 2 = Published | Da xuat ban | Hoc vien ghi danh, hoc        |
| 3 = Archived  | Da luu tru  | Chi admin/instructor xem duoc |

### 9.3 Chuyen trang thai

| Tu        | Den       | Ai thuc hien     | Dieu kien                       |
| --------- | --------- | ---------------- | ------------------------------- |
| Draft     | Review    | Instructor       | Co it nhat 1 Section + 1 Lesson |
| Review    | Published | Admin/Maintainer | Duyet noi dung                  |
| Review    | Draft     | Admin/Maintainer | Tu choi, co ly do               |
| Published | Archived  | Instructor/Admin | Het han hoac ngung phat hanh    |
| Archived  | Draft     | Instructor/Admin | Muon chinh sua lai              |
| Archived  | Published | Admin            | Tai xuat ban                    |
| Any       | Deleted   | Admin            | Soft delete                     |

---

## 10. Cloud Storage

### 10.1 Supabase Storage

Module su dung **Supabase Storage** de luu tru file da phuong tien.

| Thong so   | Gia tri                                          |
| ---------- | ------------------------------------------------ |
| Provider   | Supabase Storage                                 |
| Bucket     | Cau hinh trong `appsettings.json` (`BucketName`) |
| Public URL | Lay qua `GetPublicUrl()`                         |
| Signed URL | Co the tao URL co thoi gian het han              |

### 10.2 Cau truc thu muc

```
{BucketName}/
  courses/
    {courseId}/
      thumbnails/
        {guid}.webp
      videos/
        {guid}.mp4
      documents/
        {guid}.pdf
      slides/
        {guid}.pptx
system/
  assets/
    default-thumbnail.webp
    default-avatar.webp
```

### 10.3 ISupabaseService Interface

```csharp
public interface ISupabaseService
{
    Task<string> UploadFileAsync(IFormFile file, string folderPath = "",
        CancellationToken ct = default);
    Task<string> UploadProcessedFileAsync(byte[] fileBytes, string contentType,
        string extension, string folderPath = "", CancellationToken ct = default);
    Task<bool> DeleteFileAsync(string filePath, CancellationToken ct = default);
    Task<string> ReplaceFileAsync(IFormFile newFile, string oldFilePath,
        string folderPath = "", CancellationToken ct = default);
    string GetPublicUrl(string filePath);
    Task<string> CreateSignedUrlAsync(string filePath, int expiresInSeconds = 3600,
        CancellationToken ct = default);
}
```

### 10.4 Xu ly anh thumbnail

Khi upload anh thumbnail, `ImageProcessingUtil` tu dong:

1. Kiem tra MIME type (jpeg, png, webp, bmp)
2. Auto-orient dua tren EXIF
3. Resize giu ty le, max dimension = 1024px
4. Chuyen doi sang WebP (lossy, quality = 80)
5. Upload binary da xu ly len Supabase

**Tai sao WebP?**

- Kich thuoc file nho hon 30-50% so voi JPEG cung chat luong
- Ho tro trong suot (transparency)
- Duoc ho tro boi tat ca trinh duyet hien dai

---

## 11. Ngan hang cau hoi (Question Bank)

### 11.1 Tong quan

Ngan hang cau hoi la kho tap trung cac cau hoi — co the duoc su dung de tao de thi. Instructor tao va quan ly cau hoi cua rieng minh.

### 11.2 4 Dinh dang cau hoi

| Dinh dang                                  | Ma  | Mo ta                     |
| ------------------------------------------ | --- | ------------------------- |
| Trac nghiem 1 dap an (Single Choice)       | 0   | Chon 1 dap an dung        |
| Trac nghiem nhieu dap an (Multiple Choice) | 1   | Chon nhieu dap an dung    |
| Dung/Sai (True/False)                      | 2   | 2 lua chon: Dung hoac Sai |
| Tu luan (Essay)                            | 3   | Hoc vien nhap van ban     |

### 11.3 Question Entity

| Truong       | Kieu              | Mo ta                                      |
| ------------ | ----------------- | ------------------------------------------ |
| Id           | int               | PK                                         |
| Content      | string (longtext) | Noi dung cau hoi (HTML/Markdown)           |
| CreatorId    | string            | FK -> AspNetUsers.Id                       |
| Point        | decimal(18,2)     | Diem mac dinh                              |
| QuestionType | QuestionType      | 0=Single, 1=Multiple, 2=TrueFalse, 3=Essay |
| Status       | GeneralStatus     | Active / InActive / Deleted                |

**QuestionOption (dap an):**

| Truong     | Kieu              | Mo ta                                     |
| ---------- | ----------------- | ----------------------------------------- |
| Id         | int               | PK                                        |
| QuestionId | int               | FK -> Question.Id (Cascade)               |
| Content    | string (longtext) | Noi dung dap an                           |
| IsCorrect  | bool              | Dap an dung hay sai                       |
| SortOrder  | int               | Thu tu hien thi (quan trong khi xao tron) |

**Mapping QuestionType -> Options behavior:**

| QuestionType    | So options            | IsCorrect        |
| --------------- | --------------------- | ---------------- |
| Single Choice   | >= 2 options          | Dung 1 option    |
| Multiple Choice | >= 2 options          | Dung >= 1 option |
| True/False      | Exactly 2 options     | Dung 1 option    |
| Essay           | 0 options (khong can) | Khong ap dung    |

### 11.4 Business Rules

| Rule                                            | Mo ta                        |
| ----------------------------------------------- | ---------------------------- |
| Cau hoi phai co it nhat 2 options (tru Essay)   | Validation khi tao           |
| Chi Instructor tao moi duoc sua/xoa             | Resource-based               |
| Khong the xoa cau hoi dang duoc Exam tham chieu | ReferenceCheck               |
| Cau hoi co the duoc dung lai o nhieu Exam       | Quan he N:N qua ExamQuestion |
| Diem cau hoi co the override trong tung Exam    | ExamQuestion.Point           |

### 11.5 Import/Export Question Bank

**Dinh dang ho tro:** CSV, Excel (.xlsx)

**Import flow:**

1. Instructor upload file CSV/Excel
2. Service doc file, validate tung dong
3. Tao Question + QuestionOption tuong ung
4. Tra ve ket qua: so dong thanh cong + so dong loi (kem chi tiet)

**Export flow:**

1. Instructor chon loc cau hoi (theo khoa hoc, tag, ...)
2. Service sinh file CSV/Excel
3. Tra ve file download

**Cau truc file import:**

```
Content,QuestionType,Point,Option1,IsCorrect1,Option2,IsCorrect2,Option3,IsCorrect3,Option4,IsCorrect4
"1+1 bang may?",0,1.0,"2",true,"3",false,"4",false,"1",false
"Troi co mua khong?",2,0.5,"Co",true,"Khong",false,,
```

---

## 12. Bai kiem tra (Exam)

### 12.1 Tong quan

Exam la tap hop cac cau hoi duoc chon tu Question Bank, co cau hinh thoi gian, diem so, va quy tac chap diem. Exam co the thuoc 1 khoa hoc (embedded quiz) hoac doc lap (standalone).

### 12.2 Exam Entity

| Truong           | Kieu           | Mo ta                                         |
| ---------------- | -------------- | --------------------------------------------- |
| Id               | int            | PK                                            |
| Title            | string         | Tieu de bai thi                               |
| CreatorId        | string         | FK -> AspNetUsers.Id                          |
| CourseId         | int?           | FK -> Course.Id (SetNull - null = standalone) |
| DurationMinutes  | int            | Thoi gian lam bai (phut)                      |
| TotalPoints      | decimal(18,2)  | Tong diem toi da                              |
| PassingScore     | decimal(18,2)? | Diem dat (null = khong co)                    |
| ShuffleQuestions | bool           | Co xao tron cau hoi hay khong                 |
| ShuffleOptions   | bool           | Co xao tron dap an hay khong                  |
| MaxAttempts      | int            | So lan lam bai toi da (0 = khong gioi han)    |
| ShowResult       | bool           | Cho xem ket qua ngay sau khi nop bai          |
| Status           | GeneralStatus  | Active / InActive / Deleted                   |

### 12.3 ExamQuestion (N:N join)

| Truong     | Kieu          | Mo ta                                     |
| ---------- | ------------- | ----------------------------------------- |
| ExamId     | int           | PK (composite)                            |
| QuestionId | int           | PK (composite)                            |
| Point      | decimal(18,2) | Override diem cau hoi (neu khac mac dinh) |
| SortOrder  | int           | Thu tu trong de thi                       |

### 12.4 Cau hinh Exam

| Tham so          | Mo ta                    | Mac dinh           |
| ---------------- | ------------------------ | ------------------ |
| DurationMinutes  | Thoi gian lam bai (phut) | 60                 |
| PassingScore     | Diem dat                 | null               |
| MaxAttempts      | So lan lam bai toi da    | 0 (khong gioi han) |
| ShuffleQuestions | Xao tron thu tu cau hoi  | true               |
| ShuffleOptions   | Xao tron thu tu dap an   | true               |
| ShowResult       | Hien thi ket qua ngay    | true               |

### 12.5 Tao de thi

**Luong:**

1. Instructor chon Exam (hoac tao moi)
2. Them cau hoi tu Question Bank vao Exam (tao ExamQuestion)
3. Cau hinh tham so (thoi gian, diem dat, xao tron)
4. Co the override diem cho tung cau hoi
5. Xuat ban Exam (Active)

**Quy tac lay cau hoi:**

- Co the loc theo: khoa hoc, tag, QuestionType, Instructor
- So luong cau hoi khong gioi han
- Tong diem co the khac voi tong diem cau hoi (neu override)

### 12.6 To chuc thi (Exam Attempt)

| Truong         | Kieu           | Mo ta                           |
| -------------- | -------------- | ------------------------------- |
| Id             | int            | PK                              |
| ExamId         | int            | FK -> Exam.Id                   |
| UserId         | string         | FK -> AspNetUsers.Id (hoc vien) |
| StartAt        | DateTime       | Thoi diem bat dau               |
| SubmitAt       | DateTime?      | Thoi diem nop bai               |
| Score          | decimal(18,2)? | Diem so                         |
| TotalCorrect   | int?           | So cau dung                     |
| TotalQuestions | int?           | Tong so cau                     |
| Status         | AttemptStatus  | InProgress / Submitted / Graded |

**AttemptQuestion:** Ghi lai cau hoi da duoc xao tron

| Truong     | Kieu | Mo ta                           |
| ---------- | ---- | ------------------------------- |
| Id         | int  | PK                              |
| AttemptId  | int  | FK -> ExamAttempt.Id            |
| QuestionId | int  | FK -> Question.Id               |
| Order      | int  | Thu tu thuc te sau khi xao tron |

**AttemptAnswer:** Ghi lai dap an hoc vien chon

| Truong           | Kieu           | Mo ta                          |
| ---------------- | -------------- | ------------------------------ |
| Id               | int            | PK                             |
| AttemptId        | int            | FK -> ExamAttempt.Id           |
| QuestionId       | int            | FK -> Question.Id              |
| SelectedOptionId | int?           | FK -> QuestionOption (SetNull) |
| EssayAnswer      | string?        | Cau tra loi tu luan            |
| Score            | decimal(18,2)? | Diem duoc cham (cho tu luan)   |
| Feedback         | string?        | Phan hoi cua giang vien        |

**Luong thi:**

```
1. Hoc vien nhan "Bat dau thi"
2. Tao ExamAttempt -> StartAt = Now
3. Lay danh sach Question tu Exam:
   - Neu ShuffleQuestions = true: random thu tu
   - Neu ShuffleOptions = true: random thu tu Option trong moi Question
4. Ghi vao AttemptQuestion (thu tu da xao)
5. Bat dau dem nguoc thoi gian
6. Hoc vien tra loi tung cau
7. Tu dong luu nhap (moi 60 giay) — goi API tu FE
8. Khi het gio: Server tu dong Submit
9. Hoc vien nop bai: SubmitAt = Now
10. Cham diem tu dong (cac cau trac nghiem/Dung-Sai)
11. Neu ShowResult = true: tra ve diem ngay
```

### 12.7 Business Rules

| Rule                                             | Mo ta                                             |
| ------------------------------------------------ | ------------------------------------------------- |
| Hoc vien chi duoc thi trong gioi han MaxAttempts | Kiem tra Attempt count                            |
| Het gio = tu dong nop                            | Dem nguoc Server-side (qua SignalR hoac FE timer) |
| Khong the thay doi dap an sau khi nop bai        | AttemptAnswer read-only sau Submit                |
| Khong the bat dau thi neu Exam khong Active      | Kiem tra Status                                   |
| Xao tron phai nhat quan                          | Cung 1 Attempt, random order duoc ghi lai         |

---

## 13. Chap diem (Grading)

### 13.1 Chap tu dong

**Ap dung cho:** Single Choice, Multiple Choice, True/False

**Co che:**

1. Sau khi hoc vien nop bai, service lap qua tung AttemptAnswer
2. So sanh `SelectedOptionId` voi `QuestionOption.IsCorrect`
3. Single/TrueFalse: Dung = full diem, Sai = 0
4. Multiple Choice: Tuy chinh sach:
    - **Strict:** Chi duoc diem neu chon DUNG TAT CA dap an dung, khong chon sai
    - **Partial:** Diem = (so dap an dung duoc chon / tong dap an dung) \* diem cau
5. Cong don vao `Score` va `TotalCorrect`
6. Cap nhat `ExamAttempt.Status = Graded`

### 13.2 Chap thu cong

**Ap dung cho:** Essay

**Co che:**

1. Instructor vao danh sach bai thi can cham
2. Xem cau tra loi tu luan (`AttemptAnswer.EssayAnswer`)
3. Nhap diem (`AttemptAnswer.Score`)
4. Nhap phan hoi (`AttemptAnswer.Feedback`)
5. He thong tu dong tinh lai tong diem `ExamAttempt.Score`
6. Cap nhat `ExamAttempt.Status = Graded`

**Quy tac:**

- Instructor cham duoc bai thi cua khoa hoc minh
- Admin cham duoc tat ca
- Diem tu luan tu 0 -> diem toi da cua cau hoi
- Co the cham nhieu lan (Sua diem)

### 13.3 Cham lai (Re-grade)

- Neu Instructor sua diem, `ExamAttempt` duoc cap nhat
- Giu lai lich su diem cu (AttemptAnswer.Feedback + Score)
- Khong the ha diem sau 30 ngay (cau hinh duoc)

### 13.4 Auto-grading summary

| QuestionType    | Chap tu dong | Chap thu cong |
| --------------- | :----------: | :-----------: |
| Single Choice   |     Yes      |       -       |
| Multiple Choice |     Yes      |       -       |
| True/False      |     Yes      |       -       |
| Essay           |      -       |      Yes      |

---

## 14. Thong ke ket qua

### 14.1 Thong ke cho Instructor

| Chi tieu                 | Mo ta                                    |
| ------------------------ | ---------------------------------------- |
| Tong so hoc vien         | So luong Enrollment (active)             |
| Ty le hoan thanh         | % hoc vien co CompletedAt                |
| Diem trung binh          | Average score cac ExamAttempt            |
| Phan bo diem             | Histogram: 0-4, 4-6, 6-8, 8-10           |
| Thoi gian hoc trung binh | Average thoi gian hoan thanh khoa hoc    |
| Bai thi sap toi          | ExamAttempt trong 7 ngay toi (theo lich) |

### 14.2 Thong ke cho Hoc vien

| Chi tieu            | Mo ta                    |
| ------------------- | ------------------------ |
| Tien trinh khoa hoc | % hoan thanh (Progress)  |
| Diem cac bai thi    | List ExamAttempt + Score |
| So gio da hoc       | Tong thoi gian (phut)    |
| Bai thi sap toi     | ExamAttempt chua nop     |

### 14.3 Thong ke cho Admin

| Chi tieu              | Mo ta                                                |
| --------------------- | ---------------------------------------------------- |
| Khoa hoc pho bien     | Top 10 khoa hoc theo Enrollment                      |
| Doanh thu uoc tinh    | Tong Price \* Enrollment (neu co OrderModule)        |
| Ty le Published/Draft | So khoa hoc Published vs Draft                       |
| Hoat dong giang vien  | So khoa hoc / bai thi / cau hoi theo tung Instructor |

---

## 15. Phan quyen & Authorization Matrix

### 15.1 Role Definitions

| Role       | Mo ta                                                          |
| ---------- | -------------------------------------------------------------- |
| Admin      | Toan quyen — quan ly tat ca khoa hoc, cau hoi, exam, chap diem |
| Maintainer | Quan ly khoa hoc va noi dung he thong                          |
| Instructor | Tao va quan ly khoa hoc, cau hoi, exam cua ban than            |
| User       | Hoc vien — ghi danh, hoc, lam bai thi                          |

### 15.2 Ma tran Authorization

| Chuc nang                            | Admin | Maintainer |      Instructor      |      User      |
| ------------------------------------ | :---: | :--------: | :------------------: | :------------: |
| **Course**                           |       |            |                      |                |
| Tao khoa hoc                         |  Yes  |    Yes     |         Yes          |       -        |
| Xem khoa hoc (all)                   |  Yes  |    Yes     |         Own          |    Enrolled    |
| Xem khoa hoc (draft)                 |  Yes  |    Yes     |         Own          |       -        |
| Sua khoa hoc                         |  Yes  |    Yes     |         Own          |       -        |
| Xoa khoa hoc                         |  Yes  |     -      | Own (no enrollment)  |       -        |
| Duyet khoa hoc (Review -> Published) |  Yes  |    Yes     |          -           |       -        |
| **Section / Lesson**                 |       |            |                      |                |
| CRUD Section/Lesson                  |  Yes  |    Yes     |      Own course      |       -        |
| Xem noi dung                         |  Yes  |    Yes     |      Own course      |    Enrolled    |
| Upload video/file                    |  Yes  |    Yes     |      Own course      |       -        |
| **Question Bank**                    |       |            |                      |                |
| Tao cau hoi                          |  Yes  |    Yes     |         Yes          |       -        |
| Xem cau hoi (all)                    |  Yes  |    Yes     |         Own          |       -        |
| Sua cau hoi                          |  Yes  |     -      |         Own          |       -        |
| Xoa cau hoi                          |  Yes  |     -      | Own (not referenced) |       -        |
| Import/Export                        |  Yes  |     -      |         Yes          |       -        |
| **Exam**                             |       |            |                      |                |
| Tao exam                             |  Yes  |    Yes     |         Yes          |       -        |
| Xem exam                             |  Yes  |    Yes     |         Own          |    Assigned    |
| Sua exam                             |  Yes  |     -      |         Own          |       -        |
| Xoa exam                             |  Yes  |     -      |   Own (no attempt)   |       -        |
| **Thi / Cham diem**                  |       |            |                      |                |
| Bat dau thi                          |   -   |     -      |          -           | Yes (enrolled) |
| Xem bai thi (da nop)                 |  Yes  |    Yes     |      Own course      |      Own       |
| Cham diem tu luan                    |  Yes  |     -      |      Own course      |       -        |
| Xem thong ke                         |  Yes  |    Yes     |      Own course      |      Own       |

**Ghi chu:**

- `Own` = tai nguyen do nguoi dung tao (`CreatorId` = userId)
- `Enrolled` = hoc vien da ghi danh khoa hoc
- `Assigned` = exam duoc gan cho hoc vien (qua Course)

### 15.3 Kiem tra quyen so huu (Resource-based)

Khi Instructor thao tac tren tai nguyen, can kiem tra:

```csharp
// Vi du trong CourseService
var course = _repository.GetById(courseId);
if (course.CreatorId != currentUserId && !IsAdmin(currentUser))
    throw new UnauthorizedAccessException("Ban khong co quyen thao tac tren khoa hoc nay.");
```

---

## 16. Thiet ke Database

### 16.1 Tong quan

Module su dung chung database `lxctpfwi_edumy_master` voi he thong. Cac bang cua module duoc tao trong cung database, voi tien to phu hop.

### 16.2 Cac bang

#### Course (`Courses`)

| Column            | Type          | Nullable | Default    | Constraints                         | Mo ta                        |
| ----------------- | ------------- | -------- | ---------- | ----------------------------------- | ---------------------------- |
| Id                | int           | NO       | -          | PK AUTO_INCREMENT                   | Ma khoa hoc                  |
| Code              | varchar(50)   | YES      | -          | UNIQUE                              | Ma tu dinh nghia             |
| Name              | varchar(255)  | YES      | -          | -                                   | Ten khoa hoc (tu BaseEntity) |
| Title             | varchar(255)  | NO       | -          | -                                   | Tieu de khoa hoc             |
| Description       | longtext      | YES      | -          | -                                   | Mo ta                        |
| Price             | decimal(18,2) | NO       | 0          | -                                   | Gia                          |
| PromotionPrice    | decimal(18,2) | YES      | -          | -                                   | Gia khuyen mai               |
| ThumbnailUrl      | varchar(500)  | YES      | -          | -                                   | URL anh thumbnail            |
| CourseTypeId      | int           | NO       | -          | FK -> CAT_CourseType (Restrict)     | Loai khoa hoc                |
| CreatorId         | varchar(36)   | NO       | -          | FK -> AspNetUsers.Id (Restrict)     | Nguoi tao                    |
| TagId             | int           | YES      | -          | FK -> CAT_Tag (SetNull)             | Tag                          |
| SubjectCategoryId | int           | YES      | -          | FK -> CAT_SubjectCategory (SetNull) | Danh muc                     |
| IsDefault         | tinyint(1)    | YES      | 0          | -                                   | (tu BaseEntity)              |
| SortOrder         | int           | YES      | -          | -                                   | (tu BaseEntity)              |
| CourseStatus      | int           | NO       | 0 (Draft)  | -                                   | Trang thai khoa hoc          |
| CreatedAt         | datetime(6)   | NO       | NOW()      | -                                   |                              |
| CreatedBy         | varchar(255)  | YES      | -          | -                                   |                              |
| UpdatedAt         | datetime(6)   | YES      | -          | -                                   |                              |
| Status            | int           | NO       | 1 (Active) | INDEX                               | Soft delete                  |

**Indexes:**

- PRIMARY KEY (`Id`)
- UNIQUE INDEX `IX_Courses_Code` (`Code`)
- INDEX `IX_Courses_CourseTypeId` (`CourseTypeId`)
- INDEX `IX_Courses_CreatorId` (`CreatorId`)
- INDEX `IX_Courses_SubjectCategoryId` (`SubjectCategoryId`)
- INDEX `IX_Courses_TagId` (`TagId`)
- INDEX `IX_Courses_CourseStatus` (`CourseStatus`)
- INDEX `IX_Courses_Status` (`Status`)

#### CourseSection (`CourseSections`)

| Column   | Type         | Nullable | Constraints                | Mo ta       |
| -------- | ------------ | -------- | -------------------------- | ----------- |
| Id       | int          | NO       | PK AUTO_INCREMENT          |             |
| CourseId | int          | NO       | FK -> Courses.Id (Cascade) |             |
| Title    | varchar(255) | NO       | -                          |             |
| Order    | int          | NO       | -                          |             |
| Status   | int          | NO       | INDEX                      | Soft delete |

**Indexes:**

- PRIMARY KEY (`Id`)
- INDEX `IX_CourseSections_CourseId` (`CourseId`)
- UNIQUE INDEX `IX_CourseSections_CourseId_Order` (`CourseId`, `Order`)

#### Lesson (`Lessons`)

| Column    | Type         | Nullable | Constraints                       | Mo ta                               |
| --------- | ------------ | -------- | --------------------------------- | ----------------------------------- |
| Id        | int          | NO       | PK AUTO_INCREMENT                 |                                     |
| SectionId | int          | NO       | FK -> CourseSections.Id (Cascade) |                                     |
| Title     | varchar(255) | NO       | -                                 |                                     |
| Order     | int          | NO       | -                                 |                                     |
| Type      | int          | NO       | -                                 | 0=Video,1=Document,2=Article,3=Quiz |
| Duration  | int          | YES      | -                                 | Thoi luong (phut)                   |
| Status    | int          | NO       | INDEX                             | Soft delete                         |

**Indexes:**

- PRIMARY KEY (`Id`)
- INDEX `IX_Lessons_SectionId` (`SectionId`)
- UNIQUE INDEX `IX_Lessons_SectionId_Order` (`SectionId`, `Order`)

#### Video (`Videos`)

| Column       | Type          | Nullable | Constraints                        | Mo ta                   |
| ------------ | ------------- | -------- | ---------------------------------- | ----------------------- |
| Id           | int           | NO       | PK AUTO_INCREMENT                  |                         |
| LessonId     | int           | NO       | FK -> Lessons.Id (Cascade), UNIQUE | 1:1 voi Lesson          |
| Title        | varchar(255)  | YES      | -                                  |                         |
| Url          | varchar(1000) | YES      | -                                  | Supabase URL            |
| YoutubeEmbed | varchar(1000) | YES      | -                                  | YouTube embed code      |
| HasStorage   | tinyint(1)    | YES      | -                                  |                         |
| Duration     | int           | YES      | -                                  | Thoi luong video (giay) |

#### Resource (`Resources`)

| Column         | Type          | Nullable | Constraints                        | Mo ta           |
| -------------- | ------------- | -------- | ---------------------------------- | --------------- |
| Id             | int           | NO       | PK AUTO_INCREMENT                  |                 |
| LessonId       | int           | NO       | FK -> Lessons.Id (Cascade), UNIQUE | 1:1 voi Lesson  |
| Title          | varchar(255)  | YES      | -                                  |                 |
| Url            | varchar(1000) | NO       | -                                  | Supabase URL    |
| DocumentTypeId | int           | YES      | FK -> CAT_DocumentType (SetNull)   |                 |
| FileSize       | bigint        | YES      | -                                  | Kich thuoc file |

#### Article (`Articles`)

| Column   | Type     | Nullable | Constraints                        | Mo ta            |
| -------- | -------- | -------- | ---------------------------------- | ---------------- |
| Id       | int      | NO       | PK AUTO_INCREMENT                  |                  |
| LessonId | int      | NO       | FK -> Lessons.Id (Cascade), UNIQUE | 1:1 voi Lesson   |
| Content  | longtext | NO       | -                                  | Markdown content |

#### Enrollment (`Enrollments`)

| Column      | Type         | Nullable | Constraints                                     | Mo ta       |
| ----------- | ------------ | -------- | ----------------------------------------------- | ----------- |
| UserId      | varchar(767) | NO       | PK (composite), FK -> AspNetUsers.Id (Restrict) |             |
| CourseId    | int          | NO       | PK (composite), FK -> Courses.Id (Cascade)      |             |
| EnrolledAt  | datetime(6)  | NO       | -                                               |             |
| CompletedAt | datetime(6)  | YES      | -                                               |             |
| Progress    | decimal(5,2) | NO       | 0.00                                            | 0.00-100.00 |
| Status      | int          | NO       | INDEX                                           |             |

#### Exam (`Exams`)

| Column           | Type          | Nullable | Constraints                     | Mo ta             |
| ---------------- | ------------- | -------- | ------------------------------- | ----------------- |
| Id               | int           | NO       | PK AUTO_INCREMENT               |                   |
| Title            | varchar(255)  | NO       | -                               |                   |
| CreatorId        | varchar(36)   | NO       | FK -> AspNetUsers.Id (Restrict) |                   |
| CourseId         | int           | YES      | FK -> Courses.Id (SetNull)      | null = standalone |
| DurationMinutes  | int           | NO       | 60                              |                   |
| TotalPoints      | decimal(18,2) | NO       | -                               |                   |
| PassingScore     | decimal(18,2) | YES      | -                               |                   |
| ShuffleQuestions | tinyint(1)    | NO       | true                            |                   |
| ShuffleOptions   | tinyint(1)    | NO       | true                            |                   |
| MaxAttempts      | int           | NO       | 0 (unlimited)                   |                   |
| ShowResult       | tinyint(1)    | NO       | true                            |                   |
| Status           | int           | NO       | INDEX                           |                   |

#### Question (`Questions`)

| Column       | Type          | Nullable | Constraints                     | Mo ta                                   |
| ------------ | ------------- | -------- | ------------------------------- | --------------------------------------- |
| Id           | int           | NO       | PK AUTO_INCREMENT               |                                         |
| Content      | longtext      | NO       | -                               |                                         |
| CreatorId    | varchar(36)   | NO       | FK -> AspNetUsers.Id (Restrict) |                                         |
| Point        | decimal(18,2) | NO       | 1.0                             |                                         |
| QuestionType | int           | NO       | 0                               | 0=Single,1=Multiple,2=TrueFalse,3=Essay |
| Status       | int           | NO       | INDEX                           |                                         |

#### QuestionOption (`QuestionOptions`)

| Column     | Type       | Nullable | Constraints                  | Mo ta |
| ---------- | ---------- | -------- | ---------------------------- | ----- |
| Id         | int        | NO       | PK AUTO_INCREMENT            |       |
| QuestionId | int        | NO       | FK -> Questions.Id (Cascade) |       |
| Content    | longtext   | NO       | -                            |       |
| IsCorrect  | tinyint(1) | NO       | false                        |       |
| SortOrder  | int        | NO       | 0                            |       |

#### ExamQuestion (`ExamQuestions`)

| Column     | Type          | Nullable | Constraints                                   | Mo ta         |
| ---------- | ------------- | -------- | --------------------------------------------- | ------------- |
| ExamId     | int           | NO       | PK (composite), FK -> Exams.Id (Cascade)      |               |
| QuestionId | int           | NO       | PK (composite), FK -> Questions.Id (Restrict) |               |
| Point      | decimal(18,2) | YES      | -                                             | Override diem |
| SortOrder  | int           | NO       | 0                                             |               |

#### ExamAttempt (`ExamAttempts`)

| Column         | Type          | Nullable | Constraints                     | Mo ta |
| -------------- | ------------- | -------- | ------------------------------- | ----- |
| Id             | int           | NO       | PK AUTO_INCREMENT               |       |
| ExamId         | int           | NO       | FK -> Exams.Id (Cascade)        |       |
| UserId         | varchar(36)   | NO       | FK -> AspNetUsers.Id (Restrict) |       |
| StartAt        | datetime(6)   | NO       | -                               |       |
| SubmitAt       | datetime(6)   | YES      | -                               |       |
| Score          | decimal(18,2) | YES      | -                               |       |
| TotalCorrect   | int           | YES      | -                               |       |
| TotalQuestions | int           | YES      | -                               |       |
| Status         | int           | NO       | 0 (InProgress)                  |       |

#### AttemptQuestion (`AttemptQuestions`)

| Column     | Type | Nullable | Constraints                     | Mo ta                   |
| ---------- | ---- | -------- | ------------------------------- | ----------------------- |
| Id         | int  | NO       | PK AUTO_INCREMENT               |                         |
| AttemptId  | int  | NO       | FK -> ExamAttempts.Id (Cascade) |                         |
| QuestionId | int  | NO       | FK -> Questions.Id (Restrict)   |                         |
| Order      | int  | NO       | -                               | Thu tu sau khi xao tron |

#### AttemptAnswer (`AttemptAnswers`)

| Column           | Type          | Nullable | Constraints                        | Mo ta               |
| ---------------- | ------------- | -------- | ---------------------------------- | ------------------- |
| Id               | int           | NO       | PK AUTO_INCREMENT                  |                     |
| AttemptId        | int           | NO       | FK -> ExamAttempts.Id (Cascade)    |                     |
| QuestionId       | int           | NO       | FK -> Questions.Id (Restrict)      |                     |
| SelectedOptionId | int           | YES      | FK -> QuestionOptions.Id (SetNull) |                     |
| EssayAnswer      | longtext      | YES      | -                                  |                     |
| Score            | decimal(18,2) | YES      | -                                  | Cham tu luan        |
| Feedback         | longtext      | YES      | -                                  | Phan hoi giang vien |

#### Voucher (`Vouchers`)

| Column        | Type          | Nullable | Constraints                      | Mo ta             |
| ------------- | ------------- | -------- | -------------------------------- | ----------------- |
| Id            | int           | NO       | PK AUTO_INCREMENT                |                   |
| VoucherTypeId | int           | NO       | FK -> CAT_VoucherType (Restrict) |                   |
| Code          | varchar(50)   | NO       | UNIQUE                           | Ma voucher        |
| Name          | varchar(255)  | YES      | -                                |                   |
| Description   | longtext      | YES      | -                                |                   |
| DiscountType  | int           | NO       | 0=Percentage,1=Fixed             |                   |
| DiscountValue | decimal(18,2) | NO       | -                                |                   |
| Condition     | longtext      | YES      | -                                | Dieu kien ap dung |
| MaxUsage      | int           | NO       | 0=unlimited                      |                   |
| CurrentUsage  | int           | NO       | 0                                |                   |
| StartDate     | datetime(6)   | YES      | -                                |                   |
| EndDate       | datetime(6)   | YES      | -                                |                   |
| Status        | int           | NO       | INDEX                            |                   |

#### UserVoucher (`UserVouchers`)

| Column    | Type        | Nullable | Constraints                                     | Mo ta             |
| --------- | ----------- | -------- | ----------------------------------------------- | ----------------- |
| UserId    | varchar(36) | NO       | PK (composite), FK -> AspNetUsers.Id (Restrict) |                   |
| VoucherId | int         | NO       | PK (composite), FK -> Vouchers.Id (Cascade)     |                   |
| ExpireAt  | datetime(6) | YES      | -                                               |                   |
| IsUsed    | tinyint(1)  | NO       | false                                           |                   |
| UsedAt    | datetime(6) | YES      | -                                               |                   |
| OrderId   | varchar(50) | YES      | -                                               | Lien ket don hang |
| CreatedAt | datetime(6) | NO       | NOW()                                           |                   |

### 16.3 Entity Relationships

```
CAT_CourseType         1---* Course
CAT_SubjectCategory    1---* Course
CAT_Tag                1---* Course
AspNetUsers            1---* Course (as Creator)
AspNetUsers            1---* Enrollment (as Student)
AspNetUsers            1---* Exam (as Creator)
AspNetUsers            1---* Question (as Creator)
AspNetUsers            1---* ExamAttempt (as Student)
Course                 1---* CourseSection
CourseSection          1---* Lesson
Lesson                 1---1 Video (optional)
Lesson                 1---1 Resource (optional)
Lesson                 1---1 Article (optional)
Course                 1---* Enrollment
Course                 1---* Exam
Exam                   *---* Question (qua ExamQuestion)
Exam                   1---* ExamAttempt
ExamAttempt            1---* AttemptQuestion
ExamAttempt            1---* AttemptAnswer
Question               1---* QuestionOption
VoucherType            1---* Voucher
Voucher                *---* User (qua UserVoucher)
```

### 16.4 SaveChanges Override

Khi SaveChanges, tu dong:

- `CreatedAt` = `DateTime.UtcNow` cho entity moi (co field CreatedAt)
- `UpdatedAt` = `DateTime.UtcNow` cho entity bi sua (co field UpdatedAt)

---

## 17. Thiet ke API

### 17.1 Cau hinh co ban

| Thuoc tinh        | Gia tri                                     |
| ----------------- | ------------------------------------------- |
| Base URL          | `/api/course`                               |
| Content-Type      | `application/json`                          |
| Response Envelope | `ResultModel` (success/error/data)          |
| Authentication    | Bearer JWT (mac dinh tat ca endpoint)       |
| Authorization     | Role-based + Resource-based                 |
| Localization      | Header `Accept-Language` hoac `?culture=vi` |

### 17.2 Response Envelope (ResultModel)

**Success:**

```json
{
    "success": true,
    "error": "",
    "data": {}
}
```

**Error:**

```json
{
    "success": false,
    "error": "COURSE_NOT_FOUND",
    "data": {
        "message": "Khong tim thay khoa hoc."
    }
}
```

**Validation Error:**

```json
{
    "success": false,
    "error": "",
    "data": {
        "title": "Validation failed",
        "status": 400,
        "errors": {
            "Title": ["Tieu de khong duoc de trong."],
            "Price": ["Gia phai lon hon 0."]
        }
    }
}
```

---

### 17.3 Course Endpoints (`/api/course`)

#### GET /api/course

**Muc dich:** Lay danh sach khoa hoc (co phan trang, loc, sap xep).

| Thuoc tinh     | Gia tri                                                            |
| -------------- | ------------------------------------------------------------------ |
| Authentication | Bearer JWT                                                         |
| Authorization  | Admin/Maintainer: all; Instructor: own; User: published + enrolled |
| HTTP Method    | GET                                                                |
| URL            | `/api/course`                                                      |

**Query Parameters:**

| Param             | Type   | Bat buoc | Mo ta                          |
| ----------------- | ------ | -------- | ------------------------------ |
| page              | int    | Khong    | Trang (mac dinh 1)             |
| size              | int    | Khong    | So ban ghi/trang (mac dinh 20) |
| search            | string | Khong    | Tim kiem theo Title            |
| courseTypeId      | int    | Khong    | Loc theo loai khoa hoc         |
| subjectCategoryId | int    | Khong    | Loc theo danh muc              |
| courseStatus      | int    | Khong    | Loc theo trang thai            |
| tagId             | int    | Khong    | Loc theo tag                   |
| sortBy            | string | Khong    | `title`, `createdAt`, `price`  |
| sortDir           | string | Khong    | `asc` hoac `desc`              |

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "items": [
            {
                "id": 1,
                "title": "Khoa hoc C# co ban",
                "code": "CSHARP101",
                "price": 500000,
                "promotionPrice": 299000,
                "thumbnailUrl": "https://supabase.storage/...",
                "courseType": "Online",
                "courseStatus": "Published",
                "creatorName": "Nguyen Van A",
                "totalLessons": 12,
                "totalEnrollments": 45,
                "createdAt": "2026-07-01T10:00:00Z"
            }
        ],
        "total": 100,
        "page": 1,
        "size": 20,
        "totalPages": 5
    }
}
```

---

#### GET /api/course/{id}

**Muc dich:** Lay chi tiet khoa hoc (bao gom Sections + Lessons).

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "id": 1,
        "title": "Khoa hoc C# co ban",
        "code": "CSHARP101",
        "description": "<p>Noi dung khoa hoc...</p>",
        "price": 500000,
        "promotionPrice": 299000,
        "thumbnailUrl": "https://...",
        "courseTypeId": 1,
        "courseType": "Online",
        "subjectCategoryId": 5,
        "subjectCategory": "Lap trinh",
        "tagId": 2,
        "tag": "C#",
        "creatorId": "usr_a1b2c3d4",
        "creatorName": "Nguyen Van A",
        "courseStatus": "Published",
        "totalSections": 3,
        "totalLessons": 12,
        "sections": [
            {
                "id": 1,
                "title": "Chuong 1: Gioi thieu",
                "order": 1,
                "lessons": [
                    {
                        "id": 1,
                        "title": "Bai 1: Tong quan",
                        "order": 1,
                        "type": 0,
                        "typeName": "Video",
                        "duration": 15
                    }
                ]
            }
        ],
        "createdAt": "2026-07-01T10:00:00Z"
    }
}
```

---

#### POST /api/course

**Muc dich:** Tao khoa hoc moi (Draft).

| Thuoc tinh     | Gia tri                       |
| -------------- | ----------------------------- |
| Authentication | Bearer JWT                    |
| Authorization  | Admin, Maintainer, Instructor |
| HTTP Method    | POST                          |
| URL            | `/api/course`                 |

**Request Body:**

```json
{
    "title": "Khoa hoc C# co ban",
    "code": "CSHARP101",
    "description": "<p>Noi dung khoa hoc</p>",
    "price": 500000,
    "promotionPrice": 299000,
    "courseTypeId": 1,
    "subjectCategoryId": 5,
    "tagId": 2
}
```

**Quy tac:**

- `CreatorId` tu dong gan = userId hien tai
- `CourseStatus` tu dong = Draft
- `Code` optional — neu khong co, tu dong sinh

**Success Response (201 Created):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "id": 1,
        "title": "Khoa hoc C# co ban",
        "courseStatus": "Draft",
        "createdAt": "2026-07-23T10:00:00Z"
    }
}
```

---

#### PUT /api/course/{id}

**Muc dich:** Cap nhat thong tin khoa hoc.

| Thuoc tinh     | Gia tri                             |
| -------------- | ----------------------------------- |
| Authentication | Bearer JWT                          |
| Authorization  | Admin, Maintainer, Instructor (own) |
| HTTP Method    | PUT                                 |

**Request Body:** (cac truong can cap nhat)

```json
{
    "title": "Khoa hoc C# nang cao",
    "price": 600000,
    "promotionPrice": 350000
}
```

---

#### DELETE /api/course/{id}

**Muc dich:** Xoa mem khoa hoc.

| Thuoc tinh     | Gia tri                                      |
| -------------- | -------------------------------------------- |
| Authentication | Bearer JWT                                   |
| Authorization  | Admin, Instructor (own, khong co enrollment) |
| HTTP Method    | DELETE                                       |

**Quy tac:**

- `Status = GeneralStatus.Deleted` (soft delete)
- Kiem tra ReferenceCheck: khong xoa duoc neu co Enrollment active

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Khoa hoc da duoc xoa."
    }
}
```

---

#### PATCH /api/course/{id}/status

**Muc dich:** Chuyen trang thai khoa hoc.

| Thuoc tinh     | Gia tri                                                 |
| -------------- | ------------------------------------------------------- |
| Authentication | Bearer JWT                                              |
| Authorization  | Admin, Maintainer (publish), Instructor (submit review) |
| HTTP Method    | PATCH                                                   |

**Request Body:**

```json
{
    "courseStatus": 1
}
```

**Cac gia tri `courseStatus`:**

- `1` = Draft -> Review (gui duyet)
- `2` = Review -> Published (duyet)
- `0` = Review -> Draft (tu choi)
- `3` = Published -> Archived

---

#### POST /api/course/{id}/thumbnail

**Muc dich:** Upload anh thumbnail cho khoa hoc.

| Thuoc tinh     | Gia tri                             |
| -------------- | ----------------------------------- |
| Authentication | Bearer JWT                          |
| Authorization  | Admin, Maintainer, Instructor (own) |
| HTTP Method    | POST                                |
| Content-Type   | multipart/form-data                 |

**Request Body:** Form-data voi field `file` (image)

**Quy tac:**

- Chi chap nhan: jpeg, png, webp, bmp
- Tu dong resize ve max 1024px + convert WebP
- Upload len Supabase -> luu URL vao `ThumbnailUrl`

---

### 17.4 Section Endpoints (`/api/course/{courseId}/section`)

| Method | URL                                      | Authentication |   Authorization    | Mo ta                        |
| ------ | ---------------------------------------- | :------------: | :----------------: | ---------------------------- |
| GET    | `/api/course/{courseId}/section`         |      Yes       | Enrolled/Own/Admin | Danh sach section            |
| POST   | `/api/course/{courseId}/section`         |      Yes       |     Own/Admin      | Tao section moi              |
| PUT    | `/api/course/{courseId}/section/{id}`    |      Yes       |     Own/Admin      | Sua section                  |
| DELETE | `/api/course/{courseId}/section/{id}`    |      Yes       |     Own/Admin      | Xoa section (cascade lesson) |
| PATCH  | `/api/course/{courseId}/section/reorder` |      Yes       |     Own/Admin      | Sap xep lai thu tu           |

**POST /api/course/{courseId}/section**

**Request Body:**

```json
{
    "title": "Chuong 1: Gioi thieu"
}
```

**Quy tac:** `Order` tu dong = max(Order) + 1 trong cung Course.

**PATCH /api/course/{courseId}/section/reorder**

**Request Body:**

```json
{
    "orders": [
        { "id": 3, "order": 1 },
        { "id": 1, "order": 2 },
        { "id": 2, "order": 3 }
    ]
}
```

---

### 17.5 Lesson Endpoints (`/api/course/{courseId}/section/{sectionId}/lesson`)

| Method | URL                       | Authentication |   Authorization    | Mo ta              |
| ------ | ------------------------- | :------------: | :----------------: | ------------------ |
| GET    | `/api/.../lesson`         |      Yes       | Enrolled/Own/Admin | Danh sach lesson   |
| POST   | `/api/.../lesson`         |      Yes       |     Own/Admin      | Tao lesson moi     |
| PUT    | `/api/.../lesson/{id}`    |      Yes       |     Own/Admin      | Sua lesson         |
| DELETE | `/api/.../lesson/{id}`    |      Yes       |     Own/Admin      | Xoa lesson         |
| PATCH  | `/api/.../lesson/reorder` |      Yes       |     Own/Admin      | Sap xep lai thu tu |

**POST /api/course/{courseId}/section/{sectionId}/lesson**

**Request Body:**

```json
{
    "title": "Bai 1: Gioi thieu",
    "type": 0,
    "duration": 15
}
```

**Quy tac:**

- Sau khi tao Lesson, can tao content detail tuong ung (Video/Resource/Article)
- `Order` tu dong = max(Order) + 1 trong cung Section

**GET /api/course/{courseId}/section/{sectionId}/lesson/{id}/content**

Tra ve content detail theo Lesson.Type:

```json
{
    "id": 1,
    "lessonId": 1,
    "type": 0,
    "data": {
        "title": "Video gioi thieu",
        "url": "https://supabase.storage/...",
        "duration": 900
    }
}
```

---

### 17.6 Upload Endpoints

#### POST /api/upload/video

**Muc dich:** Upload video cho Lesson (Type = Video).

| Thuoc tinh    | Gia tri                       |
| ------------- | ----------------------------- |
| Authorization | Admin, Maintainer, Instructor |
| HTTP Method   | POST                          |
| Content-Type  | multipart/form-data           |

**Request Body:** Form-data: `lessonId` (int) + `file` (video file)

#### POST /api/upload/document

**Muc dich:** Upload document cho Lesson (Type = Document).

Tuong tu upload video, voi field `documentTypeId` (int?) de xac dinh PDF/Slide.

#### POST /api/upload/image

**Muc dich:** Upload hinh anh (cho Article content, thumbnail).

Tu dong process: resize + WebP conversion.

---

### 17.7 Question Endpoints (`/api/question`)

| Method | URL                    | Authentication |   Authorization    | Mo ta                      |
| ------ | ---------------------- | :------------: | :----------------: | -------------------------- |
| GET    | `/api/question`        |      Yes       | All (own hoac all) | Danh sach cau hoi          |
| GET    | `/api/question/{id}`   |      Yes       |     Own/Admin      | Chi tiet cau hoi + options |
| POST   | `/api/question`        |      Yes       | Instructor, Admin  | Tao cau hoi                |
| PUT    | `/api/question/{id}`   |      Yes       |     Own/Admin      | Sua cau hoi                |
| DELETE | `/api/question/{id}`   |      Yes       |     Own/Admin      | Xoa cau hoi                |
| POST   | `/api/question/import` |      Yes       | Instructor, Admin  | Import CSV/Excel           |
| GET    | `/api/question/export` |      Yes       | Instructor, Admin  | Export CSV/Excel           |

**POST /api/question**

**Request Body (Single Choice):**

```json
{
    "content": "1+1 bang may?",
    "questionType": 0,
    "point": 1.0,
    "options": [
        { "content": "2", "isCorrect": true, "sortOrder": 1 },
        { "content": "3", "isCorrect": false, "sortOrder": 2 },
        { "content": "4", "isCorrect": false, "sortOrder": 3 },
        { "content": "1", "isCorrect": false, "sortOrder": 4 }
    ]
}
```

**Request Body (Essay):**

```json
{
    "content": "Hay giai thich OOP la gi?",
    "questionType": 3,
    "point": 5.0,
    "options": []
}
```

**Validation:**

- Single Choice: Can >= 2 options, dung 1 dap an
- Multiple Choice: Can >= 2 options, dung >= 1 dap an
- True/False: Can dung 2 options, dung 1 dap an
- Essay: Khong can options

---

### 17.8 Exam Endpoints (`/api/exam`)

| Method | URL                                     | Authentication |        Authorization         | Mo ta                     |
| ------ | --------------------------------------- | :------------: | :--------------------------: | ------------------------- |
| GET    | `/api/exam`                             |      Yes       |             All              | Danh sach exam            |
| GET    | `/api/exam/{id}`                        |      Yes       |  Own/Admin (hoac assigned)   | Chi tiet exam + questions |
| POST   | `/api/exam`                             |      Yes       |      Instructor, Admin       | Tao exam                  |
| PUT    | `/api/exam/{id}`                        |      Yes       |          Own/Admin           | Sua exam                  |
| DELETE | `/api/exam/{id}`                        |      Yes       | Own/Admin (khong co attempt) | Xoa exam                  |
| POST   | `/api/exam/{id}/questions`              |      Yes       |          Own/Admin           | Them cau hoi vao exam     |
| DELETE | `/api/exam/{id}/questions/{questionId}` |      Yes       |          Own/Admin           | Xoa cau hoi khoi exam     |

**POST /api/exam**

**Request Body:**

```json
{
    "title": "Bai kiem tra cuoi ky C#",
    "courseId": 1,
    "durationMinutes": 90,
    "passingScore": 5.0,
    "shuffleQuestions": true,
    "shuffleOptions": true,
    "maxAttempts": 2,
    "showResult": true
}
```

---

### 17.9 Attempt Endpoints (`/api/exam/{examId}/attempt`)

| Method | URL                                      | Authentication | Authorization | Mo ta                                          |
| ------ | ---------------------------------------- | :------------: | :-----------: | ---------------------------------------------- |
| POST   | `/api/exam/{examId}/attempt/start`       |      Yes       | Enrolled User | Bat dau thi                                    |
| POST   | `/api/exam/{examId}/attempt/{id}/submit` |      Yes       |      Own      | Nop bai                                        |
| POST   | `/api/exam/{examId}/attempt/{id}/save`   |      Yes       |      Own      | Luu nhap                                       |
| GET    | `/api/exam/{examId}/attempt/{id}`        |      Yes       |   Own/Admin   | Xem bai thi (chi tiet)                         |
| GET    | `/api/exam/{examId}/attempt`             |      Yes       |   Own/Admin   | Danh sach bai thi (cua minh hoac cua khoa hoc) |

**POST /api/exam/{examId}/attempt/start**

**Quy tac:**

- Kiem tra MaxAttempts
- Tao ExamAttempt (StartAt = Now)
- Lay questions, shuffle neu can, ghi AttemptQuestion
- Tra ve danh sach cau hoi (khong bao gom dap an dung)

**Response:**

```json
{
    "success": true,
    "error": "",
    "data": {
        "attemptId": 1,
        "examId": 1,
        "startAt": "2026-07-23T10:00:00Z",
        "durationMinutes": 90,
        "endAt": "2026-07-23T11:30:00Z",
        "questions": [
            {
                "attemptQuestionId": 1,
                "questionId": 10,
                "content": "1+1 bang may?",
                "questionType": 0,
                "options": [
                    { "optionId": 40, "content": "3" },
                    { "optionId": 38, "content": "2" },
                    { "optionId": 41, "content": "1" },
                    { "optionId": 39, "content": "4" }
                ]
            }
        ]
    }
}
```

**POST /api/exam/{examId}/attempt/{id}/submit**

**Request Body:**

```json
{
    "answers": [
        { "attemptQuestionId": 1, "selectedOptionId": 38 },
        {
            "attemptQuestionId": 2,
            "selectedOptionId": null,
            "essayAnswer": "OOP la ..."
        }
    ]
}
```

**Quy tac:**

- `SubmitAt` = Now
- Tu dong cham diem (trac nghiem)
- Tra ve ket qua neu `ShowResult = true`

**POST /api/exam/{examId}/attempt/{id}/save**

Tuong tu submit nhung khong cham diem — chi luu tam. Goi dinh ky (moi 60s) tu FE.

---

### 17.10 Grading Endpoints (`/api/exam/{examId}/attempt/{attemptId}/grade`)

| Method | URL                                                         | Authentication |         Authorization          | Mo ta                      |
| ------ | ----------------------------------------------------------- | :------------: | :----------------------------: | -------------------------- |
| PUT    | `/api/exam/{examId}/attempt/{attemptId}/grade/{questionId}` |      Yes       | Instructor (own course), Admin | Cham diem tu luan          |
| GET    | `/api/exam/{examId}/attempt/{attemptId}/grade`              |      Yes       | Instructor (own course), Admin | Danh sach can cham (essay) |

**PUT /api/exam/{examId}/attempt/{attemptId}/grade/{questionId}**

**Request Body:**

```json
{
    "score": 4.0,
    "feedback": "Bai lam tot, can bo sung them vi du."
}
```

**Quy tac:**

- `score` tu 0 -> max diem cua cau hoi
- Sau khi cham xong tat ca cau tu luan -> `ExamAttempt.Status = Graded`
- Tu dong tinh lai `ExamAttempt.Score`

---

### 17.11 Enrollment Endpoints (`/api/enrollment`)

| Method | URL                                 | Authentication |   Authorization   | Mo ta                   |
| ------ | ----------------------------------- | :------------: | :---------------: | ----------------------- |
| POST   | `/api/enrollment`                   |      Yes       |       User        | Ghi danh khoa hoc       |
| GET    | `/api/enrollment/my`                |      Yes       |       User        | Khoa hoc da ghi danh    |
| GET    | `/api/enrollment/course/{courseId}` |      Yes       | Instructor, Admin | Hoc vien trong khoa hoc |
| DELETE | `/api/enrollment/course/{courseId}` |      Yes       |    User (own)     | Huy ghi danh            |

**POST /api/enrollment**

**Request Body:**

```json
{
    "courseId": 1
}
```

**Quy tac:**

- Chi ghi danh duoc khoa hoc Published
- Khong duoc ghi danh trung lap
- Tu dong gan `Status = Active`

---

### 17.12 Statistics Endpoints

| Method | URL                                    | Authentication |   Authorization   | Mo ta                             |
| ------ | -------------------------------------- | :------------: | :---------------: | --------------------------------- |
| GET    | `/api/statistics/instructor/dashboard` |      Yes       |    Instructor     | Thong ke tong quan cho Instructor |
| GET    | `/api/statistics/course/{courseId}`    |      Yes       | Instructor, Admin | Thong ke chi tiet 1 khoa hoc      |
| GET    | `/api/statistics/admin/overview`       |      Yes       |       Admin       | Thong ke toan he thong            |
| GET    | `/api/statistics/my-progress`          |      Yes       |       User        | Tien trinh hoc tap cua User       |

---

## 18. Quy tac Validation

### 18.1 Course Validation

| Truong         | Quy tac                 | Error Code                                    |
| -------------- | ----------------------- | --------------------------------------------- |
| Title          | Bat buoc, 1-255 ky tu   | COURSE_TITLE_REQUIRED / COURSE_TITLE_TOO_LONG |
| Code           | Toi da 50 ky tu, unique | COURSE_CODE_DUPLICATE                         |
| Price          | >= 0                    | COURSE_PRICE_INVALID                          |
| PromotionPrice | < Price (neu co)        | COURSE_PROMOTION_INVALID                      |
| CourseTypeId   | Bat buoc, phai ton tai  | COURSE_TYPE_REQUIRED                          |
| ThumbnailUrl   | Phai la URL anh hop le  | COURSE_THUMBNAIL_INVALID                      |

### 18.2 Question Validation

| Truong              | Quy tac                        | Error Code                        |
| ------------------- | ------------------------------ | --------------------------------- |
| Content             | Bat buoc                       | QUESTION_CONTENT_REQUIRED         |
| QuestionType        | 0-3                            | QUESTION_TYPE_INVALID             |
| Point               | > 0                            | QUESTION_POINT_INVALID            |
| Options (Single)    | >= 2 options, 1 IsCorrect      | QUESTION_OPTIONS_SINGLE_INVALID   |
| Options (Multiple)  | >= 2 options, >= 1 IsCorrect   | QUESTION_OPTIONS_MULTIPLE_INVALID |
| Options (TrueFalse) | Exactly 2 options, 1 IsCorrect | QUESTION_OPTIONS_TF_INVALID       |
| Options (Essay)     | 0 options                      | QUESTION_OPTIONS_ESSAY_INVALID    |

### 18.3 Exam Validation

| Truong          | Quy tac                       | Error Code                 |
| --------------- | ----------------------------- | -------------------------- |
| Title           | Bat buoc, 1-255               | EXAM_TITLE_REQUIRED        |
| DurationMinutes | >= 1, <= 480 (8 tieng)        | EXAM_DURATION_INVALID      |
| TotalPoints     | > 0                           | EXAM_POINTS_INVALID        |
| PassingScore    | >= 0, <= TotalPoints          | EXAM_PASSING_SCORE_INVALID |
| Questions       | >= 1 cau hoi truoc khi active | EXAM_NO_QUESTIONS          |

### 18.4 Attempt Validation

| Truong      | Quy tac                | Error Code            |
| ----------- | ---------------------- | --------------------- |
| MaxAttempts | Kiem tra so lan da thi | ATTEMPT_MAX_REACHED   |
| Time        | Kiem tra het gio       | ATTEMPT_TIME_EXPIRED  |
| ExamStatus  | Exam phai Active       | ATTEMPT_EXAM_INACTIVE |
| Enrollment  | Hoc vien phai enrolled | ATTEMPT_NOT_ENROLLED  |

---

## 19. Ma loi & Error Handling

### 19.1 Ma loi Course

| Ma loi                   | HTTP | Mo ta                               |
| ------------------------ | ---- | ----------------------------------- |
| COURSE_NOT_FOUND         | 404  | Khong tim thay khoa hoc             |
| COURSE_TITLE_REQUIRED    | 400  | Tieu de khong duoc de trong         |
| COURSE_PRICE_INVALID     | 400  | Gia khong hop le                    |
| COURSE_PROMOTION_INVALID | 400  | Gia khuyen mai phai nho hon gia goc |
| COURSE_CODE_DUPLICATE    | 409  | Ma khoa hoc da ton tai              |
| COURSE_TYPE_REQUIRED     | 400  | Loai khoa hoc khong duoc de trong   |
| COURSE_CANNOT_DELETE     | 409  | Khong the xoa do co Enrollment      |
| COURSE_STATUS_INVALID    | 400  | Trang thai chuyen doi khong hop le  |
| COURSE_NOT_PUBLISHED     | 400  | Khoa hoc chua duoc xuat ban         |
| COURSE_NO_SECTION        | 400  | Khoa hoc chua co Section nao        |
| COURSE_NO_LESSON         | 400  | Khoa hoc chua co Lesson nao         |

### 19.2 Ma loi Section/Lesson

| Ma loi                  | HTTP | Mo ta                    |
| ----------------------- | ---- | ------------------------ |
| SECTION_NOT_FOUND       | 404  | Khong tim thay Section   |
| LESSON_NOT_FOUND        | 404  | Khong tim thay Lesson    |
| LESSON_TYPE_INVALID     | 400  | Loai Lesson khong hop le |
| SECTION_ORDER_DUPLICATE | 409  | Order bi trung           |

### 19.3 Ma loi Question

| Ma loi                   | HTTP | Mo ta                                |
| ------------------------ | ---- | ------------------------------------ |
| QUESTION_NOT_FOUND       | 404  | Khong tim thay cau hoi               |
| QUESTION_OPTIONS_INVALID | 400  | So luong dap an khong hop le         |
| QUESTION_TYPE_INVALID    | 400  | Loai cau hoi khong hop le            |
| QUESTION_IN_USE          | 409  | Cau hoi dang duoc su dung trong Exam |
| QUESTION_IMPORT_FAILED   | 400  | Import that bai                      |

### 19.4 Ma loi Exam/Attempt

| Ma loi                    | HTTP | Mo ta                       |
| ------------------------- | ---- | --------------------------- |
| EXAM_NOT_FOUND            | 404  | Khong tim thay bai thi      |
| EXAM_NO_QUESTIONS         | 400  | Bai thi chua co cau hoi     |
| EXAM_NOT_ACTIVE           | 400  | Bai thi chua duoc kich hoat |
| ATTEMPT_NOT_FOUND         | 404  | Khong tim thay bai lam      |
| ATTEMPT_MAX_REACHED       | 400  | Da het so lan thi           |
| ATTEMPT_TIME_EXPIRED      | 400  | Het thoi gian lam bai       |
| ATTEMPT_ALREADY_SUBMITTED | 400  | Bai thi da duoc nop         |
| ATTEMPT_GRADE_INVALID     | 400  | Diem cham khong hop le      |

### 19.5 Ma loi Enrollment

| Ma loi                | HTTP | Mo ta                       |
| --------------------- | ---- | --------------------------- |
| ENROLLMENT_EXISTS     | 409  | Da ghi danh khoa hoc nay    |
| ENROLLMENT_NOT_FOUND  | 404  | Chua ghi danh khoa hoc      |
| COURSE_NOT_ENROLLABLE | 400  | Khoa hoc khong the ghi danh |

### 19.6 Ma loi Authorization

| Ma loi             | HTTP | Mo ta                                     |
| ------------------ | ---- | ----------------------------------------- |
| COURSE_FORBIDDEN   | 403  | Khong co quyen thao tac tren khoa hoc nay |
| QUESTION_FORBIDDEN | 403  | Khong co quyen thao tac tren cau hoi nay  |
| EXAM_FORBIDDEN     | 403  | Khong co quyen thao tac tren bai thi nay  |

---

## 20. Xu ly dong thoi & Consistency

### 20.1 Concurrency

- Su dung `ConcurrencyStamp` cho Identity (mac dinh)
- Cho entity `Course`, co the them `[ConcurrencyCheck]` hoac `RowVersion` neu can

### 20.2 Auto-save Draft (Exam)

- FE goi `/api/exam/{examId}/attempt/{id}/save` moi 60 giay
- Luu AttemptAnswer hien tai vao DB
- Neu mat ket noi, bai lam duoc luu, co the tiep tuc

### 20.3 Het gio tu dong nop

- **Client-side:** FE dem nguoc thoi gian, tu dong submit khi ve 0
- **Server-side:** Kiem tra `StartAt + DurationMinutes` khi submit. Neu qua gio, tu dong set `SubmitAt`, cham diem

### 20.4 Transaction

Cac operation can transaction:

- Tao Course + Sections (bulk)
- Submit Exam + cham diem (nham tranh inconsistent state)
- Ghi danh Enrollment + check duplicate

Su dung `IUnitOfWork` hoac `DbContext.Database.BeginTransactionAsync()`.

---

## 21. So do Sequence

### 21.1 Tao khoa hoc

```mermaid
sequenceDiagram
    actor Instructor
    participant API
    participant CourseService
    participant Repository
    participant Supabase

    Instructor->>API: POST /api/course { title, price, ... }
    API->>CourseService: CreateAsync(request)
    CourseService->>CourseService: Validate business rules
    CourseService->>CourseService: Set CreatorId = currentUserId
    CourseService->>CourseService: Set CourseStatus = Draft
    CourseService->>CourseService: Generate Code (if empty)
    CourseService->>Repository: Add(course)
    CourseService->>Repository: SaveChanges()
    Repository-->>CourseService: course with Id
    CourseService-->>API: CourseResponse
    API-->>Instructor: 201 Created
```

### 21.2 Them Section + Lesson + Upload Video

```mermaid
sequenceDiagram
    actor Instructor
    participant API
    participant LessonService
    participant SupabaseService
    participant Repository

    Instructor->>API: POST /section { title }
    API->>LessonService: CreateSection(courseId, request)
    LessonService->>Repository: Add(section)
    Repository-->>LessonService: section
    LessonService-->>API: 201

    Instructor->>API: POST /lesson { title, type: 0 }
    API->>LessonService: CreateLesson(sectionId, request)
    LessonService->>Repository: Add(lesson)
    Repository-->>LessonService: lesson
    LessonService-->>API: 201

    Instructor->>API: POST /upload/video (form-data)
    API->>SupabaseService: UploadFileAsync(file, "courses/1/videos/")
    SupabaseService-->>API: videoUrl
    API->>LessonService: AttachVideo(lessonId, url)
    LessonService->>Repository: Add(videoDetail)
    API-->>Instructor: 200 { url }
```

### 21.3 Thi va cham diem tu dong

```mermaid
sequenceDiagram
    actor Student
    participant API
    participant ExamService
    participant GradingService
    participant Repository

    Student->>API: POST /exam/1/attempt/start
    API->>ExamService: StartAttempt(examId, userId)
    ExamService->>ExamService: Check MaxAttempts
    ExamService->>ExamService: Shuffle questions & options
    ExamService->>Repository: Create Attempt + AttemptQuestions
    ExamService-->>API: attempt with questions (no answers)
    API-->>Student: 200 { questions }

    Student->>API: POST /exam/1/attempt/1/submit { answers }
    API->>ExamService: SubmitAttempt(attemptId, answers)
    ExamService->>GradingService: GradeAsync(attempt)
    GradingService->>GradingService: Auto-grade MCQ/TrueFalse
    GradingService->>GradingService: Leave Essay ungraded
    GradingService->>Repository: Update AttemptAnswers + Score
    GradingService-->>ExamService: GradingResult
    ExamService-->>API: 200 { score, correct, total }
    API-->>Student: Response
```

### 21.4 Cham diem tu luan

```mermaid
sequenceDiagram
    actor Instructor
    participant API
    participant GradingService
    participant Repository

    Instructor->>API: GET /exam/1/attempt/2/grade
    API->>GradingService: GetUngradedQuestions(attemptId)
    GradingService->>Repository: Get essay answers
    Repository-->>GradingService: list of essay AttemptAnswers
    GradingService-->>API: list
    API-->>Instructor: 200 { questions, answers }

    Instructor->>API: PUT /grade/5 { score: 4, feedback: "..." }
    API->>GradingService: GradeEssay(attemptId, questionId, request)
    GradingService->>Repository: Update AttemptAnswer score
    GradingService->>Repository: Recalculate total score
    GradingService-->>API: 200
    API-->>Instructor: Response
```

---

## 22. So do trang thai

### 22.1 Trang thai Course

```
      +-----------+
      |   Draft   |  (0)
      +-----+-----+
            |
    Instructor gui duyet
            |
            v
      +-----------+
  +-->|  Review   |  (1)
  |   +-----+-----+
  |         |
  |    Admin duyet    Admin tu choi
  |         |               |
  |         v               v
  |   +-----------+   +-----------+
  |   | Published |   |   Draft   |
  |   +-----+-----+   +-----------+
  |         |
  |   Het han/Unpublish
  |         |
  |         v
  |   +-----------+
  +---| Archived  |  (3)
      +-----+-----+
            |
      Admin xoa mem
            |
            v
      +-----------+
      |  Deleted  |  (GeneralStatus = -1)
      +-----------+
```

### 22.2 Trang thai Exam Attempt

```
     +------------+
     | InProgress |  (0 - dang thi)
     +-----+------+
           |
   Hoc vien nop bai / Het gio
           |
           v
     +------------+
     | Submitted  |  (1 - da nop, cho cham)
     +-----+------+
           |
   Da cham het Essay (hoac khong co Essay)
           |
           v
     +------------+
     |  Graded    |  (2 - da co diem)
     +------------+
```

### 22.3 Trang thai Voucher

```
     +------------+
     |   Active   |  (dang ap dung duoc)
     +-----+------+
           |
     Het han / Het luot
           |
           v
     +------------+
     | Expired    |  (het han)
     +------------+
```

---

## 23. Thiet ke thu muc

### 23.1 Presentation.Services

```
Presentation.Services/
+-- Interfaces/
|   +-- ICourseService.cs
|   +-- ISectionService.cs
|   +-- ILessonService.cs
|   +-- IQuestionService.cs
|   +-- IExamService.cs
|   +-- IAttemptService.cs
|   +-- IGradingService.cs
|   +-- IEnrollmentService.cs
|   +-- IVoucherService.cs
|   +-- IStatisticService.cs
|   +-- ISupabaseService.cs (existing)
+-- Services/
|   +-- CourseService.cs
|   +-- SectionService.cs
|   +-- LessonService.cs
|   +-- QuestionService.cs
|   +-- ExamService.cs
|   +-- AttemptService.cs
|   +-- GradingService.cs
|   +-- EnrollmentService.cs
|   +-- VoucherService.cs
|   +-- StatisticService.cs
|   +-- SupabaseService.cs (existing)
+-- DTOs/
|   +-- Course/
|   |   +-- CreateCourseRequest.cs
|   |   +-- UpdateCourseRequest.cs
|   |   +-- CourseResponse.cs
|   |   +-- CourseDetailResponse.cs
|   |   +-- CourseListResponse.cs
|   |   +-- ChangeCourseStatusRequest.cs
|   +-- Section/
|   |   +-- CreateSectionRequest.cs
|   |   +-- UpdateSectionRequest.cs
|   |   +-- SectionResponse.cs
|   |   +-- ReorderRequest.cs
|   +-- Lesson/
|   |   +-- CreateLessonRequest.cs
|   |   +-- UpdateLessonRequest.cs
|   |   +-- LessonResponse.cs
|   |   +-- LessonContentResponse.cs
|   +-- Question/
|   |   +-- CreateQuestionRequest.cs
|   |   +-- UpdateQuestionRequest.cs
|   |   +-- QuestionResponse.cs
|   |   +-- QuestionOptionDto.cs
|   |   +-- ImportQuestionResult.cs
|   +-- Exam/
|   |   +-- CreateExamRequest.cs
|   |   +-- UpdateExamRequest.cs
|   |   +-- ExamResponse.cs
|   |   +-- ExamDetailResponse.cs
|   |   +-- AddQuestionToExamRequest.cs
|   +-- Attempt/
|   |   +-- StartAttemptResponse.cs
|   |   +-- SubmitAttemptRequest.cs
|   |   +-- AttemptResponse.cs
|   |   +-- SaveAttemptRequest.cs
|   +-- Grading/
|   |   +-- GradeEssayRequest.cs
|   |   +-- UngradedQuestionResponse.cs
|   +-- Enrollment/
|   |   +-- CreateEnrollmentRequest.cs
|   |   +-- EnrollmentResponse.cs
|   |   +-- CourseProgressResponse.cs
|   +-- Voucher/
|   |   +-- CreateVoucherRequest.cs
|   |   +-- VoucherResponse.cs
|   |   +-- ApplyVoucherRequest.cs
|   +-- Statistics/
|       +-- InstructorDashboardResponse.cs
|       +-- CourseStatisticsResponse.cs
|       +-- AdminOverviewResponse.cs
|       +-- StudentProgressResponse.cs
+-- Validators/
|   +-- Course/
|   |   +-- CreateCourseRequestValidator.cs
|   |   +-- UpdateCourseRequestValidator.cs
|   |   +-- ChangeCourseStatusRequestValidator.cs
|   +-- Section/
|   |   +-- CreateSectionRequestValidator.cs
|   |   +-- ReorderRequestValidator.cs
|   +-- Lesson/
|   |   +-- CreateLessonRequestValidator.cs
|   +-- Question/
|   |   +-- CreateQuestionRequestValidator.cs
|   +-- Exam/
|   |   +-- CreateExamRequestValidator.cs
|   +-- Attempt/
|   |   +-- SubmitAttemptRequestValidator.cs
|   +-- Grading/
|   |   +-- GradeEssayRequestValidator.cs
|   +-- Enrollment/
|       +-- CreateEnrollmentRequestValidator.cs
+-- Mappings/
    +-- CourseProfile.cs
    +-- QuestionProfile.cs
    +-- ExamProfile.cs
    +-- EnrollmentProfile.cs
```

### 23.2 Presentation.Repository

```
Presentation.Repository/
+-- Interfaces/
|   +-- ICourseRepository.cs
|   +-- ISectionRepository.cs
|   +-- ILessonRepository.cs
|   +-- IQuestionRepository.cs
|   +-- IExamRepository.cs
|   +-- IAttemptRepository.cs
|   +-- IEnrollmentRepository.cs
|   +-- IVoucherRepository.cs
|   +-- IStatisticRepository.cs
+-- Repositories/
    +-- CourseRepository.cs
    +-- SectionRepository.cs
    +-- LessonRepository.cs
    +-- QuestionRepository.cs
    +-- ExamRepository.cs
    +-- AttemptRepository.cs
    +-- EnrollmentRepository.cs
    +-- VoucherRepository.cs
    +-- StatisticRepository.cs
```

### 23.3 Presentation.Context

```
Presentation.Context/
+-- CoreDBModelContext/
|   +-- ApplicationDbContext.cs (existing + add DbSets for course entities)
+-- EntityConfigurations/
|   +-- CourseConfiguration.cs
|   +-- CourseSectionConfiguration.cs
|   +-- LessonConfiguration.cs
|   +-- VideoConfiguration.cs
|   +-- ResourceConfiguration.cs
|   +-- ArticleConfiguration.cs
|   +-- QuestionConfiguration.cs
|   +-- QuestionOptionConfiguration.cs
|   +-- ExamConfiguration.cs
|   +-- ExamQuestionConfiguration.cs
|   +-- ExamAttemptConfiguration.cs
|   +-- AttemptQuestionConfiguration.cs
|   +-- AttemptAnswerConfiguration.cs
|   +-- EnrollmentConfiguration.cs
|   +-- VoucherConfiguration.cs
|   +-- UserVoucherConfiguration.cs
+-- Migrations/
```

### 23.4 Presentation.Models (them)

```
Presentation.Models/
+-- Entities/
|   +-- (existing: ApplicationUser, UserActionToken, BaseEntity)
|   +-- Course.cs
|   +-- CourseSection.cs
|   +-- Lesson.cs
|   +-- Video.cs
|   +-- Resource.cs
|   +-- Article.cs
|   +-- Question.cs
|   +-- QuestionOption.cs
|   +-- Exam.cs
|   +-- ExamQuestion.cs
|   +-- ExamAttempt.cs
|   +-- AttemptQuestion.cs
|   +-- AttemptAnswer.cs
|   +-- Enrollment.cs
|   +-- Voucher.cs
|   +-- UserVoucher.cs
+-- Enums/
|   +-- CourseStatus.cs
|   +-- LessonType.cs
|   +-- QuestionType.cs
|   +-- AttemptStatus.cs
|   +-- DiscountType.cs
+-- Models/
    +-- ResultModel.cs (existing)
    +-- PagedResult.cs
```

---

## 24. Thiet ke Entity

### 24.1 BaseEntity (existing)

```csharp
public abstract class BaseEntity : IBaseEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;
}
```

### 24.2 Course

```csharp
public class Course : BaseEntity
{
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }
    public decimal? PromotionPrice { get; set; }
    public string? ThumbnailUrl { get; set; }
    public int CourseTypeId { get; set; }
    public string CreatorId { get; set; }
    public int? TagId { get; set; }
    public int? SubjectCategoryId { get; set; }
    public bool? IsDefault { get; set; }
    public int? SortOrder { get; set; }
    public CourseStatus CourseStatus { get; set; } = CourseStatus.Draft;
    public DateTime? UpdatedAt { get; set; }

    // Navigation
    public ApplicationUser Creator { get; set; }
    public ICollection<CourseSection> Sections { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; }
    public ICollection<Exam> Exams { get; set; }
}
```

### 24.3 CourseSection

```csharp
public class CourseSection
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; }
    public int Order { get; set; }
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;

    // Navigation
    public Course Course { get; set; }
    public ICollection<Lesson> Lessons { get; set; }
}
```

### 24.4 Lesson

```csharp
public class Lesson
{
    public int Id { get; set; }
    public int SectionId { get; set; }
    public string Title { get; set; }
    public int Order { get; set; }
    public LessonType Type { get; set; }
    public int? Duration { get; set; }
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;

    // Navigation
    public CourseSection Section { get; set; }
    public Video? Video { get; set; }
    public Resource? Resource { get; set; }
    public Article? Article { get; set; }
}
```

### 24.5 Video

```csharp
public class Video
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string? Title { get; set; }
    public string? Url { get; set; }
    public string? YoutubeEmbed { get; set; }
    public bool? HasStorage { get; set; }
    public int? DurationSeconds { get; set; }

    // Navigation
    public Lesson Lesson { get; set; }
}
```

### 24.6 Resource

```csharp
public class Resource
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string? Title { get; set; }
    public string Url { get; set; }
    public int? DocumentTypeId { get; set; }
    public long? FileSize { get; set; }

    // Navigation
    public Lesson Lesson { get; set; }
}
```

### 24.7 Article

```csharp
public class Article
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string Content { get; set; }

    // Navigation
    public Lesson Lesson { get; set; }
}
```

### 24.8 Enrollment

```csharp
public class Enrollment
{
    public string UserId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrolledAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal Progress { get; set; }
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;

    // Navigation
    public ApplicationUser User { get; set; }
    public Course Course { get; set; }
}
```

### 24.9 Exam

```csharp
public class Exam
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string CreatorId { get; set; }
    public int? CourseId { get; set; }
    public int DurationMinutes { get; set; }
    public decimal TotalPoints { get; set; }
    public decimal? PassingScore { get; set; }
    public bool ShuffleQuestions { get; set; } = true;
    public bool ShuffleOptions { get; set; } = true;
    public int MaxAttempts { get; set; }
    public bool ShowResult { get; set; } = true;
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;

    // Navigation
    public ApplicationUser Creator { get; set; }
    public Course? Course { get; set; }
    public ICollection<ExamQuestion> ExamQuestions { get; set; }
    public ICollection<ExamAttempt> Attempts { get; set; }
}
```

### 24.10 Question

```csharp
public class Question
{
    public int Id { get; set; }
    public string Content { get; set; }
    public string CreatorId { get; set; }
    public decimal Point { get; set; }
    public QuestionType QuestionType { get; set; }
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;

    // Navigation
    public ApplicationUser Creator { get; set; }
    public ICollection<QuestionOption> Options { get; set; }
    public ICollection<ExamQuestion> ExamQuestions { get; set; }
}
```

### 24.11 QuestionOption

```csharp
public class QuestionOption
{
    public int Id { get; set; }
    public int QuestionId { get; set; }
    public string Content { get; set; }
    public bool IsCorrect { get; set; }
    public int SortOrder { get; set; }

    // Navigation
    public Question Question { get; set; }
}
```

### 24.12 ExamQuestion

```csharp
public class ExamQuestion
{
    public int ExamId { get; set; }
    public int QuestionId { get; set; }
    public decimal? Point { get; set; }
    public int SortOrder { get; set; }

    // Navigation
    public Exam Exam { get; set; }
    public Question Question { get; set; }
}
```

### 24.13 ExamAttempt

```csharp
public class ExamAttempt
{
    public int Id { get; set; }
    public int ExamId { get; set; }
    public string UserId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime? SubmitAt { get; set; }
    public decimal? Score { get; set; }
    public int? TotalCorrect { get; set; }
    public int? TotalQuestions { get; set; }
    public AttemptStatus Status { get; set; } = AttemptStatus.InProgress;

    // Navigation
    public Exam Exam { get; set; }
    public ApplicationUser User { get; set; }
    public ICollection<AttemptQuestion> AttemptQuestions { get; set; }
    public ICollection<AttemptAnswer> AttemptAnswers { get; set; }
}
```

### 24.14 AttemptQuestion

```csharp
public class AttemptQuestion
{
    public int Id { get; set; }
    public int AttemptId { get; set; }
    public int QuestionId { get; set; }
    public int Order { get; set; }

    // Navigation
    public ExamAttempt Attempt { get; set; }
    public Question Question { get; set; }
}
```

### 24.15 AttemptAnswer

```csharp
public class AttemptAnswer
{
    public int Id { get; set; }
    public int AttemptId { get; set; }
    public int QuestionId { get; set; }
    public int? SelectedOptionId { get; set; }
    public string? EssayAnswer { get; set; }
    public decimal? Score { get; set; }
    public string? Feedback { get; set; }

    // Navigation
    public ExamAttempt Attempt { get; set; }
    public Question Question { get; set; }
    public QuestionOption? SelectedOption { get; set; }
}
```

### 24.16 Voucher

```csharp
public class Voucher
{
    public int Id { get; set; }
    public int VoucherTypeId { get; set; }
    public string Code { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public DiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public string? Condition { get; set; }
    public int MaxUsage { get; set; }
    public int CurrentUsage { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;

    // Navigation
    public ICollection<UserVoucher> UserVouchers { get; set; }
}
```

### 24.17 UserVoucher

```csharp
public class UserVoucher
{
    public string UserId { get; set; }
    public int VoucherId { get; set; }
    public DateTime? ExpireAt { get; set; }
    public bool IsUsed { get; set; }
    public DateTime? UsedAt { get; set; }
    public string? OrderId { get; set; }
    public DateTime CreatedAt { get; set; }

    // Navigation
    public ApplicationUser User { get; set; }
    public Voucher Voucher { get; set; }
}
```

### 24.18 Enums

```csharp
public enum CourseStatus : int
{
    Draft = 0,
    Review = 1,
    Published = 2,
    Archived = 3
}

public enum LessonType : int
{
    Video = 0,
    Document = 1,
    Article = 2,
    Quiz = 3
}

public enum QuestionType : int
{
    SingleChoice = 0,
    MultipleChoice = 1,
    TrueFalse = 2,
    Essay = 3
}

public enum AttemptStatus : int
{
    InProgress = 0,
    Submitted = 1,
    Graded = 2
}

public enum DiscountType : int
{
    Percentage = 0,
    Fixed = 1
}
```

---

## 25. Thiet ke DTO

### 25.1 Course DTOs

#### CreateCourseRequest

| Truong            | Kieu     | Bat buoc | Validation        |
| ----------------- | -------- | -------- | ----------------- |
| Title             | string   | Co       | 1-255 ky tu       |
| Code              | string   | Khong    | Toi da 50, unique |
| Description       | string   | Khong    | -                 |
| Price             | decimal  | Co       | >= 0              |
| PromotionPrice    | decimal? | Khong    | < Price           |
| CourseTypeId      | int      | Co       | Phai ton tai      |
| SubjectCategoryId | int?     | Khong    | Phai ton tai      |
| TagId             | int?     | Khong    | Phai ton tai      |

#### CourseResponse

| Truong         | Kieu     | Mo ta          |
| -------------- | -------- | -------------- |
| Id             | int      | Ma khoa hoc    |
| Title          | string   | Tieu de        |
| Code           | string   | Ma             |
| Price          | decimal  | Gia            |
| PromotionPrice | decimal? | Gia khuyen mai |
| CourseTypeId   | int      | Loai           |
| CourseType     | string   | Ten loai       |
| CourseStatus   | string   | Trang thai     |
| CreatorId      | string   | Nguoi tao      |
| ThumbnailUrl   | string?  | URL thumbnail  |
| TotalSections  | int      | So section     |
| TotalLessons   | int      | So lesson      |
| CreatedAt      | DateTime | Ngay tao       |

### 25.2 Question DTOs

#### CreateQuestionRequest

| Truong       | Kieu                    | Bat buoc               | Validation       |
| ------------ | ----------------------- | ---------------------- | ---------------- |
| Content      | string                  | Co                     | Khong duoc trong |
| QuestionType | int                     | Co                     | 0-3              |
| Point        | decimal                 | Co                     | > 0              |
| Options      | List<QuestionOptionDto> | Phu thuoc QuestionType | Theo loai        |

#### QuestionOptionDto

| Truong    | Kieu   | Bat buoc |
| --------- | ------ | -------- |
| Content   | string | Co       |
| IsCorrect | bool   | Co       |
| SortOrder | int    | Co       |

### 25.3 Exam DTOs

#### CreateExamRequest

| Truong           | Kieu     | Bat buoc | Validation      |
| ---------------- | -------- | -------- | --------------- |
| Title            | string   | Co       | 1-255           |
| CourseId         | int?     | Khong    | -               |
| DurationMinutes  | int      | Co       | 1-480           |
| PassingScore     | decimal? | Khong    | 0 - TotalPoints |
| ShuffleQuestions | bool     | Khong    | Mac dinh true   |
| ShuffleOptions   | bool     | Khong    | Mac dinh true   |
| MaxAttempts      | int      | Khong    | >= 0            |
| ShowResult       | bool     | Khong    | Mac dinh true   |

### 25.4 Attempt DTOs

#### StartAttemptResponse

| Truong          | Kieu                     | Mo ta                                     |
| --------------- | ------------------------ | ----------------------------------------- |
| AttemptId       | int                      | Ma bai lam                                |
| StartAt         | DateTime                 | Thoi diem bat dau                         |
| DurationMinutes | int                      | Thoi gian lam bai                         |
| EndAt           | DateTime                 | Thoi diem ket thuc (= StartAt + Duration) |
| Questions       | List<AttemptQuestionDto> | Cau hoi da xao tron (khong co dap an)     |

#### AttemptQuestionDto

| Truong            | Kieu                   | Mo ta                                    |
| ----------------- | ---------------------- | ---------------------------------------- |
| AttemptQuestionId | int                    | Ma AttemptQuestion                       |
| QuestionId        | int                    | Ma cau hoi                               |
| Content           | string                 | Noi dung                                 |
| QuestionType      | int                    | Loai cau hoi                             |
| Options           | List<AttemptOptionDto> | Dap an (da xao tron, khong co IsCorrect) |

#### SubmitAttemptRequest

| Truong  | Kieu            | Mo ta                 |
| ------- | --------------- | --------------------- |
| Answers | List<AnswerDto> | Danh sach cau tra loi |

#### AnswerDto

| Truong            | Kieu    | Mo ta                           |
| ----------------- | ------- | ------------------------------- |
| AttemptQuestionId | int     | Ma AttemptQuestion              |
| SelectedOptionId  | int?    | Option da chon (null neu Essay) |
| EssayAnswer       | string? | Cau tra loi tu luan             |

---

## 26. Thiet ke Service

### 26.1 ICourseService

```csharp
public interface ICourseService
{
    Task<PagedResult<CourseListResponse>> GetPagedAsync(CourseFilterRequest filter);
    Task<CourseDetailResponse> GetByIdAsync(int id);
    Task<CourseResponse> CreateAsync(CreateCourseRequest request, string userId);
    Task<CourseResponse> UpdateAsync(int id, UpdateCourseRequest request, string userId);
    Task DeleteAsync(int id, string userId);
    Task ChangeStatusAsync(int id, ChangeCourseStatusRequest request, string userId);
    Task<string> UploadThumbnailAsync(int id, IFormFile file, string userId);
}
```

### 26.2 ISectionService

```csharp
public interface ISectionService
{
    Task<List<SectionResponse>> GetByCourseIdAsync(int courseId, string userId);
    Task<SectionResponse> CreateAsync(int courseId, CreateSectionRequest request, string userId);
    Task<SectionResponse> UpdateAsync(int courseId, int id, UpdateSectionRequest request, string userId);
    Task DeleteAsync(int courseId, int id, string userId);
    Task ReorderAsync(int courseId, ReorderRequest request, string userId);
}
```

### 26.3 ILessonService

```csharp
public interface ILessonService
{
    Task<List<LessonResponse>> GetBySectionIdAsync(int sectionId, string userId);
    Task<LessonResponse> CreateAsync(int sectionId, CreateLessonRequest request, string userId);
    Task<LessonResponse> UpdateAsync(int sectionId, int id, UpdateLessonRequest request, string userId);
    Task DeleteAsync(int sectionId, int id, string userId);
    Task ReorderAsync(int sectionId, ReorderRequest request, string userId);
    Task<LessonContentResponse> GetContentAsync(int lessonId, string userId);
}
```

### 26.4 IQuestionService

```csharp
public interface IQuestionService
{
    Task<PagedResult<QuestionResponse>> GetPagedAsync(QuestionFilterRequest filter, string userId);
    Task<QuestionResponse> GetByIdAsync(int id, string userId);
    Task<QuestionResponse> CreateAsync(CreateQuestionRequest request, string userId);
    Task<QuestionResponse> UpdateAsync(int id, UpdateQuestionRequest request, string userId);
    Task DeleteAsync(int id, string userId);
    Task<ImportQuestionResult> ImportAsync(IFormFile file, string userId);
    Task<byte[]> ExportAsync(QuestionExportRequest request, string userId);
}
```

### 26.5 IExamService

```csharp
public interface IExamService
{
    Task<List<ExamResponse>> GetByCourseIdAsync(int courseId, string userId);
    Task<ExamDetailResponse> GetByIdAsync(int id, string userId);
    Task<ExamResponse> CreateAsync(CreateExamRequest request, string userId);
    Task<ExamResponse> UpdateAsync(int id, UpdateExamRequest request, string userId);
    Task DeleteAsync(int id, string userId);
    Task AddQuestionAsync(int examId, AddQuestionToExamRequest request, string userId);
    Task RemoveQuestionAsync(int examId, int questionId, string userId);
}
```

### 26.6 IAttemptService

```csharp
public interface IAttemptService
{
    Task<StartAttemptResponse> StartAsync(int examId, string userId);
    Task<AttemptResultResponse> SubmitAsync(int examId, int attemptId, SubmitAttemptRequest request, string userId);
    Task SaveAsync(int examId, int attemptId, SaveAttemptRequest request, string userId);
    Task<AttemptResponse> GetByIdAsync(int attemptId, string userId);
    Task<List<AttemptResponse>> GetByExamAsync(int examId, string userId);
}
```

### 26.7 IGradingService

```csharp
public interface IGradingService
{
    Task<List<UngradedQuestionResponse>> GetUngradedQuestionsAsync(int examId, int attemptId, string userId);
    Task GradeEssayAsync(int examId, int attemptId, int questionId, GradeEssayRequest request, string userId);
    Task<GradingSummaryResponse> GetGradingSummaryAsync(int examId, int attemptId, string userId);
}
```

### 26.8 IEnrollmentService

```csharp
public interface IEnrollmentService
{
    Task<EnrollmentResponse> EnrollAsync(int courseId, string userId);
    Task UnenrollAsync(int courseId, string userId);
    Task<List<EnrollmentResponse>> GetMyEnrollmentsAsync(string userId);
    Task<List<EnrollmentResponse>> GetCourseStudentsAsync(int courseId, string userId);
    Task<CourseProgressResponse> GetProgressAsync(int courseId, string userId);
}
```

---

## 27. Thiet ke Repository

Cac repository ke thua `IRepository<T>` (generic) co san. Can bo sung cac method dac thu:

### 27.1 ICourseRepository

```csharp
public interface ICourseRepository : IRepository<Course>
{
    Task<PagedResult<Course>> GetPagedAsync(CourseFilterRequest filter);
    Task<Course> GetWithSectionsAsync(int id);
    Task<bool> HasEnrollmentsAsync(int courseId);
    Task<int> GetEnrollmentCountAsync(int courseId);
}
```

### 27.2 IQuestionRepository

```csharp
public interface IQuestionRepository : IRepository<Question>
{
    Task<Question> GetWithOptionsAsync(int id);
    Task<bool> IsReferencedInExamAsync(int questionId);
    Task<List<Question>> GetByExamIdAsync(int examId);
}
```

### 27.3 IAttemptRepository

```csharp
public interface IAttemptRepository : IRepository<ExamAttempt>
{
    Task<ExamAttempt> GetWithAnswersAsync(int id);
    Task<int> CountByExamAndUserAsync(int examId, string userId);
    Task<bool> IsTimeExpiredAsync(int attemptId);
    Task<List<ExamAttempt>> GetByExamAsync(int examId);
}
```

---

## 28. Cau hinh

### 28.1 CourseManagement Configuration

```json
{
    "CourseManagement": {
        "MaxThumbnailSizeKb": 1024,
        "MaxVideoSizeMb": 500,
        "MaxDocumentSizeMb": 50,
        "AllowedImageTypes": [
            "image/jpeg",
            "image/png",
            "image/webp",
            "image/bmp"
        ],
        "AllowedVideoTypes": ["video/mp4"],
        "AllowedDocumentTypes": [
            "application/pdf",
            "application/vnd.openxmlformats-officedocument.presentationml.presentation"
        ],
        "DefaultPageSize": 20,
        "MaxPageSize": 100,
        "AutoSaveIntervalSeconds": 60,
        "MaxExamDurationMinutes": 480,
        "DefaultExamDurationMinutes": 60
    }
}
```

### 28.2 Cau hinh co san (appsettings.json)

| Section                        | Mo ta                                    |
| ------------------------------ | ---------------------------------------- |
| Jwt                            | JWT secret, issuer, audience, expiration |
| Supabase                       | Storage URL, key, bucket name            |
| ConnectionStrings:DbConnection | MySQL connection                         |
| CourseManagement               | Cau hinh rieng cho module                |

---

## 29. Best Practices & Luu y phat trien

### 29.1 Clean Architecture Rules

- Controller chi xu ly HTTP (khong business logic)
- Services chua tat ca quy tac nghiep vu
- Repository chi xu ly truy van du lieu
- DTOs tach biet voi Entities
- Interface cho tat ca dependencies

### 29.2 Code Conventions

- **Controller:** Tra ve `Ok`, `Created`, `BadRequest`, `NotFound`, `NoContent`
- **Entity:** Ke thua `BaseEntity` (soft-delete, audit)
- **DTO/VM:** Khi them field entity, cap nhat AutoMapper
- **Service/Repository:** Khi them moi, dat dung project va interface
- **Validation:** Dung FluentValidation cho request DTOs
- **Mapping:** Dung AutoMapper (`CreateMap<Entity, DTO>`)

### 29.3 Xu ly authorization

- Endpoint mac dinh `[Authorize]` (global filter)
- Endpoint public them `[AllowAnonymous]`
- Kiem tra quyen so huu trong Service (khong phai Controller)
- Admin luon duoc phep (Role = "Admin")

### 29.4 Xu ly loi tap trung

- `ApiExceptionFilterAttribute` global: bat ValidationException, NotFoundException, UnauthorizedAccessException
- Response luon theo chuan `ResultModel`
- Ma loi rieng (COURSE*\*, QUESTION*_, EXAM\__) de FE de mapping

### 29.5 Localization

- Tat ca thong bao nguoi dung dung `IStringLocalizer<T>`
- Ma loi khong phu thuoc vao ngon ngu (vd: `COURSE_NOT_FOUND`)
- File Resource cho Controller va Service message

### 29.6 Performance

- Su dung `AsNoTracking()` cho cac query chi doc (GET list)
- Phan trang cho danh sach (khong `ToList()` khong gioi han)
- INDEX cho cac cot thuong xuyen filter (CourseId, CreatorId, Status, ...)
- Su dung `Include` / `ThenInclude` co chon loc, tranh N+1

### 29.7 Bao mat

- Kiem tra `CreatorId` truoc khi cho phep sua/xoa (resource-based auth)
- Khong expose IsCorrect trong API attempt questions
- Kiem tra `CourseStatus == Published` truoc khi cho phep ghi danh
- Gioi han kich thuoc file upload
- Validate file MIME type phia Server

### 29.8 Testing Strategy

| Loai kiem thu     | Pham vi                           | Framework                     |
| ----------------- | --------------------------------- | ----------------------------- |
| Unit tests        | Services, Validators, Helpers     | xUnit + Moq                   |
| Integration tests | Repository + EF Core voi DB test  | xUnit + Testcontainers        |
| API tests         | Toan bo vong doi Request/Response | xUnit + WebApplicationFactory |

### 29.9 Luu y khi phat trien

- Module o giai doan **scaffolding** — can tao migration cho tat ca entity moi
- Database dung chung `lxctpfwi_edumy_master` — tranh conflict ten bang voi module khac
- Cac bang `CAT_*` da ton tai trong DB — chi doc, khong ghi
- Identity (`AspNetUsers`) da ton tai — chi doc, khong ghi
- Khi tao migration, chay `dotnet ef migrations add <TenMigration> --project Presentation.Context --startup-project Presentation.CourseManagement.API`

---

> **Ket thuc tai lieu**
