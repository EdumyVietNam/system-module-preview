# Thiet ke Module Authentication

> **Phien ban:** 2.0.0  
> **Trang thai:** Ban nhap  
> **Cap nhat lan cuoi:** 2026-07-02  
> **Nguoi phu trach:** Doi kien truc  
> **Thay doi:** Tai cau truc toan bo theo Identity + Stateless JWT

---

## Muc luc

1. [Quan ly tai lieu](#1-quan-ly-tai-lieu)
2. [Gioi thieu](#2-gioi-thieu)
3. [Cong nghe su dung](#3-cong-nghe-su-dung)
4. [Tong quan kien truc](#4-tong-quan-kien-truc)
5. [Co che Authentication](#5-co-che-authentication)
6. [Thiet ke Access Token](#6-thiet-ke-access-token)
7. [Thiet ke Refresh Token](#7-thiet-ke-refresh-token)
8. [Dang nhap Google OAuth](#8-dang-nhap-google-oauth)
9. [Roles & Authorization](#9-roles--authorization)
10. [Thiet ke Database](#10-thiet-ke-database)
11. [Thiet ke API](#11-thiet-ke-api)
12. [Quy tac Validation](#12-quy-tac-validation)
13. [Ma loi](#13-ma-loi)
14. [Bao mat](#14-bao-mat)
15. [Luong gui Email](#15-luong-gui-email)
16. [So do trang thai](#16-so-do-trang-thai)
17. [So do Sequence](#17-so-do-sequence)
18. [Thiet ke thu muc](#18-thiet-ke-thu-muc)
19. [Thiet ke DTO](#19-thiet-ke-dto)
20. [Thiet ke Entity](#20-thiet-ke-entity)
21. [Thiet ke Service](#21-thiet-ke-service)
22. [Thiet ke Repository](#22-thiet-ke-repository)
23. [Cau hinh](#23-cau-hinh)
24. [Best Practices](#24-best-practices)

---

## 1. Quan ly tai lieu

### 1.1 Lich su chinh sua

| Phien ban | Ngay       | Tac gia       | Thay doi                                                                    |
| --------- | ---------- | ------------- | --------------------------------------------------------------------------- |
| 1.0.0     | 2026-07-02 | Doi kien truc | Ban nhap dau tien                                                           |
| 2.0.0     | 2026-07-02 | Doi kien truc | Tai cau truc: Identity + Stateless JWT, loai bo Session/Rotation/Revocation |

### 1.2 Nguoi danh gia

| Vai tro                | Ten |
| ---------------------- | --- |
| Solution Architect     | TBD |
| Lead Backend Engineer  | TBD |
| Lead Frontend Engineer | TBD |
| QA Lead                | TBD |
| DevOps Lead            | TBD |
| Security Officer       | TBD |

### 1.3 Tai lieu tham khao

| Tham chieu                       | Mo ta                                                                          |
| -------------------------------- | ------------------------------------------------------------------------------ |
| OWASP Authentication Cheat Sheet | https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html |
| RFC 7519 - JSON Web Token        | https://datatracker.ietf.org/doc/html/rfc7519                                  |
| Google OAuth 2.0                 | https://developers.google.com/identity/protocols/oauth2                        |
| Cau truc thu muc du an           | `docs/rules/FolderStructure.md`                                                |
| Chuan Code du an                 | `docs/rules/CodingStandards.md`                                                |
| Chuan DTO du an                  | `docs/rules/DtoStandards.md`                                                   |
| Chuan Entity du an               | `docs/rules/EntityStandards.md`                                                |
| API Response du an               | `docs/rules/ApiResponse.md`                                                    |
| Exception Handling du an         | `docs/rules/ExceptionHandling.md`                                              |
| Middleware du an                 | `docs/rules/Middleware.md`                                                     |
| Mapping du an                    | `docs/rules/Mapping.md`                                                        |
| Localization du an               | `docs/rules/Localization.md`                                                   |
| Validation du an                 | `docs/rules/Validation.md`                                                     |
| Security du an                   | `docs/rules/Security.md`                                                       |
| Database du an                   | `docs/rules/Database.md`                                                       |
| Architecture du an               | `docs/rules/Architecture.md`                                                   |

---

## 2. Gioi thieu

### 2.1 Muc dich

Module Authentication cung cap he thong authentication va authorization cho nen tang Edumy su dung ASP.NET Core Identity va JWT (JSON Web Token) stateless. Module nay quan ly danh tinh nguoi dung, authentication dua tren token bao mat, tich hop Google OAuth, va cac tinh nang bao mat tai khoan.

### 2.2 Pham vi

Tai lieu nay bao gom thiet kef ky thuat day du cua Module Authentication, bao gom:

- Authentication dua tren JWT (Access Token + Refresh Token)
- ASP.NET Core Identity quan ly nguoi dung, Role, va password hashing
- Dang ky nguoi dung va xac thuc email
- Dang nhap voi kiem tra thong tin dang nhap va account lockout (Identity)
- Tich hop Google OAuth 2.0
- Quan ly mat khau (quen mat khau, dat lai, doi mat khau)
- Authorization dua tren Role (Identity)
- Thiet ke API Endpoint voi Request/Response contracts
- Schema Database (Identity tables + mo rong)
- Quy tac Validation va ma loi nghiep vu

### 2.3 Ngoai pham vi

- Nha cung cap danh tinh ben thu ba ngoai Google (Facebook, Apple, v.v.)
- Xac thuc da yeu to (MFA) - cai thien trong tuong lai
- OAuth 2.0 authorization code flow cho ung dung ben thu ba
- OpenID Connect discovery endpoints
- Quan ly ho so nguoi dung ngoai pham vi authentication

### 2.4 Muc tieu thiet ke

| Muc tieu        | Mo ta                                                                            |
| --------------- | -------------------------------------------------------------------------------- |
| Security        | Tuan thu OWASP guidelines, JWT best practices, va ASP.NET Core Identity security |
| Scalability     | Stateless hoan toan, khong luu trang thai token phia Server                      |
| Maintainability | Clean Architecture, nguyen tac SOLID, Identity giam thieu code boilerplate       |
| Localization    | Ho tro day du tieng Viet va tieng Anh cho moi thong bao authentication           |
| Simplicity      | It Entity, it bang, it Service, it Repository - de bao tri va mo rong            |
| Extensibility   | De dang them nha cung cap OAuth, Policy, va phuong thuc authentication moi       |

---

## 3. Cong nghe su dung

### 3.1 Runtime & Framework

| Thanh phan | Cong nghe    | Phien ban        |
| ---------- | ------------ | ---------------- |
| Runtime    | .NET         | 8.0              |
| Framework  | ASP.NET Core | 8.0              |
| Ngon ngu   | C#           | 12.0             |
| Database   | MySQL        | 8.0+             |
| ORM        | EF Core      | Qua Pomelo 9.0.0 |

### 3.2 NuGet Packages

| Package                                           | Phien ban | Muc dich                          |
| ------------------------------------------------- | --------- | --------------------------------- |
| AutoMapper                                        | 16.1.1    | Object mapping                    |
| Autofac                                           | 8.3.0     | DI container                      |
| Autofac.Extensions.DependencyInjection            | 10.0.0    | Tich hop Autofac                  |
| FluentValidation.AspNetCore                       | 11.3.1    | Request validation                |
| Microsoft.AspNetCore.Authentication.JwtBearer     | 8.0.x     | JWT authentication                |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.x     | ASP.NET Core Identity voi EF Core |
| Microsoft.AspNetCore.Localization                 | 2.3.11    | Request localization              |
| Microsoft.Extensions.Localization                 | 10.0.9    | String localization               |
| Pomelo.EntityFrameworkCore.MySql                  | 9.0.0     | MySQL EF Core provider            |
| Serilog.AspNetCore                                | 10.0.0    | Structured logging                |
| Serilog.Sinks.Console                             | 6.1.1     | Console logging                   |
| Serilog.Sinks.File                                | 7.0.0     | File logging                      |
| Swashbuckle.AspNetCore                            | 6.6.2     | Swagger/OpenAPI                   |
| System.IdentityModel.Tokens.Jwt                   | 7.x       | JWT token handling                |

### 3.3 Cong cu phat trien

| Cong cu              | Muc dich                                   |
| -------------------- | ------------------------------------------ |
| Swagger / Swagger UI | Tai lieu API va kiem thu                   |
| Serilog              | Structured logging ra console va file      |
| FluentValidation     | Request validation voi ho tro localization |
| AutoMapper           | Entity-to-DTO mapping                      |
| Autofac              | Dependency injection voi assembly scanning |

---

## 4. Tong quan kien truc

### 4.1 Cac lop Clean Architecture

```
Presentation.Authentication.API
(Controllers, Program.cs, Resources, Middleware Pipeline)

Presentation.Extensions
(Autofac Modules, AutoMapper Profiles, Middlewares, Exceptions)

Presentation.Services
(Service Interfaces & Implementations, Business Logic, DTOs)

Presentation.Repository
(Repository Interfaces & Implementations, Unit of Work)

Presentation.Context
(EF Core DbContext, Entity Configurations, Migrations)

Presentation.Models
(Entities, Enums, Response Models)

Presentation.Common
(Shared Helpers, Constants, Attributes)

CommonLibrary
(Standalone Shared Utilities)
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

### 4.3 Vi tri Module Authentication trong Project

```
Presentation.Authentication.API/Controllers/
    AuthController.cs

Presentation.Services/
    Interfaces/
        IAuthenticationService.cs
        IUserService.cs
        IEmailService.cs
    Services/
        AuthenticationService.cs
        UserService.cs
        EmailService.cs
    DTOs/
        Auth/ (RegisterRequest, LoginRequest, etc.)
        User/ (UserProfileResponse)
    Validators/
        Auth/ (RegisterRequestValidator, etc.)

Presentation.Repository/
    Interfaces/
        IEmailVerificationTokenRepository.cs
        IPasswordResetTokenRepository.cs
    Repositories/ (implementations)

Presentation.Context/
    CoreDBModelContext/ApplicationDbContext.cs
    EntityConfigurations/ (Fluent API configurations)
    Migrations/

Presentation.Models/
    Entities/ (ApplicationUser, EmailVerificationToken, PasswordResetToken)
    Enums/
    Models/ (ResultModel)
    Configurations/ (JwtConfiguration, etc.)
```

---

## 5. Co che Authentication

### 5.1 Tong quan

He thong su dung **ASP.NET Core Identity** quan ly nguoi dung (User), Role, va password hashing, ket hop **JWT (JSON Web Token)** cho authentication stateless.

| Token         | Loai             | Muc dich             | Luu tru                          |
| ------------- | ---------------- | -------------------- | -------------------------------- |
| Access Token  | JWT (co chu ky)  | Authorization API    | Client memory / HTTP-only cookie |
| Refresh Token | Chuoi ngau nhien | Cap Access Token moi | Client secure storage            |

**Nguyen tac stateless:**

- Server KHONG luu trang thai token
- Khong luu Refresh Token hash trong Database
- Khong rotation, khong revoke, khong blacklist
- Logout la hanh dong phia Client (xoa token)
- Khong co Session, khong device binding, khong IP binding

### 5.2 Tai sao dung chien luoc hai token

1. **Gioi han phoi nhiem**: Access Token co thoi gian song ngan (15 phut). Neu bi danh cap, cua so gay ton thuong la nho.
2. **Kha nang lam moi**: Refresh Token cho phep cap Access Token moi ma khong yeu cau nguoi dung dang nhap lai.
3. **Don gian**: Khong can luu trang thai phia Server, giam do phuc tap, tang kha nang mo rong.

### 5.3 Luong Authentication tong quan

```
Client                  API                    Identity
  |                      |                       |
  |  1. Login Request    |                       |
  |--------------------->|                       |
  |                      |  2. Validate via      |
  |                      |     Identity          |
  |                      |  3. Generate tokens   |
  |  4. Access + Refresh |                       |
  |<---------------------|                       |
  |                      |                       |
  |  5. API Request      |                       |
  |  (Bearer Access)     |                       |
  |--------------------->|                       |
  |                      |  6. Validate JWT      |
  |  7. Response         |                       |
  |<---------------------|                       |
  |                      |                       |
  |  8. Access Expired   |                       |
  |  9. Refresh Request  |                       |
  |--------------------->|                       |
  |                      |  10. Generate new     |
  |                      |      tokens           |
  |  11. New Tokens      |                       |
  |<---------------------|                       |
```

---

## 6. Thiet ke Access Token

### 6.1 Cau truc Token

Access Token la **JWT co chu ky** chua cac claims ve nguoi dung da duoc xac thuc.

| Thuoc tinh        | Gia tri                                                |
| ----------------- | ------------------------------------------------------ |
| Dinh dang         | JWT (JSON Web Token)                                   |
| Thuat toan ky     | HMAC-SHA256 (HS256)                                    |
| Issuer            | `Edumy.AuthenticationModule`                           |
| Audience          | `Edumy.API`                                            |
| Thoi gian het han | 15 phut (co the cau hinh)                              |
| Van chuyen        | HTTP Authorization header (Bearer scheme)              |
| Luu tru           | Client memory (khong phai localStorage/sessionStorage) |

### 6.2 JWT Claims

| Claim              | Loai   | Vi du                        | Mo ta                            |
| ------------------ | ------ | ---------------------------- | -------------------------------- |
| `sub` (subject)    | string | `usr_a1b2c3d4`               | ID duy nhat cua nguoi dung       |
| `iat` (issued at)  | number | `1700000000`                 | Thoi diem phat hanh token (Unix) |
| `exp` (expiration) | number | `1700000900`                 | Thoi diem token het han (Unix)   |
| `iss` (issuer)     | string | `Edumy.AuthenticationModule` | Nguoi phat hanh token            |
| `aud` (audience)   | string | `Edumy.API`                  | Doi tuong nhan token             |

### 6.3 Example Access Token (decoded)

**Header:**

```json
{
    "alg": "HS256",
    "typ": "JWT"
}
```

**Payload:**

```json
{
    "sub": "usr_a1b2c3d4",
    "iat": 1700000000,
    "exp": 1700000900,
    "iss": "Edumy.AuthenticationModule",
    "aud": "Edumy.API"
}
```

### 6.4 Ly do thiet ke Claim toi thieu

| Quyet dinh                 | Ly do                                                                             |
| -------------------------- | --------------------------------------------------------------------------------- |
| Chi chua `sub`             | Claims toi thieu giup giam kich thuoc token, tranh lo thong tin, de dang thay doi |
| Khong chua role/permission | Authorization tra cuu tu Identity tai thoi diem yeu cau, tranh claim cu           |
| Khong chua email/name      | Thong tin nguoi dung lay tu API Profile (GET /api/auth/get-profile)               |
| Khong chua session ID      | He thong stateless, khong co Session phia Server                                  |
| Khong co `jti`             | Khong can theo doi token ca nhan vi server khong luu token state                  |

### 6.5 Xac thuc Token

Tren moi Request da duoc xac thuc, API se kiem tra:

1. **Chu ky** - Token phai duoc ky bang secret key cua server
2. **Issuer** - Phai khop voi issuer da cau hinh
3. **Audience** - Phai khop voi audience da cau hinh
4. **Thoi gian het han** - Token khong duoc het han
5. **Thuat toan** - Chi chap nhan HS256; tu choi thuat toan `none`

---

## 7. Thiet ke Refresh Token

### 7.1 Nguyen tac thiet ke

| Nguyen tac        | Trien khai                                                         |
| ----------------- | ------------------------------------------------------------------ |
| Stateless         | Server KHONG luu Refresh Token duoi bat ky hinh thuc nao           |
| Khong hash        | Khong hash, khong luu trong Database, khong tracking               |
| Khong rotation    | Moi Refresh Token co gia tri doc lap, khong co vong doi rotation   |
| Khong revoke      | Server khong revoke Refresh Token                                  |
| Opaque            | Token la chuoi ngau nhien, khong phai JWT - khong boc lo thong tin |
| Thoi gian het han | Thoi gian song co the cau hinh (mac dinh 7 ngay)                   |

### 7.2 Sinh token

```csharp
var tokenBytes = RandomNumberGenerator.GetBytes(32);
var refreshToken = Convert.ToBase64String(tokenBytes)
    .Replace("+", "-")
    .Replace("/", "_")
    .Replace("=", "");
```

- 32 bytes (256 bits) du lieu ngau nhien
- Ma hoa URL-safe Base64
- Ket qua: Chuoi bat ky 43 ky tu

### 7.3 Su dung Refresh Token

1. Client gui Refresh Token den `/api/auth/refresh`
2. Server giai ma Access Token cu (da het han) de lay UserId
3. Server tao Access Token moi va Refresh Token moi
4. Tra token moi ve Client
5. **Khong interaction voi Database** - hoan toan stateless

**Luu y:** Refresh Token chi don gian la mot chuoi ngau nhien. Server khong xac thuc Refresh Token cu. Thoi gian song cua Refresh Token duoc quan ly boi Client. Neu Client mat Refresh Token, nguoi dung can dang nhap lai.

### 7.4 Chinh sach het han

| Tham so        | Mac dinh                            | Co the cau hinh |
| -------------- | ----------------------------------- | --------------- |
| Thoi gian song | 7 ngay                              | Co              |
| Co che         | Het han tinh tu thoi diem phat hanh | -               |

---

## 8. Dang nhap Google OAuth

### 8.1 Tong quan

Google OAuth 2.0 cho phep nguoi dung dang ky va dang nhap bang tai khoan Google cua ho. Luong nay su dung **Authorization Code grant type** voi PKCE (Proof Key for Code Exchange) cho public clients.

### 8.2 Complete Flow

```
Client                  API                    Google                Database
  |                      |                       |                     |
  |  1. Redirect to      |                       |                     |
  |     Google OAuth     |                       |                     |
  |-------------------------------------------->|                     |
  |                      |                       |                     |
  |  2. User consents    |                       |                     |
  |<--------------------------------------------|                     |
  |                      |                       |                     |
  |  3. Auth code        |                       |                     |
  |--------------------->|                       |                     |
  |                      |                       |                     |
  |                      |  4. Exchange code     |                     |
  |                      |     for tokens        |                     |
  |                      |---------------------->|                     |
  |                      |  5. ID token +        |                     |
  |                      |     access token      |                     |
  |                      |<----------------------|                     |
  |                      |                       |                     |
  |                      |  6. Validate ID token |                     |
  |                      |                       |                     |
  |                      |  7. Check Google keys |                     |
  |                      |---------------------->|                     |
  |                      |  8. Public keys       |                     |
  |                      |<----------------------|                     |
  |                      |                       |                     |
  |                      |  9. Extract claims    |                     |
  |                      |                       |                     |
  |                      | 10. Find or create    |                     |
  |                      |     user              |                     |
  |                      |------------------------------------------->|
  |                      |                       |                     |
  |                      | 11. Generate tokens   |                     |
  |                      |                       |                     |
  |  12. JWT tokens      |                       |                     |
  |<---------------------|                       |                     |
```

### 8.3 Luong Frontend

1. Nguoi dung nhan nut "Dang nhap voi Google"
2. Frontend khoi tao yeu cau authorization Google OAuth 2.0:
    - `client_id`: Google OAuth client ID
    - `redirect_uri`: URL callback cua Frontend
    - `response_type`: `code`
    - `scope`: `openid profile email`
    - `state`: Token bao ve CSRF (ngau nhien, duoc xac thuc khi callback)
    - `code_challenge`: PKCE S256 challenge (cho public clients)
3. Nguoi dung thay man hinh dong y cua Google
4. Nguoi dung cap quyen
5. Google chuyen huong den `redirect_uri` kem authorization code va state
6. Frontend xac thuc `state` khop voi gia tri da gui
7. Frontend gui authorization code ve backend (`POST /api/auth/google/login`)

### 8.4 Luong Backend

1. Nhan `{ code, redirectUri, codeVerifier, clientId }` tu Frontend
2. Doi authorization code lay tokens (goi server-to-server):
    - `POST https://oauth2.googleapis.com/token`
    - Tham so: `code`, `client_id`, `client_secret`, `redirect_uri`, `grant_type=authorization_code`
3. Nhan `id_token`, `access_token`, `refresh_token` tu Google
4. Xac thuc `id_token`:
    - Xac minh chu ky JWT bang public keys cua Google (duoc cache, xoay vong hang ngay)
    - Xac minh `iss` = `https://accounts.google.com` hoac `accounts.google.com`
    - Xac minh `aud` = Google client ID da cau hinh
    - Xac minh `exp` chua het han
    - Xac minh `iat` trong pham vi clock skew cho phep (5 phut)
5. Trich xuat claims tu `id_token`:
    - `sub`: Google account ID (duy nhat, khong thay doi)
    - `email`: Dia chi email da duoc xac thuc
    - `email_verified`: boolean
    - `name`: Ten hien thi day du
    - `picture`: URL anh dai dien
    - `locale`: So thich ngon ngu
6. Tra cuu nguoi dung theo Google `sub` (truong GoogleId trong ApplicationUser):
    - **Tim thay**: Cho dang nhap (tao JWT tokens)
    - **Khong tim thay**: Tra cuu theo email:
        - **Nguoi dung ton tai, chua lien ket Google**: Tra ve 409 Conflict (email collision)
        - **Khong co nguoi dung**: Tao nguoi dung moi qua Identity (UserManager) voi GoogleId, danh dau email da xac thuc
7. Tao Access va Refresh tokens (khong tao Session, khong Device Binding)
8. Tra JWT tokens ve Frontend

### 8.5 Xu ly xung dot Email

| Tinh huong                                                   | Hanh dong                                                                                   |
| ------------------------------------------------------------ | ------------------------------------------------------------------------------------------- |
| Email Google trung voi nguoi dung hien tai KHONG co GoogleId | Tra ve `AUTH_EMAIL_ALREADY_EXISTS` kem huong dan dang nhap bang mat khau va lien ket Google |
| Email Google trung voi nguoi dung hien tai CO cung GoogleId  | Cho dang nhap thanh cong                                                                    |
| Email Google trung voi nguoi dung hien tai CO GoogleId khac  | Tra ve `AUTH_GOOGLE_EMAIL_CONFLICT` - truong hop dac biet, can su can thiep ho tro          |

---

## 9. Roles & Authorization

### 9.1 Role Definitions (su dung IdentityRole)

He thong su dung **ASP.NET Core IdentityRole** de quan ly Role. Cac Role mac dinh:

| Role         | Mo ta                  | Trach nhiem                                                                                      |
| ------------ | ---------------------- | ------------------------------------------------------------------------------------------------ |
| `Admin`      | Quan tri he thong      | Toan quyen truy cap moi tinh nang, quan ly nguoi dung, cau hinh, nhat ky kiem toan               |
| `Maintainer` | Nguoi bao tri nen tang | Quan ly khoa hoc, danh muc, noi dung he thong; khong the quan ly nguoi dung hoac cai dat bao mat |
| `Instructor` | Nguoi tao noi dung     | Tao va quan ly khoa hoc cua minh, xem du lieu hoc vien cho khoa hoc cua minh                     |
| `User`       | Nguoi dung cuoi        | Truy cap khoa hoc da mua/ghi danh, quan ly ho so va cai dat ca nhan                              |

### 9.2 Chien luoc Authorization

| Chien luoc     | Trien khai                     | Su dung                                                                          |
| -------------- | ------------------------------ | -------------------------------------------------------------------------------- |
| Role-based     | `[Authorize(Roles = "Admin")]` | Kiem soat truy cap o muc cao                                                     |
| Policy-based   | `[Authorize(Policy = "...")]`  | Kiem tra Role ket hop                                                            |
| Resource-based | Custom authorization handlers  | Kiem soat truy cap o muc du lieu (vd: giang vien chi sua duoc khoa hoc cua minh) |

### 9.3 Ma tran Authorization Module Authentication

| Endpoint                           | Admin | Maintainer | Instructor | User | Anonymous |
| ---------------------------------- | ----- | ---------- | ---------- | ---- | --------- |
| POST /api/auth/register            | -     | -          | -          | -    | Yes       |
| POST /api/auth/login               | -     | -          | -          | -    | Yes       |
| POST /api/auth/google/login        | -     | -          | -          | -    | Yes       |
| POST /api/auth/refresh             | Yes   | Yes        | Yes        | Yes  | -         |
| POST /api/auth/logout              | Yes   | Yes        | Yes        | Yes  | -         |
| POST /api/auth/forgot-password     | -     | -          | -          | -    | Yes       |
| POST /api/auth/reset-password      | -     | -          | -          | -    | Yes       |
| POST /api/auth/change-password     | Yes   | Yes        | Yes        | Yes  | -         |
| GET /api/auth/get-profile          | Yes   | Yes        | Yes        | Yes  | -         |
| POST /api/auth/verify-email        | -     | -          | -          | -    | Yes       |
| POST /api/auth/resend-verification | -     | -          | -          | -    | Yes       |

### 9.4 Quy tac gan Role

- **Dang ky**: Nguoi dung moi luon duoc gan Role `User` qua Identity (UserManager.AddToRoleAsync)
- **Gan Admin**: Chi Admin hien tai moi co the gan Role
- **Nang cap Instructor**: Thong qua hanh dong cua Admin
- **Nang cap Maintainer**: Chi thong qua hanh dong cua Admin
- **Tu ha cap**: Khong duoc phep; nguoi dung khong the tu xoa Role cua minh

---

## 10. Thiet ke Database

### 10.1 Tong quan

He thong su dung **ASP.NET Core Identity** lam co so quan ly nguoi dung va Role. Cac bang Identity mac dinh duoc ke thua va mo rong thong qua `ApplicationUser`.

### 10.2 Cac bang Identity

| Bang               | Muc dich                                   | Ghi chu                                          |
| ------------------ | ------------------------------------------ | ------------------------------------------------ |
| `AspNetUsers`      | Tai khoan nguoi dung                       | Mo rong boi `ApplicationUser`                    |
| `AspNetRoles`      | Dinh nghia Role                            | Seed 4 Role: Admin, Maintainer, Instructor, User |
| `AspNetUserRoles`  | Anh xa User-Role (nhieu-nhieu)             | -                                                |
| `AspNetUserClaims` | Claims tuy chinh cho nguoi dung            | -                                                |
| `AspNetRoleClaims` | Claims tuy chinh cho Role                  | -                                                |
| `AspNetUserLogins` | Lien ket dang nhap ngoai (Google OAuth)    | -                                                |
| `AspNetUserTokens` | Luu tru token ngoai (Google refresh token) | -                                                |

### 10.3 ApplicationUser (AspNetUsers)

**Muc dich:** Mo rong IdentityUser voi cac truong ho so nguoi dung. Day la Entity nguoi dung duy nhat cua toan he thong.

| Column               | Type         | Nullable | Default | Constraints   | Mo ta                                     |
| -------------------- | ------------ | -------- | ------- | ------------- | ----------------------------------------- |
| Id                   | VARCHAR(767) | NO       | -       | PK (Identity) | User ID (GUID)                            |
| UserName             | VARCHAR(256) | YES      | -       | UNIQUE INDEX  | Ten dang nhap (mac dinh = Email)          |
| NormalizedUserName   | VARCHAR(256) | YES      | -       | UNIQUE INDEX  | UserName chuan hoa                        |
| Email                | VARCHAR(256) | NO       | -       | UNIQUE INDEX  | Dia chi email                             |
| NormalizedEmail      | VARCHAR(256) | NO       | -       | UNIQUE INDEX  | Email chuan hoa                           |
| EmailConfirmed       | TINYINT(1)   | NO       | 0       | -             | Trang thai xac thuc email                 |
| PasswordHash         | VARCHAR(500) | YES      | -       | -             | Password hash (Identity tu xu ly)         |
| PhoneNumber          | VARCHAR(20)  | YES      | -       | -             | So dien thoai                             |
| PhoneNumberConfirmed | TINYINT(1)   | NO       | 0       | -             | Trang thai xac thuc so dien thoai         |
| TwoFactorEnabled     | TINYINT(1)   | NO       | 0       | -             | Trang thai MFA (mo rong tuong lai)        |
| LockoutEnd           | DATETIME     | YES      | -       | -             | Thoi diem mo khoa (NULL = khong bi khoa)  |
| LockoutEnabled       | TINYINT(1)   | NO       | 1       | -             | Cho phep lockout                          |
| AccessFailedCount    | INT          | NO       | 0       | -             | So lan dang nhap that bai lien tiep       |
| ConcurrencyStamp     | VARCHAR(500) | YES      | -       | -             | Stamp chong xung dot                      |
| SecurityStamp        | VARCHAR(500) | NO       | -       | -             | Stamp bao mat (thay doi khi doi password) |

**Cac truong mo rong cua ApplicationUser:**

| Column      | Type          | Nullable | Default | Mo ta                              |
| ----------- | ------------- | -------- | ------- | ---------------------------------- |
| FullName    | NVARCHAR(255) | YES      | -       | Ho va ten day du                   |
| AvatarUrl   | VARCHAR(500)  | YES      | -       | URL anh dai dien                   |
| DateOfBirth | DATE          | YES      | -       | Ngay sinh                          |
| Gender      | TINYINT       | YES      | -       | 0=Khac, 1=Nam, 2=Nu                |
| Address     | NVARCHAR(500) | YES      | -       | Dia chi                            |
| GoogleId    | VARCHAR(255)  | YES      | -       | Google OAuth subject ID (duy nhat) |
| LastLoginAt | DATETIME      | YES      | -       | Thoi gian dang nhap lan cuoi       |
| LastLoginIp | VARCHAR(45)   | YES      | -       | IP lan dang nhap cuoi              |
| CreatedAt   | DATETIME      | NO       | NOW()   | Thoi diem tao tai khoan            |
| UpdatedAt   | DATETIME      | NO       | NOW()   | Thoi diem cap nhat cuoi            |
| IsDeleted   | TINYINT(1)    | NO       | 0       | Xoa mem                            |

**Indexes (Identity tu tao + bo sung):**

- UNIQUE `IX_AspNetUsers_GoogleId` (`GoogleId`)
- INDEX `IX_AspNetUsers_CreatedAt` (`CreatedAt`)

### 10.4 EmailVerificationTokens

**Muc dich:** Luu tru token cho xac thuc email.

| Column    | Type         | Nullable | Default | Constraints           | Mo ta                      |
| --------- | ------------ | -------- | ------- | --------------------- | -------------------------- |
| Id        | BIGINT       | NO       | -       | PK AUTO_INCREMENT     | Ma ban ghi                 |
| UserId    | VARCHAR(767) | NO       | -       | FK -> AspNetUsers(Id) | Nguoi dung yeu cau         |
| TokenHash | VARCHAR(64)  | NO       | -       | UNIQUE INDEX          | SHA-256 hash cua token     |
| Email     | VARCHAR(256) | NO       | -       | -                     | Email dang xac thuc        |
| ExpiresAt | DATETIME     | NO       | -       | -                     | Thoi gian het han (24 gio) |
| UsedAt    | DATETIME     | YES      | -       | -                     | Thoi diem su dung          |
| CreatedAt | DATETIME     | NO       | NOW()   | -                     | Thoi diem tao              |

### 10.5 PasswordResetTokens

**Muc dich:** Luu tru token cho luong dat lai mat khau.

| Column    | Type         | Nullable | Default | Constraints           | Mo ta                       |
| --------- | ------------ | -------- | ------- | --------------------- | --------------------------- |
| Id        | BIGINT       | NO       | -       | PK AUTO_INCREMENT     | Ma ban ghi                  |
| UserId    | VARCHAR(767) | NO       | -       | FK -> AspNetUsers(Id) | Nguoi dung yeu cau          |
| TokenHash | VARCHAR(64)  | NO       | -       | UNIQUE INDEX          | SHA-256 hash cua token      |
| Email     | VARCHAR(256) | NO       | -       | -                     | Email nhan dat lai          |
| ExpiresAt | DATETIME     | NO       | -       | -                     | Thoi gian het han (15 phut) |
| UsedAt    | DATETIME     | YES      | -       | -                     | Thoi diem su dung           |
| CreatedAt | DATETIME     | NO       | NOW()   | -                     | Thoi diem tao               |

### 10.6 Entity Relationships

```
AspNetUsers (ApplicationUser) 1--N AspNetUserRoles N--1 AspNetRoles
  |
  |--1--N EmailVerificationTokens
  |--1--N PasswordResetTokens
  |--1--N AspNetUserLogins (Google OAuth)
  |--1--N AspNetUserClaims
  |--1--N AspNetUserTokens
```

---

## 11. Thiet ke API

### 11.1 Cau hinh co ban

| Thuoc tinh        | Gia tri                                           |
| ----------------- | ------------------------------------------------- |
| Base URL          | `/api/auth`                                       |
| Content-Type      | `application/json`                                |
| Response Envelope | `ResultModel`                                     |
| Authentication    | Bearer JWT (cho endpoint can bao ve)              |
| Localization      | Header `Accept-Language` hoac query `?culture=vi` |

### 11.2 Response Envelope (ResultModel)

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
    "error": "AUTH_INVALID_CREDENTIALS",
    "data": {
        "message": "Email hoac mat khau khong dung."
    }
}
```

**Validation Error:**

```json
{
    "success": false,
    "error": "",
    "data": {
        "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
        "title": "One or more validation errors occurred.",
        "status": 400,
        "detail": "Validation failed",
        "errors": {
            "Email": ["Email khong duoc de trong."],
            "Password": ["Mat khau phai co it nhat 8 ky tu."]
        }
    }
}
```

---

### 11.3 POST /api/auth/register

**Muc dich:** Tao tai khoan nguoi dung moi.

| Thuoc tinh      | Gia tri                        |
| --------------- | ------------------------------ |
| Authentication  | Khong                          |
| Authorization   | AllowAnonymous                 |
| Gioi han toc do | 3 yeu cau moi phut moi IP      |
| HTTP Method     | POST                           |
| URL             | /api/auth/register             |
| Headers         | Content-Type: application/json |

**Request Body:**

```json
{
    "email": "nguyen.van.a@example.com",
    "password": "Abc@123456"
}
```

**Quy tac Validation:**

| Truong   | Quy tac                                                                |
| -------- | ---------------------------------------------------------------------- |
| email    | Bat buoc, dung dinh dang email, toi da 256 ky tu, duy nhat             |
| password | Bat buoc, 8-128 ky tu, 1 chu hoa, 1 chu thuong, 1 so, 1 ky tu dac biet |

**Quy tac nghiep vu:**

- Email trung lap tra ve `AUTH_EMAIL_ALREADY_EXISTS`
- Nguoi dung moi duoc gan Role `User` qua Identity (UserManager)
- Gui email xac thuc bat dong bo
- Gioi han toc do: 3/phut moi IP

**Success Response (201 Created):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "userId": "usr_a1b2c3d4",
        "accessToken": "eyJhbGciOiJIUzI1NiIs...",
        "refreshToken": "abc123def456...",
        "expiresIn": 900
    }
}
```

**Error Responses:**

| Status | Error Code                | Dieu kien             |
| ------ | ------------------------- | --------------------- |
| 400    | -                         | Validation that bai   |
| 409    | AUTH_EMAIL_ALREADY_EXISTS | Email da duoc dang ky |

**Localization Keys:** Auth_Register_Success, Auth_Register_EmailExists, Auth_Register_VerificationSent, Auth_Password_Weak

---

### 11.4 POST /api/auth/login

**Muc dich:** Xac thuc nguoi dung bang email va mat khau.

| Thuoc tinh      | Gia tri                             |
| --------------- | ----------------------------------- |
| Authentication  | Khong                               |
| Authorization   | AllowAnonymous                      |
| Gioi han toc do | 5 lan thu moi phut moi IP moi email |
| HTTP Method     | POST                                |
| URL             | /api/auth/login                     |
| Headers         | Content-Type: application/json      |

**Request Body:**

```json
{
    "email": "nguyen.van.a@example.com",
    "password": "Abc@123456"
}
```

**Quy tac nghiep vu:**

- Account lockout su dung Identity (PasswordSignInAsync)
- Email chua xac thuc: Tra ve AUTH_EMAIL_NOT_VERIFIED
- Thanh cong: Sinh Access Token va Refresh Token

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "userId": "usr_a1b2c3d4",
        "accessToken": "eyJhbGciOiJIUzI1NiIs...",
        "refreshToken": "abc123def456...",
        "expiresIn": 900
    }
}
```

**Error Responses:**

| Status | Error Code               | Dieu kien                  |
| ------ | ------------------------ | -------------------------- |
| 400    | -                        | Validation that bai        |
| 401    | AUTH_INVALID_CREDENTIALS | Sai email hoac mat khau    |
| 401    | AUTH_ACCOUNT_LOCKED      | Tai khoan tam thoi bi khoa |
| 401    | AUTH_EMAIL_NOT_VERIFIED  | Email chua duoc xac thuc   |

---

### 11.5 POST /api/auth/google/login

**Muc dich:** Xac thuc hoac dang ky bang Google OAuth 2.0.

| Thuoc tinh      | Gia tri                   |
| --------------- | ------------------------- |
| Authentication  | Khong                     |
| Authorization   | AllowAnonymous            |
| Gioi han toc do | 5 lan thu moi phut moi IP |
| HTTP Method     | POST                      |
| URL             | /api/auth/google/login    |

**Request Body:**

```json
{
    "code": "4/0AX4XfWiS5a7q3...",
    "redirectUri": "https://app.edumy.com/auth/callback",
    "codeVerifier": "dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk",
    "clientId": "1234567890-abc123.apps.googleusercontent.com"
}
```

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "userId": "usr_a1b2c3d4",
        "isNewUser": false,
        "accessToken": "eyJhbGciOiJIUzI1NiIs...",
        "refreshToken": "abc123def456...",
        "expiresIn": 900
    }
}
```

---

### 11.6 POST /api/auth/refresh

**Muc dich:** Cap Access Token va Refresh Token moi.

| Thuoc tinh      | Gia tri                    |
| --------------- | -------------------------- |
| Authentication  | Khong (stateless)          |
| Gioi han toc do | 10 yeu cau moi phut moi IP |
| HTTP Method     | POST                       |
| URL             | /api/auth/refresh          |

**Request Body:**

```json
{
    "refreshToken": "abc123def456..."
}
```

**Quy tac nghiep vu:**

- Giai ma UserId tu Access Token cu (bo qua validation het han)
- Tao Access Token moi va Refresh Token moi
- Khong xac thuc Refresh Token cu (stateless)

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "accessToken": "eyJhbGciOiJIUzI1NiIs...",
        "refreshToken": "new_abc123def456...",
        "expiresIn": 900
    }
}
```

---

### 11.7 POST /api/auth/logout

**Muc dich:** Dang xuat - chi la hanh dong phia Client, Server tra ve thanh cong.

| Thuoc tinh     | Gia tri                       |
| -------------- | ----------------------------- |
| Authentication | Bearer JWT                    |
| Authorization  | Bat ky nguoi dung da xac thuc |
| HTTP Method    | POST                          |
| URL            | /api/auth/logout              |

**Ghi chu:** Logout chi la hanh dong phia Client (xoa token khoi localStorage/sessionStorage). Server khong revoke, khong blacklist, khong update database.

**Request Body:** Khong co

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Dang xuat thanh cong."
    }
}
```

---

### 11.8 POST /api/auth/forgot-password

**Muc dich:** Gui email dat lai mat khau cho nguoi dung.

| Thuoc tinh      | Gia tri                      |
| --------------- | ---------------------------- |
| Authentication  | Khong                        |
| Authorization   | AllowAnonymous               |
| Gioi han toc do | 1 yeu cau moi phut moi email |
| HTTP Method     | POST                         |
| URL             | /api/auth/forgot-password    |

**Request Body:**

```json
{
    "email": "nguyen.van.a@example.com"
}
```

**Quy tac nghiep vu:**

- Luon tra ve 200 (khong tiet lo email co ton tai hay khong - ngan chan liet ke nguoi dung)
- Token het han sau 15 phut
- Gui link dat lai mat khau bat dong bo

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Neu email ton tai, ban se nhan duoc huong dan dat lai mat khau."
    }
}
```

---

### 11.9 POST /api/auth/reset-password

**Muc dich:** Dat lai mat khau bang token hop le.

| Thuoc tinh      | Gia tri                      |
| --------------- | ---------------------------- |
| Authentication  | Khong                        |
| Authorization   | AllowAnonymous               |
| Gioi han toc do | 3 yeu cau moi phut moi token |
| HTTP Method     | POST                         |
| URL             | /api/auth/reset-password     |

**Request Body:**

```json
{
    "token": "reset_abc123def456...",
    "email": "nguyen.van.a@example.com",
    "newPassword": "NewAbc@123456"
}
```

**Quy tac nghiep vu:**

- Hash token, tra cuu theo TokenHash + Email
- Khong tim thay: AUTH_RESET_TOKEN_INVALID
- Het han: AUTH_RESET_TOKEN_EXPIRED
- Da su dung: AUTH_RESET_TOKEN_USED
- Khi thanh cong: cap nhat password hash (Identity), gui email thong bao

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Mat khau da duoc dat lai thanh cong."
    }
}
```

---

### 11.10 POST /api/auth/change-password

**Muc dich:** Doi mat khau cho nguoi dung da xac thuc.

| Thuoc tinh      | Gia tri                           |
| --------------- | --------------------------------- |
| Authentication  | Bearer JWT                        |
| Authorization   | Bat ky nguoi dung da xac thuc     |
| Gioi han toc do | 3 yeu cau moi phut moi nguoi dung |
| HTTP Method     | POST                              |
| URL             | /api/auth/change-password         |

**Request Body:**

```json
{
    "currentPassword": "Abc@123456",
    "newPassword": "NewAbc@123456"
}
```

**Quy tac nghiep vu:**

- Su dung Identity UserManager.ChangePasswordAsync
- Server KHONG revoke token sau khi doi mat khau
- Client tu logout neu muon

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Mat khau da duoc thay doi thanh cong."
    }
}
```

---

### 11.12 GET /api/auth/get-profile

**Muc dich:** Lay thong tin ho so nguoi dung hien tai.

| Thuoc tinh     | Gia tri                       |
| -------------- | ----------------------------- |
| Authentication | Bearer JWT                    |
| Authorization  | Bat ky nguoi dung da xac thuc |
| HTTP Method    | GET                           |
| URL            | /api/auth/get-profile         |

**Quy tac nghiep vu:**

- Thong tin lay tu ApplicationUser (AspNetUsers)
- Bao gom ca truong mo rong cua ApplicationUser

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "userId": "usr_a1b2c3d4",
        "email": "nguyen.van.a@example.com",
        "fullName": "Nguyen Van A",
        "avatarUrl": null,
        "roles": ["User"],
        "emailVerified": true,
        "hasPassword": true,
        "hasGoogleLinked": false,
        "createdAt": "2026-01-15T10:30:00Z",
        "lastLoginAt": "2026-07-02T08:00:00Z"
    }
}
```

---

### 11.13 POST /api/auth/verify-email

**Muc dich:** Xac thuc dia chi email bang token xac thuc.

| Thuoc tinh      | Gia tri                      |
| --------------- | ---------------------------- |
| Authentication  | Khong                        |
| Authorization   | AllowAnonymous               |
| Gioi han toc do | 5 yeu cau moi phut moi token |
| HTTP Method     | POST                         |
| URL             | /api/auth/verify-email       |

**Request Body:**

```json
{
    "token": "verify_abc123def456...",
    "email": "nguyen.van.a@example.com"
}
```

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Email da duoc xac thuc thanh cong."
    }
}
```

**Muc dich:** Xac thuc dia chi email bang token xac thuc.

| Thuoc tinh      | Gia tri                      |
| --------------- | ---------------------------- |
| Authentication  | Khong                        |
| Authorization   | AllowAnonymous               |
| Gioi han toc do | 5 yeu cau moi phut moi token |
| HTTP Method     | POST                         |
| URL             | /api/auth/verify-email       |

**Request Body:**

```json
{
    "token": "verify_abc123def456...",
    "email": "nguyen.van.a@example.com"
}
```

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Email da duoc xac thuc thanh cong."
    }
}
```

---

### 11.14 POST /api/auth/resend-verification

**Muc dich:** Gui lai email xac thuc.

| Thuoc tinh      | Gia tri                        |
| --------------- | ------------------------------ |
| Authentication  | Khong                          |
| Authorization   | AllowAnonymous                 |
| Gioi han toc do | 1 yeu cau moi 2 phut moi email |
| HTTP Method     | POST                           |
| URL             | /api/auth/resend-verification  |

**Request Body:**

```json
{
    "email": "nguyen.van.a@example.com"
}
```

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Neu email ton tai va chua duoc xac thuc, ban se nhan duoc email xac thuc."
    }
}
```

---

---

## 12. Quy tac Validation

### 12.1 Chinh sach Mat khau

| Quy tac           | Gia tri                                 | Error Code                    |
| ----------------- | --------------------------------------- | ----------------------------- |
| Do dai toi thieu  | 8 ky tu                                 | AUTH_PASSWORD_TOO_SHORT       |
| Do dai toi da     | 128 ky tu                               | AUTH_PASSWORD_TOO_LONG        |
| Chu hoa           | It nhat 1 ky tu [A-Z]                   | AUTH_PASSWORD_NO_UPPER        |
| Chu thuong        | It nhat 1 ky tu [a-z]                   | AUTH_PASSWORD_NO_LOWER        |
| Chu so            | It nhat 1 ky tu [0-9]                   | AUTH_PASSWORD_NO_DIGIT        |
| Ky tu dac biet    | It nhat 1 [!@#$%^&*]                    | AUTH_PASSWORD_NO_SPECIAL      |
| Khoang trang      | Khong duoc phep                         | AUTH_PASSWORD_HAS_WHITESPACE  |
| Mat khau pho bien | Khong nam trong top 10000               | AUTH_PASSWORD_TOO_COMMON      |
| Lich su mat khau  | Khong duoc dung lai 5 mat khau gan nhat | AUTH_PASSWORD_PREVIOUSLY_USED |

### 12.2 Validation Email

| Quy tac           | Gia tri                        | Error Code            |
| ----------------- | ------------------------------ | --------------------- |
| Dinh dang         | Tuan thu RFC 5322              | AUTH_EMAIL_INVALID    |
| Do dai toi da     | 255 ky tu                      | AUTH_EMAIL_TOO_LONG   |
| Mien dung mot lan | Danh sach chan co the cau hinh | AUTH_EMAIL_DISPOSABLE |

### 12.3 Validation Token

| Loai Token               | Dinh dang       | Do dai   | Thoi gian het han |
| ------------------------ | --------------- | -------- | ----------------- |
| Refresh Token            | URL-safe Base64 | 43 ky tu | 7 ngay            |
| Email Verification Token | URL-safe Base64 | 43 ky tu | 24 gio            |
| Password Reset Token     | URL-safe Base64 | 43 ky tu | 15 phut           |

### 12.4 Gioi han toc do

| Endpoint                           | Gioi han | Cua so | Pham vi    |
| ---------------------------------- | -------- | ------ | ---------- |
| POST /api/auth/register            | 3        | 1 phut | IP         |
| POST /api/auth/login               | 5        | 1 phut | IP + Email |
| POST /api/auth/google/login        | 5        | 1 phut | IP         |
| POST /api/auth/refresh             | 10       | 1 phut | IP         |
| POST /api/auth/logout              | 10       | 1 phut | IP         |
| POST /api/auth/forgot-password     | 1        | 1 phut | Email      |
| POST /api/auth/reset-password      | 3        | 1 phut | Token      |
| POST /api/auth/change-password     | 3        | 1 phut | Nguoi dung |
| POST /api/auth/verify-email        | 5        | 1 phut | Token      |
| POST /api/auth/resend-verification | 1        | 2 phut | Email      |

---

## 13. Ma loi

### 13.1 Ma loi Authentication

| Ma loi                        | HTTP | Mo ta                                |
| ----------------------------- | ---- | ------------------------------------ |
| AUTH_INVALID_CREDENTIALS      | 401  | Email hoac mat khau khong dung       |
| AUTH_EMAIL_ALREADY_EXISTS     | 409  | Email da duoc dang ky                |
| AUTH_ACCOUNT_LOCKED           | 401  | Tai khoan tam thoi bi khoa           |
| AUTH_ACCOUNT_INACTIVE         | 403  | Tai khoan da bi vo hieu hoa          |
| AUTH_EMAIL_NOT_VERIFIED       | 401  | Email chua duoc xac thuc             |
| AUTH_PASSWORD_TOO_SHORT       | 400  | Mat khau qua ngan                    |
| AUTH_PASSWORD_TOO_LONG        | 400  | Mat khau qua dai                     |
| AUTH_PASSWORD_NO_UPPER        | 400  | Thieu ky tu chu hoa                  |
| AUTH_PASSWORD_NO_LOWER        | 400  | Thieu ky tu chu thuong               |
| AUTH_PASSWORD_NO_DIGIT        | 400  | Thieu chu so                         |
| AUTH_PASSWORD_NO_SPECIAL      | 400  | Thieu ky tu dac biet                 |
| AUTH_PASSWORD_HAS_WHITESPACE  | 400  | Chua khoang trang                    |
| AUTH_PASSWORD_TOO_COMMON      | 400  | Mat khau qua pho bien                |
| AUTH_PASSWORD_SAME_AS_OLD     | 400  | Mat khau moi giong mat khau hien tai |
| AUTH_PASSWORD_PREVIOUSLY_USED | 400  | Mat khau da duoc su dung gan day     |
| AUTH_PASSWORD_INCORRECT       | 400  | Mat khau hien tai khong dung         |

### 13.2 Ma loi Token

| Ma loi                    | HTTP | Mo ta                     |
| ------------------------- | ---- | ------------------------- |
| AUTH_ACCESS_TOKEN_EXPIRED | 401  | Access Token da het han   |
| AUTH_ACCESS_TOKEN_INVALID | 401  | Access Token khong hop le |

### 13.3 Ma loi Xac thuc & Dat lai

| Ma loi                      | HTTP | Mo ta                          |
| --------------------------- | ---- | ------------------------------ |
| AUTH_VERIFY_TOKEN_INVALID   | 400  | Token xac thuc khong hop le    |
| AUTH_VERIFY_TOKEN_EXPIRED   | 400  | Token xac thuc da het han      |
| AUTH_VERIFY_TOKEN_USED      | 400  | Token xac thuc da duoc su dung |
| AUTH_EMAIL_ALREADY_VERIFIED | 400  | Email da duoc xac thuc         |
| AUTH_RESET_TOKEN_INVALID    | 400  | Token dat lai khong hop le     |
| AUTH_RESET_TOKEN_EXPIRED    | 400  | Token dat lai da het han       |
| AUTH_RESET_TOKEN_USED       | 400  | Token dat lai da duoc su dung  |

### 13.4 Ma loi Google OAuth

| Ma loi                            | HTTP | Mo ta                                      |
| --------------------------------- | ---- | ------------------------------------------ |
| AUTH_GOOGLE_INVALID_TOKEN         | 401  | Google ID token khong hop le               |
| AUTH_GOOGLE_TOKEN_EXCHANGE_FAILED | 500  | That bai khi doi authorization code        |
| AUTH_GOOGLE_EMAIL_CONFLICT        | 409  | Email da duoc dang ky voi phuong thuc khac |

### 13.5 Ma loi Nguoi dung

| Ma loi                | HTTP | Mo ta                                   |
| --------------------- | ---- | --------------------------------------- |
| AUTH_USER_NOT_FOUND   | 404  | Khong tim thay nguoi dung               |
| AUTH_EMAIL_INVALID    | 400  | Dinh dang email khong hop le            |
| AUTH_EMAIL_TOO_LONG   | 400  | Email vuot qua do dai toi da            |
| AUTH_EMAIL_DISPOSABLE | 400  | Email dung mot lan khong duoc chap nhan |

---

## 14. Bao mat

### 14.1 Password Hashing

**Thuat toan:** ASP.NET Core Identity tu xu ly password hashing (PBKDF2 mac dinh).

| Tham so     | Gia tri                                     | Ly do                                   |
| ----------- | ------------------------------------------- | --------------------------------------- |
| Thuat toan  | PBKDF2 (Identity mac dinh)                  | Tieu chuan NIST, duoc Microsoft bao tri |
| Hash format | `AspNet.Identity.HashAlgorithmV1`           | Identity tu quan ly dinh dang           |
| Salt        | Tu dong tao                                 | Identity tu xu ly                       |
| Tuy chinh   | Co the cau hinh qua `PasswordHasherOptions` | Khi can nang cap thuat toan             |

**Ghi chu:** ASP.NET Core Identity tu xu ly password hashing bang thu at toan mac dinh (PBKDF2). Khong can thu vien BCrypt ben ngoai.

### 14.2 Quan ly JWT Secret

| Thuc tien        | Trien khai                                                         |
| ---------------- | ------------------------------------------------------------------ |
| Do dai Secret    | Toi thieu 256 bits (32 bytes)                                      |
| Luu tru Secret   | Bien moi truong hoac Key Vault                                     |
| Xoay vong Secret | Ho tro nhieu key hop le voi header `kid`                           |
| Thuat toan       | Chi HS256 (tu choi thuat toan `none`)                              |
| Signing key      | Khong bao gio trong source code, config files, hoac source control |

### 14.3 HTTPS

- Tat ca API Endpoint BAT BUOC phai duoc phuc vu qua HTTPS
- Header HSTS trong production
- Chuyen huong HTTP sang HTTPS

### 14.4 CORS

| Thuoc tinh           | Development                                  | Production            |
| -------------------- | -------------------------------------------- | --------------------- |
| Origin duoc phep     | localhost:3000, localhost:5173               | https://app.edumy.com |
| Method duoc phep     | GET, POST, PUT, DELETE, PATCH, OPTIONS       | Giong                 |
| Header duoc phep     | Authorization, Content-Type, Accept-Language | Giong                 |
| Cho phep credentials | Co                                           | Co                    |
| Thoi gian Max age    | 86400                                        | 86400                 |

### 14.5 Ngan chan tan cong Replay

- Access Token co thoi gian song ngan (15 phut)
- Su dung HTTPS cho moi Request
- Token duoc van chuyen qua header (khong phai cookie)

### 14.6 CSRF

Bearer JWT trong Authorization Header ban chat da an toan voi CSRF. Neu dung HTTP-only cookies cho token, can trien khai anti-CSRF tokens hoac SameSite=Strict.

### 14.7 Giam thieu danh cap Refresh Token

| Lop                 | Giam thieu                                   |
| ------------------- | -------------------------------------------- |
| Thoi gian song ngan | Mac dinh 7 ngay                              |
| Khong luu trong DB  | Token khong bao gio duoc luu tren Server     |
| Van chuyen an toan  | Chi qua HTTPS, khong log, khong query string |

### 14.8 Bao ve Brute Force (su dung Identity Lockout)

ASP.NET Core Identity tu xu ly lockout:

- `MaxFailedAccessAttempts`: 5 lan that bai
- `DefaultLockoutTimeSpan`: 15 phut
- Tu dong reset khi dang nhap thanh cong

### 14.9 Ghi log du lieu nhay cam

| Du lieu       | Chinh sach                                     |
| ------------- | ---------------------------------------------- |
| Mat khau      | KHONG BAO GIO duoc ghi log (Identity tu xu ly) |
| JWT Token     | KHONG BAO GIO duoc ghi log                     |
| Dia chi email | Duoc ghi log voi thoi gian luu tru gioi han    |

### 14.10 Quan ly Secrets

Secrets duoc luu trong bien moi truong hoac Key Vault. Khong bao gio luu trong: source code, appsettings.json, Docker images, log files, error messages.

---

## 15. Luong gui Email

### 15.1 Mau Email

| Loai Email           | Tac nhan          | Het han | Noi dung             |
| -------------------- | ----------------- | ------- | -------------------- |
| Xac thuc             | Dang ky           | 24 gio  | Link xac thuc email  |
| Chao mung            | Email da xac thuc | -       | Thong diep chao mung |
| Dat lai mat khau     | Quen mat khau     | 15 phut | Link dat lai         |
| Mat khau da thay doi | Dat lai/Doi       | -       | Thong bao            |

### 15.2 Luong gui Email xac thuc

```
Nguoi dung dang ky
    |
    v
Tao verification token (43 ky tu ngau nhien)
    |
    v
Hash token -> luu trong EmailVerificationTokens
    |
    v
Gui email kem link:
  https://app.edumy.com/auth/verify-email?token={token}&email={email}
    |
    v
Nguoi dung nhan link -> Frontend trich xuat token + email
    |
    v
POST /api/auth/verify-email { token, email }
    |
    v
Server hash token, tra cuu trong DB
    |-- Tim thay + chua het han + chua dung -> Danh dau email da xac thuc
    |-- Khong tim thay -> Hien thi "link khong hop le"
    |-- Het han -> Hien thi "link het han, gui lai"
    |-- Da su dung -> Hien thi "da xac thuc"
```

### 15.3 Luong Quen mat khau

```
Nguoi dung yeu cau dat lai mat khau
    |
    v
Luon tra ve 200 (khong tiet lo email co ton tai hay khong)
    |
    v
Tra cuu email trong bang AspNetUsers (Identity)
    |-- Tim thay email ->
    |   |-- Tao token dat lai moi (het han sau 15 phut)
    |   |-- Gui email kem link
    |-- Khong tim thay email -> Khong lam gi (response da gui)
```

### 15.4 Kien truc gui Email

```
Controller
    |
    v
Tang Service tao yeu cau email
    |
    v
EmailService.SendAsync(EmailRequest)
    |
    |-- Hang doi (background job) -> SmtpClient.SendMailAsync
    |
    v
Ghi log su kien gui email (thanh cong/that bai)
    |
    v
Tra ve ngay cho nguoi goi (fire-and-forget)
```

---

## 16. So do trang thai

### 16.1 Trang thai tai khoan nguoi dung

```
             +-----------+
             | Pending   | (moi dang ky, email chua xac thuc)
             +-----+-----+
                   | Email da xac thuc
                   v
        +--------------------+
   +--->|      Active        |<-------+
   |    +---------+----------+        |
   |              |                    |
   |   Dang nhap  | Khoa het han       | Dat lai mat khau /
   |   that bai   |                    | Doi mat khau
   |   (5 lan)    v                    |
   |    +----------------+             |
   +----|   Locked Out   |-------------+
        +----------------+
                   |
                   | Admin tac dong
                   v
        +--------------------+
        |     Inactive       |
        +--------------------+
                   |
                   | Nguoi dung yeu cau xoa
                   v
        +--------------------+
        |     Deleted        | (xoa mem)
        +--------------------+
```

### 16.2 Vong doi Token (Stateless)

```
Access Token
    |-- Duoc tao (co thoi gian song 15 phut)
    |-- Het han tu nhien -> Client can refresh
    |
Refresh Token
    |-- Duoc tao (co thoi gian song 7 ngay)
    |-- Het han tu nhien -> Client can dang nhap lai
    |-- Khong co rotation, khong revoke, khong tracking
```

---

## 17. So do Sequence

### 17.1 Dang ky

```mermaid
sequenceDiagram
    actor Client
    participant API
    participant AuthService
    participant UserManager
    participant EmailService

    Client->>API: POST /api/auth/register { email, password }
    API->>AuthService: RegisterAsync(request)
    AuthService->>UserManager: CreateAsync(user, password)
    UserManager-->>AuthService: IdentityResult
    AuthService->>UserManager: AddToRoleAsync(user, "User")
    AuthService->>AuthService: Generate tokens (JWT Access + Refresh)
    AuthService->>EmailService: SendVerificationEmailAsync(user)
    EmailService-->>AuthService: Sent (fire-and-forget)
    AuthService-->>API: AuthResult
    API-->>Client: 201 { userId, accessToken, refreshToken, expiresIn }
```

### 17.2 Dang nhap

```mermaid
sequenceDiagram
    actor Client
    participant API
    participant AuthService
    participant SignInManager
    participant UserManager

    Client->>API: POST /api/auth/login { email, password }
    API->>AuthService: LoginAsync(request)
    AuthService->>SignInManager: PasswordSignInAsync(email, password)
    SignInManager-->>AuthService: SignInResult

    alt SignInResult.Succeeded
        AuthService->>UserManager: GetUserAsync(principal)
        AuthService->>AuthService: Generate tokens (JWT Access + Refresh)
        AuthService-->>API: 200 { userId, accessToken, refreshToken, expiresIn }
    else IsLockedOut
        AuthService-->>API: 401 AUTH_ACCOUNT_LOCKED
    else IsNotAllowed
        AuthService-->>API: 401 AUTH_EMAIL_NOT_VERIFIED
    else Failed
        AuthService-->>API: 401 AUTH_INVALID_CREDENTIALS
    end
    API-->>Client: Response
```

### 17.3 Lam moi Token

```mermaid
sequenceDiagram
    actor Client
    participant API
    participant AuthService

    Client->>API: POST /api/auth/refresh { refreshToken }
    API->>AuthService: RefreshTokenAsync(refreshToken)
    AuthService->>AuthService: Decode expired access token -> extract UserId
    AuthService->>AuthService: Generate new access + refresh tokens
    AuthService-->>API: 200 { accessToken, refreshToken, expiresIn }
    API-->>Client: Response
```

### 17.4 Dang nhap Google

```mermaid
sequenceDiagram
    actor Client
    participant API
    participant AuthService
    participant GoogleAPI
    participant UserManager
    participant SignInManager

    Client->>Client: Redirect to Google OAuth consent
    Client->>GoogleAPI: User authorizes
    GoogleAPI-->>Client: Authorization code
    Client->>API: POST /api/auth/google/login { code, redirectUri }

    API->>AuthService: GoogleLoginAsync(request)
    AuthService->>GoogleAPI: POST /token (exchange code)
    GoogleAPI-->>AuthService: id_token, access_token
    AuthService->>AuthService: Verify id_token signature, iss, aud, exp
    AuthService->>AuthService: Extract claims: sub, email, name, picture

    AuthService->>UserManager: FindByLoginAsync("Google", googleId)
    alt User found by login
        AuthService->>AuthService: Existing user, proceed to login
    else No user by login
        AuthService->>UserManager: FindByEmailAsync(email)
        alt User found by email (collision)
            AuthService-->>API: 409 AUTH_EMAIL_ALREADY_EXISTS
        else No user by email
            AuthService->>UserManager: CreateAsync(user)
            AuthService->>UserManager: AddLoginAsync(user, googleLoginInfo)
            AuthService->>UserManager: AddToRoleAsync(user, "User")
        end
    end

    AuthService->>AuthService: Generate tokens (JWT Access + Refresh)
    AuthService-->>API: 200 { userId, accessToken, refreshToken, isNewUser }
    API-->>Client: Response
```

### 17.5 Quen mat khau

```mermaid
sequenceDiagram
    actor Client
    participant API
    participant AuthService
    participant UserManager
    participant EmailService

    Client->>API: POST /api/auth/forgot-password { email }
    API->>AuthService: ForgotPasswordAsync(email)
    AuthService->>UserManager: FindByEmailAsync(email)
    UserManager-->>AuthService: user (or null)

    alt User found
        AuthService->>AuthService: Generate reset token
        AuthService->>EmailService: SendPasswordResetEmailAsync(email, token)
    else User not found
        AuthService->>AuthService: Do nothing (prevent enumeration)
    end

    AuthService-->>API: Always return 200
    API-->>Client: 200 { message: "If email exists..." }
```

---

## 18. Thiet ke thu muc

### 18.1 Presentation.Services

```
Presentation.Services/
+-- Interfaces/
|   +-- IAuthenticationService.cs
|   +-- IUserService.cs
|   +-- IEmailService.cs
+-- Services/
|   +-- AuthenticationService.cs
|   +-- UserService.cs
|   +-- EmailService.cs
+-- DTOs/
|   +-- Auth/
|   |   +-- RegisterRequest.cs
|   |   +-- LoginRequest.cs
|   |   +-- RefreshTokenRequest.cs
|   |   +-- RefreshTokenResponse.cs
|   |   +-- ForgotPasswordRequest.cs
|   |   +-- ResetPasswordRequest.cs
|   |   +-- ChangePasswordRequest.cs
|   |   +-- VerifyEmailRequest.cs
|   |   +-- ResendVerificationRequest.cs
|   |   +-- GoogleLoginRequest.cs
|   |   +-- GoogleLoginResponse.cs
|   |   +-- TokenResult.cs
|   +-- User/
|       +-- UserProfileResponse.cs
|       +-- MessageResponse.cs
+-- Validators/
|   +-- Auth/
|   |   +-- RegisterRequestValidator.cs
|   |   +-- LoginRequestValidator.cs
|   |   +-- RefreshTokenRequestValidator.cs
|   |   +-- ForgotPasswordRequestValidator.cs
|   |   +-- ResetPasswordRequestValidator.cs
|   |   +-- ChangePasswordRequestValidator.cs
|   |   +-- VerifyEmailRequestValidator.cs
|   |   +-- ResendVerificationRequestValidator.cs
|   |   +-- GoogleLoginRequestValidator.cs
|   +-- Common/
|       +-- PasswordValidator.cs
+-- Mappings/
    +-- UserProfile.cs
```

### 18.2 Presentation.Repository

```
Presentation.Repository/
+-- Interfaces/
|   +-- IEmailVerificationTokenRepository.cs
|   +-- IPasswordResetTokenRepository.cs
+-- Repositories/
|   +-- EmailVerificationTokenRepository.cs
|   +-- PasswordResetTokenRepository.cs
+-- Extensions/
    +-- RepositoryExtensions.cs
```

### 18.3 Presentation.Context

```
Presentation.Context/
+-- CoreDBModelContext/
|   +-- ApplicationDbContext.cs (ke thua IdentityDbContext<ApplicationUser>)
+-- EntityConfigurations/
|   +-- ApplicationUserConfiguration.cs
|   +-- EmailVerificationTokenConfiguration.cs
|   +-- PasswordResetTokenConfiguration.cs
+-- Migrations/
```

### 18.4 Presentation.Models

```
Presentation.Models/
+-- Entities/
|   +-- ApplicationUser.cs (ke thua IdentityUser)
|   +-- EmailVerificationToken.cs
|   +-- PasswordResetToken.cs
+-- Models/
|   +-- ResultModel.cs (existing)
+-- Configurations/
    +-- JwtConfiguration.cs
    +-- GoogleOAuthConfiguration.cs
    +-- SmtpConfiguration.cs
    +-- SecurityConfiguration.cs
```

### 18.5 Presentation.Common

```
Presentation.Common/
+-- Helpers/
|   +-- TokenHelper.cs
|   +-- PasswordHelper.cs
|   +-- UrlHelper.cs
+-- Constants/
|   +-- AuthConstants.cs
|   +-- ErrorCodes.cs
+-- Attributes/
    +-- RateLimitAttribute.cs (optional)
```

### 18.6 Presentation.Authentication.API

```
Presentation.Authentication.API/
+-- Controllers/
|   +-- AuthController.cs
+-- Program.cs
+-- Resources/
|   +-- AuthController.vi.resx
|   +-- AuthController.en.resx
+-- appsettings.json
+-- appsettings.Development.json
+-- Properties/
    +-- launchSettings.json
```

---

## 19. Thiet ke DTO

### 19.1 Request DTOs

#### RegisterRequest

| Truong   | Kieu   | Nullable | Validation                                 |
| -------- | ------ | -------- | ------------------------------------------ |
| Email    | string | Khong    | Bat buoc, dung dinh dang email, toi da 256 |
| Password | string | Khong    | Bat buoc, 8-128 ky tu                      |

#### LoginRequest

| Truong   | Kieu   | Nullable | Validation                     |
| -------- | ------ | -------- | ------------------------------ |
| Email    | string | Khong    | Bat buoc, dung dinh dang email |
| Password | string | Khong    | Bat buoc                       |

#### RefreshTokenRequest

| Truong       | Kieu   | Nullable | Validation |
| ------------ | ------ | -------- | ---------- |
| RefreshToken | string | Khong    | Bat buoc   |

#### GoogleLoginRequest

| Truong       | Kieu   | Nullable | Validation     |
| ------------ | ------ | -------- | -------------- |
| Code         | string | Khong    | Bat buoc       |
| RedirectUri  | string | Khong    | Bat buoc       |
| CodeVerifier | string | Co       | Khong bat buoc |
| ClientId     | string | Khong    | Bat buoc       |

#### ForgotPasswordRequest

| Truong | Kieu   | Nullable | Validation                     |
| ------ | ------ | -------- | ------------------------------ |
| Email  | string | Khong    | Bat buoc, dung dinh dang email |

#### ResetPasswordRequest

| Truong      | Kieu   | Nullable | Validation                     |
| ----------- | ------ | -------- | ------------------------------ |
| Token       | string | Khong    | Bat buoc                       |
| Email       | string | Khong    | Bat buoc, dung dinh dang email |
| NewPassword | string | Khong    | Bat buoc, 8-128 ky tu          |

#### ChangePasswordRequest

| Truong          | Kieu   | Nullable | Validation            |
| --------------- | ------ | -------- | --------------------- |
| CurrentPassword | string | Khong    | Bat buoc              |
| NewPassword     | string | Khong    | Bat buoc, 8-128 ky tu |

#### VerifyEmailRequest

| Truong | Kieu   | Nullable | Validation                     |
| ------ | ------ | -------- | ------------------------------ |
| Token  | string | Khong    | Bat buoc                       |
| Email  | string | Khong    | Bat buoc, dung dinh dang email |

#### ResendVerificationRequest

| Truong | Kieu   | Nullable | Validation                     |
| ------ | ------ | -------- | ------------------------------ |
| Email  | string | Khong    | Bat buoc, dung dinh dang email |

### 19.2 Response DTOs

#### AuthResponse (Dang nhap/Dang ky)

| Truong       | Kieu   | Nullable | Mo ta                                  |
| ------------ | ------ | -------- | -------------------------------------- |
| UserId       | string | Khong    | ID nguoi dung                          |
| AccessToken  | string | Khong    | JWT Access Token                       |
| RefreshToken | string | Khong    | Refresh Token                          |
| ExpiresIn    | int    | Khong    | Thoi gian song cua Access Token (giay) |

#### GoogleLoginResponse

| Truong       | Kieu   | Nullable | Mo ta                                  |
| ------------ | ------ | -------- | -------------------------------------- |
| UserId       | string | Khong    | ID nguoi dung                          |
| IsNewUser    | bool   | Khong    | Tai khoan vua duoc tao hay khong       |
| AccessToken  | string | Khong    | JWT Access Token                       |
| RefreshToken | string | Khong    | Refresh Token                          |
| ExpiresIn    | int    | Khong    | Thoi gian song cua Access Token (giay) |

#### RefreshTokenResponse

| Truong       | Kieu   | Nullable | Mo ta                                  |
| ------------ | ------ | -------- | -------------------------------------- |
| AccessToken  | string | Khong    | JWT Access Token moi                   |
| RefreshToken | string | Khong    | Refresh Token moi                      |
| ExpiresIn    | int    | Khong    | Thoi gian song cua Access Token (giay) |

#### UserProfileResponse

| Truong          | Kieu         | Nullable | Mo ta                                      |
| --------------- | ------------ | -------- | ------------------------------------------ |
| UserId          | string       | Khong    | ID nguoi dung                              |
| Email           | string       | Khong    | Email nguoi dung                           |
| FullName        | string       | Co       | Ho va ten (tu ApplicationUser)             |
| AvatarUrl       | string       | Co       | URL anh dai dien                           |
| Roles           | List(string) | Khong    | Tat ca Role duoc gan                       |
| EmailVerified   | bool         | Khong    | Trang thai xac thuc email                  |
| HasPassword     | bool         | Khong    | Mat khau da duoc thiet lap hay chua        |
| HasGoogleLinked | bool         | Khong    | Tai khoan Google da duoc lien ket hay chua |
| CreatedAt       | DateTime     | Khong    | Ngay tao tai khoan                         |
| LastLoginAt     | DateTime     | Co       | Thoi gian dang nhap lan cuoi               |

#### MessageResponse

| Truong  | Kieu   | Nullable | Mo ta                       |
| ------- | ------ | -------- | --------------------------- |
| Message | string | Khong    | Chuoi thong bao da localize |

### 19.3 Internal DTOs

#### TokenResult

| Truong       | Kieu   | Nullable | Mo ta                            |
| ------------ | ------ | -------- | -------------------------------- |
| AccessToken  | string | Khong    | JWT da tao                       |
| RefreshToken | string | Khong    | Refresh Token da tao             |
| ExpiresIn    | int    | Khong    | So giay con lai cua Access Token |
| UserId       | string | Khong    | ID chu token                     |

---

## 20. Thiet ke Entity

### 20.1 Quan he Entity

```
ApplicationUser (AspNetUsers) 1--N AspNetUserRoles N--1 AspNetRoles
  |
  |--1--N EmailVerificationTokens
  |--1--N PasswordResetTokens
  |--1--N AspNetUserLogins (Google OAuth)
  |--1--N AspNetUserClaims
  |--1--N AspNetUserTokens
```

### 20.2 ApplicationUser (Entity trung tam)

`ApplicationUser` ke thua `IdentityUser`, la Entity nguoi dung duy nhat cua toan he thong. Khong co Entity Profile rieng.

```csharp
public class ApplicationUser : IdentityUser
{
    // === Mo rong Profile ===
    public string? FullName { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public int? Gender { get; set; }      // 0=Khac, 1=Nam, 2=Nu
    public string? Address { get; set; }

    // === Mo rong Authentication ===
    public string? GoogleId { get; set; } // Google OAuth subject ID
    public DateTime? LastLoginAt { get; set; }
    public string? LastLoginIp { get; set; }

    // === Audit ===
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    // === Navigation properties ===
    public ICollection<EmailVerificationToken> EmailVerificationTokens { get; set; }
    public ICollection<PasswordResetToken> PasswordResetTokens { get; set; }
}
```

**Ghi chu:** Cac thuoc tinh `IdentityUser` co san gom: Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, ConcurrencyStamp, SecurityStamp.

### 20.3 EmailVerificationToken Entity

```csharp
public class EmailVerificationToken
{
    public long Id { get; set; }
    public string UserId { get; set; }
    public string TokenHash { get; set; }
    public string Email { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public ApplicationUser User { get; set; }
}
```

### 20.4 PasswordResetToken Entity

```csharp
public class PasswordResetToken
{
    public long Id { get; set; }
    public string UserId { get; set; }
    public string TokenHash { get; set; }
    public string Email { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public ApplicationUser User { get; set; }
}
```

---

## 21. Thiet ke Service

### 21.1 IAuthenticationService

**Namespace:** `Presentation.Services.Interfaces`

**Muc dich:** Dieu phoi tat ca cac thao tac authentication (dang ky, dang nhap, JWT, Google OAuth, email, mat khau).

```csharp
public interface IAuthenticationService
{
    Task<AuthResult> RegisterAsync(RegisterRequest request);
    Task<AuthResult> LoginAsync(LoginRequest request);
    Task<GoogleLoginResult> GoogleLoginAsync(GoogleLoginRequest request);
    Task<RefreshTokenResult> RefreshTokenAsync(RefreshTokenRequest request);
    Task LogoutAsync();
    Task ForgotPasswordAsync(ForgotPasswordRequest request);
    Task ResetPasswordAsync(ResetPasswordRequest request);
    Task ChangePasswordAsync(ChangePasswordRequest request, string userId);
    Task VerifyEmailAsync(VerifyEmailRequest request);
    Task ResendVerificationAsync(ResendVerificationRequest request);
}
```

**Trach nhiem:**

- Dang ky va dang nhap qua ASP.NET Core Identity (UserManager, SignInManager)
- Xu ly Google OAuth (xac thuc ID token, tao/lien ket tai khoan)
- Sinh JWT Access Token va Refresh Token (stateless)
- Xu ly luong quen mat khau va dat lai mat khau
- Xu ly xac thuc email

### 21.2 IUserService

**Namespace:** `Presentation.Services.Interfaces`

**Muc dich:** Truy xuat thong tin ho so nguoi dung.

```csharp
public interface IUserService
{
    Task<UserProfileResponse> GetProfileAsync(string userId);
    Task<ApplicationUser> GetByIdAsync(string userId);
}
```

**Trach nhiem:**

- Truy xuat ho so nguoi dung tu ApplicationUser (AspNetUsers)
- Tra cuu nguoi dung theo ID

### 21.3 IEmailService

**Namespace:** `Presentation.Services.Interfaces`

**Muc dich:** Gui cac thong bao email (xac thuc, dat lai mat khau, thong bao).

```csharp
public interface IEmailService
{
    Task SendVerificationEmailAsync(string email, string fullName, string token);
    Task SendPasswordResetEmailAsync(string email, string fullName, string token);
    Task SendPasswordChangedNotificationAsync(string email, string fullName);
    Task SendWelcomeEmailAsync(string email, string fullName);
}
```

**Trach nhiem:**

- Render mau email voi noi dung da duoc localize
- Gui qua SMTP (hoac hang doi de xu ly bat dong bo)
- Ghi log tat ca email da gui

---

## 22. Thiet ke Repository

He thong su dung **ASP.NET Core Identity** (UserManager, RoleManager, SignInManager) thay cho Repository tu xay dung cho User va Role. Chi can Repository cho token xac thuc va dat lai mat khau.

### 22.1 IEmailVerificationTokenRepository

```csharp
public interface IEmailVerificationTokenRepository
{
    Task<EmailVerificationToken> GetByTokenHashAsync(string tokenHash);
    Task AddAsync(EmailVerificationToken token);
    Task MarkUsedAsync(long id);
}
```

### 22.2 IPasswordResetTokenRepository

```csharp
public interface IPasswordResetTokenRepository
{
    Task<PasswordResetToken> GetByTokenHashAsync(string tokenHash);
    Task AddAsync(PasswordResetToken token);
    Task MarkUsedAsync(long id);
}
```

---

## 23. Cau hinh

### 23.1 JwtConfiguration

```json
{
    "Jwt": {
        "SecretKey": "<env:JWT_SECRET_KEY>",
        "Issuer": "Edumy.AuthenticationModule",
        "Audience": "Edumy.API",
        "AccessTokenExpirationMinutes": 15,
        "RefreshTokenExpirationDays": 7,
        "ClockSkewMinutes": 5
    }
}
```

| Thuoc tinh                   | Kieu   | Mo ta                                                |
| ---------------------------- | ------ | ---------------------------------------------------- |
| SecretKey                    | string | HMAC-SHA256 signing key (toi thieu 32 bytes, base64) |
| Issuer                       | string | Gia tri claim JWT `iss`                              |
| Audience                     | string | Gia tri claim JWT `aud`                              |
| AccessTokenExpirationMinutes | int    | Thoi gian song cua Access Token (phut)               |
| RefreshTokenExpirationDays   | int    | Thoi gian song cua Refresh Token (ngay)              |
| ClockSkewMinutes             | int    | Do lech clock cho phep khi xac thuc token            |

### 23.2 GoogleOAuthConfiguration

```json
{
    "GoogleOAuth": {
        "ClientId": "<env:GOOGLE_CLIENT_ID>",
        "ClientSecret": "<env:GOOGLE_CLIENT_SECRET>",
        "TokenEndpoint": "https://oauth2.googleapis.com/token",
        "UserInfoEndpoint": "https://www.googleapis.com/oauth2/v3/userinfo",
        "PublicKeysEndpoint": "https://www.googleapis.com/oauth2/v3/certs"
    }
}
```

| Thuoc tinh         | Kieu   | Mo ta                                    |
| ------------------ | ------ | ---------------------------------------- |
| ClientId           | string | Google OAuth client ID                   |
| ClientSecret       | string | Google OAuth client secret               |
| TokenEndpoint      | string | Endpoint trao doi token                  |
| UserInfoEndpoint   | string | Endpoint thong tin nguoi dung (du phong) |
| PublicKeysEndpoint | string | Endpoint JWKS de xac thuc ID token       |

### 23.3 SmtpConfiguration

```json
{
    "Smtp": {
        "Host": "<env:SMTP_HOST>",
        "Port": 587,
        "Username": "<env:SMTP_USERNAME>",
        "Password": "<env:SMTP_PASSWORD>",
        "FromEmail": "noreply@edumy.com",
        "FromName": "Edumy",
        "UseSsl": true,
        "EnableEmail": true
    }
}
```

### 23.4 SecurityConfiguration  

```json
{
    "Security": {
        "MaxFailedAccessAttempts": 5,
        "DefaultLockoutMinutes": 15,
        "EmailVerificationExpiryHours": 24,
        "PasswordResetExpiryMinutes": 15,
        "RequireEmailVerification": true
    }
}
```

| Thuoc tinh                   | Kieu | Mac dinh | Mo ta                                         |
| ---------------------------- | ---- | -------- | --------------------------------------------- |
| MaxFailedAccessAttempts      | int  | 5        | So lan thu that bai truoc khi khoa (Identity) |
| DefaultLockoutMinutes        | int  | 15       | Thoi gian khoa ban dau                        |
| EmailVerificationExpiryHours | int  | 24       | Thoi gian het han token xac thuc              |
| PasswordResetExpiryMinutes   | int  | 15       | Thoi gian het han token dat lai               |
| RequireEmailVerification     | bool | true     | Chan dang nhap neu email chua xac thuc        |

---

## 24. Best Practices

### 24.1 OWASP Authentication Cheat Sheet

- Su dung ASP.NET Core Identity (tuan thu OWASP password storage)
- Tra ve thong bao loi chung chung (khong tiet lo truong nao sai)
- Identity tu xu ly account lockout
- Bat buoc HTTPS cho tat ca Endpoint authentication
- He thong stateless, khong co Session phia Server

### 24.2 JWT Best Practices

- Access Token co thoi gian song ngan (15 phut)
- Refresh Token chi de lay Access Token moi (stateless)
- Ky bang thuat toan manh (HS256)
- Xac thuc tat ca claims tren moi Request
- Khong bao gio chua du lieu nhay cam trong JWT Payload

### 24.3 Clean Architecture Rules

- Controller chi xu ly cac van de HTTP (khong bao gio chua business logic)
- Services chua tat ca quy tac nghiep vu
- Repository chi xu ly truy cap du lieu (toi thieu)
- DTOs tach biet voi Entities
- Su dung Interface cho tat ca dependencies

### 24.4 Nguyen tac SOLID

| Nguyen tac            | Ap dung                                                                   |
| --------------------- | ------------------------------------------------------------------------- |
| Single Responsibility | Moi Service class co mot trach nhiem duy nhat                             |
| Open/Closed           | Services mo de mo rong qua DI, dong de sua doi                            |
| Liskov Substitution   | Interface duoc thiet ke de bat ky implementation nao cung co the thay the |
| Interface Segregation | Interface nho, tap trung (IAuthenticationService, IUserService)           |
| Dependency Inversion  | Service cap cao phu thuoc vao abstraction (UserManager, SignInManager)    |

### 24.5 Localization

- Tat ca thong bao huong toi nguoi dung su dung `IStringLocalizer<T>`
- Ma loi khong phu thuoc vao ngon ngu (vd: `AUTH_INVALID_CREDENTIALS`)
- Mau email ho tro vi/en voi ma hoa phu hop
- File Resource duoc to chuc theo Controller

### 24.6 Thuc tien Bao mat

- Mat khau KHONG BAO GIO duoc ghi log duoi bat ky hinh thuc nao (Identity tu xu ly)
- Token KHONG BAO GIO duoc ghi log
- Gioi han toc do tren tat ca Endpoint authentication
- CORS duoc cau hinh cho cac origin cu the
- Secrets duoc luu trong bien moi truong hoac Key Vault

### 24.7 Chien luoc Kiem thu

| Loai kiem thu     | Pham vi                                   | Framework                     |
| ----------------- | ----------------------------------------- | ----------------------------- |
| Unit tests        | Services, Validators, Helpers             | xUnit + Moq                   |
| Integration tests | Identity + Repository voi DB kiem thu     | xUnit + Testcontainers        |
| API tests         | Toan bo vong doi Request/Response         | xUnit + WebApplicationFactory |
| Security tests    | Authentication bypass, token manipulation | OWASP ZAP                     |

---

> **Ket thuc tai lieu**
