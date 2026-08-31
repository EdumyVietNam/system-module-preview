# Authentication Module - Technical Design Document

> **Version:** 4.1.2
> **Status:** Active
> **Last Updated:** 2026-08-31
> **Owner:** Architecture Team
> **Changes:** Full rewrite to reflect actual implementation (PostgreSQL, Token revocation, Job queue, RBAC, Instructor workflow)

---

## Table of Contents

1. [Document Management](#1-document-management)
2. [Overview](#2-overview)
3. [Technology Stack](#3-technology-stack)
4. [Architecture](#4-architecture)
5. [Authentication Mechanism](#5-authentication-mechanism)
6. [Access Token Design](#6-access-token-design)
7. [Refresh Token Design](#7-refresh-token-design)
8. [Google OAuth](#8-google-oauth)
9. [Roles & Authorization](#9-roles--authorization)
10. [Database Design](#10-database-design)
11. [API Specification](#11-api-specification)
12. [Validation Rules](#12-validation-rules)
13. [Error Codes](#13-error-codes)
14. [Security](#14-security)
15. [Email Flow](#15-email-flow)
16. [State Diagrams](#16-state-diagrams)
17. [Sequence Diagrams](#17-sequence-diagrams)
18. [Project Structure](#18-project-structure)
19. [DTO Design](#19-dto-design)
20. [Entity Design](#20-entity-design)
21. [Service Design](#21-service-design)
22. [Repository Design](#22-repository-design)
23. [Configuration](#23-configuration)
24. [Background Job System](#24-background-job-system)
25. [Docker & CI/CD](#25-docker--cicd)
26. [Best Practices](#26-best-practices)
27. [Known Issues & Technical Debt](#27-known-issues--technical-debt)

---

## 1. Document Management

### 1.1 Revision History

| Version | Date       | Author       | Changes                                                               |
| ------- | ---------- | ------------ | --------------------------------------------------------------------- |
| 1.0.0   | 2026-07-02 | Architecture | Initial draft                                                         |
| 2.0.0   | 2026-07-02 | Architecture | Restructure: Identity + Stateless JWT                                 |
| 3.0.0   | 2026-07-15 | Architecture | Migrate MySQL to PostgreSQL, add UserActionToken for token management |
| 4.0.0   | 2026-08-10 | Architecture | Add RBAC, Instructor approval workflow, Job queue for email           |
| 4.1.2   | 2026-08-31 | Architecture | Full audit & documentation rewrite to match implementation            |

### 1.2 Reviewers

| Role                  | Name |
| --------------------- | ---- |
| Solution Architect    | TBD  |
| Lead Backend Engineer | TBD  |
| QA Lead               | TBD  |
| DevOps Lead           | TBD  |
| Security Officer      | TBD  |

### 1.3 Reference Documents

| Reference                        | Description                                                                    |
| -------------------------------- | ------------------------------------------------------------------------------ |
| OWASP Authentication Cheat Sheet | https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html |
| RFC 7519 - JSON Web Token        | https://datatracker.ietf.org/doc/html/rfc7519                                  |
| Google OAuth 2.0                 | https://developers.google.com/identity/protocols/oauth2                        |
| Project Architecture             | `docs/rules/Architecture.md`                                                   |
| Coding Standards                 | `docs/rules/CodingStandards.md`                                                |
| DTO Standards                    | `docs/rules/DtoStandards.md`                                                   |
| Entity Standards                 | `docs/rules/EntityStandards.md`                                                |
| API Response Format              | `docs/rules/ApiResponse.md`                                                    |
| Exception Handling               | `docs/rules/ExceptionHandling.md`                                              |
| Security Rules                   | `docs/rules/Security.md`                                                       |
| Database Rules                   | `docs/rules/Database.md`                                                       |
| Naming Convention                | `docs/rules/NamingConvention.md`                                               |

---

## 2. Overview

### 2.1 Purpose

The Authentication Module provides a complete authentication and authorization system for the EDUMY education platform. It is built on **ASP.NET Core Identity** with **JWT (JSON Web Token)** stateless authentication, **PostgreSQL** for persistent token management, **Google OAuth 2.0** SSO, **RBAC** with 4 roles, and an **instructor approval workflow**.

### 2.2 Scope

This document covers the full technical design of the Authentication Module:

- JWT Authentication with Access Token + Refresh Token
- ASP.NET Core Identity for user, role, and password hashing management
- **Token persistence via `UserActionTokens` table** (refresh token tracking, revocation)
- User registration with email activation flow
- Login with account status checks and lockout
- Google OAuth 2.0 SSO integration
- Password management (forgot, reset, change)
- **RBAC with 4 roles**: Admin, Maintainer, Instructor, User
- **Instructor approval workflow** (request, approve/reject)
- **Background email processing** via Channel-based job queue
- Localization (Vietnamese + English)
- Rate limiting per endpoint
- Swagger/OpenAPI documentation
- Docker containerization
- GitHub Actions CI/CD

### 2.3 Out of Scope

- OAuth providers other than Google (Facebook, Apple, etc.)
- Multi-Factor Authentication (MFA) - future enhancement
- OAuth 2.0 authorization code flow for third-party apps
- OpenID Connect discovery endpoints
- User profile management beyond authentication (handled by other modules)

### 2.4 Design Goals

| Goal            | Description                                                           |
| --------------- | --------------------------------------------------------------------- |
| Security        | OWASP compliance, JWT best practices, ASP.NET Core Identity security  |
| Statefulness    | **Refresh tokens tracked in DB** for revocation and security auditing |
| Maintainability | Clean Architecture, SOLID principles, Identity reduces boilerplate    |
| Localization    | Full Vietnamese + English support for all auth messages               |
| Simplicity      | Minimal entities, tables, services - easy to maintain and extend      |
| Extensibility   | Easy to add OAuth providers, policies, and auth methods               |
| Observability   | Job queue with progress tracking, structured logging via Serilog      |

---

## 3. Technology Stack

### 3.1 Runtime & Framework

| Component    | Technology   | Version    |
| ------------ | ------------ | ---------- |
| Runtime      | .NET         | 8.0        |
| Framework    | ASP.NET Core | 8.0        |
| Language     | C#           | 12.0       |
| Database     | PostgreSQL   | via Npgsql |
| ORM          | EF Core      | 8.0        |
| DI Container | Autofac      | 8.3        |

### 3.2 NuGet Packages

| Package                                           | Version | Purpose                            |
| ------------------------------------------------- | ------- | ---------------------------------- |
| Npgsql.EntityFrameworkCore.PostgreSQL             | 8.0.11  | PostgreSQL EF Core provider        |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.11  | ASP.NET Core Identity with EF Core |
| Microsoft.AspNetCore.Authentication.JwtBearer     | 8.0.11  | JWT Bearer authentication          |
| AutoMapper                                        | 16.1.1  | Object mapping                     |
| Autofac                                           | 8.3.0   | DI container                       |
| Autofac.Extensions.DependencyInjection            | 10.0.0  | Autofac integration                |
| FluentValidation.AspNetCore                       | 11.3.1  | Request validation (scaffolded)    |
| Google.Apis.Auth                                  | 1.75.0  | Google OAuth token verification    |
| Serilog.AspNetCore                                | 10.0.0  | Structured logging                 |
| Serilog.Sinks.Console                             | 6.1.1   | Console logging                    |
| Serilog.Sinks.File                                | 7.0.0   | File logging                       |
| Swashbuckle.AspNetCore                            | 6.6.2   | Swagger/OpenAPI                    |
| System.IdentityModel.Tokens.Jwt                   | 8.0.0   | JWT token handling                 |
| Microsoft.Extensions.Localization                 | 10.0.9  | String localization                |

### 3.3 Development Tools

| Tool                 | Purpose                                  |
| -------------------- | ---------------------------------------- |
| Swagger / Swagger UI | API documentation and testing            |
| Serilog              | Structured logging to console and file   |
| FluentValidation     | Request validation (not yet implemented) |
| AutoMapper           | Entity-to-DTO mapping                    |
| Autofac              | DI with assembly scanning                |
| GitHub Actions       | CI/CD pipelines                          |
| Docker               | Containerization (Alpine-based)          |

---

## 4. Architecture

### 4.1 Clean Architecture Layers

```
Presentation.Authentication.API
├── Controllers (Auth, Google, Permission, User)
├── Program.cs (startup, middleware pipeline)
├── Resources (.resx localization files)
├── appsettings.json (configuration)
│
Presentation.Extensions
├── AutofacModules (DI registration)
├── AutoMapper (mapping profiles)
├── Middlewares (exception filter, response wrapper)
├── Exceptions (custom exception types)
│
Presentation.Services
├── Interfaces (service contracts)
├── Services (business logic implementations)
├── Jobs (background job system)
│
Presentation.Repository
├── Interfaces (repository contracts)
├── Repositories (data access implementations)
│
Presentation.Context
├── ApplicationDbContext (EF Core + Identity)
├── DTOs (request/response models)
├── ViewModels (API view models)
│
Presentation.Models
├── Entities (ApplicationUser, UserActionToken, etc.)
├── Configurations (strongly-typed config classes)
├── Enums
│
Presentation.Common
├── Constants
├── Helpers
├── Jobs (job interfaces and messages)
├── Templates (HTML email templates)
│
CommonLibrary
└── Standalone shared utilities
```

### 4.2 Dependency Flow

```
API ──────────────────────────────────────────────────┐
│                                                     │
├──> Extensions ──> Context ──> Models ──> Common     │
│        │                │                           │
│        ├──> Repository ─┘                           │
│        ├──> Services ──> Repository                 │
│        │          │         │                       │
│        │          └─────────┘                       │
│        ├──> Models                                  │
│        └──> Common                                  │
└──> (direct references to all layers)
```

**Rules:**

- API references all projects (composition root)
- Services NEVER reference API
- Repository NEVER references Services
- Models NEVER reference Context, Repository, or Services
- Common and Models have NO internal project dependencies

### 4.3 Module Position in Project

```
Presentation.Authentication.API/Controllers/
├── AuthController.cs           # Core auth endpoints (693 lines)
├── GoogleController.cs         # Google OAuth (251 lines)
├── PermissionContoller.cs      # Role CRUD + Instructor approval (300 lines)
├── UserController.cs           # User management (140 lines)
└── WeatherForecastController.cs # Template placeholder

Presentation.Services/
├── Interfaces/
│   ├── IAuthenticationService.cs
│   ├── ItokenService.cs
│   ├── IUserService.cs
│   ├── IEmailService.cs
│   ├── IInstructorRequestService.cs
│   └── IUserDocumentService.cs
├── Services/
│   ├── AuthenticationService.cs    # JWT generation, token management
│   ├── TokenService.cs             # UserActionToken CRUD
│   ├── UserService.cs              # User entity operations
│   ├── EmailService.cs             # SMTP email sending
│   └── InstructorRequestService.cs
├── Jobs/
│   ├── JobBuffer.cs                # Channel-based bounded buffer
│   ├── JobConsumerService.cs       # BackgroundService consumer
│   ├── JobPublisher.cs             # Job publisher
│   ├── JobProgressTracker.cs       # Job status tracking
│   └── Handlers/
│       └── EmailJobHandler.cs      # Email job handler

Presentation.Repository/
├── Interfaces/
│   ├── IUserRepository.cs
│   ├── IUserActionTokenRepository.cs
│   ├── IInstructorRequestRepository.cs
│   └── IUserDocumentRepository.cs
└── Repositories/
    ├── UserRepository.cs
    ├── UserActionTokenRepository.cs
    ├── InstructorRequestRepository.cs
    └── UserDocumentRepository.cs

Presentation.Context/
├── CoreDBModelContext/
│   └── ApplicationDbContext.cs     # IdentityDbContext<ApplicationUser>
├── DTOs/Auth/                      # Auth request/response DTOs
├── DTOs/InstructorRequest/
├── DTOs/Pagination/
├── DTOs/Role/
└── ViewModels/                     # API view models

Presentation.Models/
├── BaseEntity.cs                   # Base entity (Id, Code, Name, Status, etc.)
├── Models/
│   ├── ApplicationUser.cs          # Extends IdentityUser
│   ├── UserActionToken.cs          # Token storage (refresh, reset, activate)
│   ├── InstructorRequest.cs
│   └── UserDocument.cs
└── Configurations/
    ├── JwtConfiguration.cs
    ├── GoogleOAuthConfiguration.cs
    ├── SmtpConfiguration.cs
    ├── SecurityConfiguration.cs
    └── RateLimitConfiguration.cs

Presentation.Common/
├── Constants/                      # GeneralConstant, EnumExtension, etc.
├── Helpers/                        # TemplateHelper
├── Jobs/                           # Job interfaces and messages
└── Templates/                      # HTML email templates
```

---

## 5. Authentication Mechanism

### 5.1 Overview

The system uses **ASP.NET Core Identity** for user/role management and password hashing, combined with **JWT (JSON Web Token)** for stateless API authentication. Unlike pure stateless designs, **refresh tokens are persisted in the database** (`UserActionTokens` table) to enable revocation and security auditing.

| Component      | Storage                 | Purpose                         |
| -------------- | ----------------------- | ------------------------------- |
| Access Token   | Client memory/HTTP-only | API authorization (short-lived) |
| Refresh Token  | DB (`UserActionTokens`) | Obtain new Access Tokens        |
| Reset Token    | DB (`UserActionTokens`) | Password reset via email        |
| Activate Token | DB (`UserActionTokens`) | Account activation via email    |

### 5.2 Why Two Tokens

1. **Breach containment**: Access Token has a short lifetime (15 minutes). If stolen, damage is limited.
2. **Refresh capability**: Refresh Token allows obtaining new Access Tokens without re-login.
3. **Revocability**: Refresh tokens are tracked in DB, enabling forced logout and security auditing.
4. **Token rotation**: Login invalidates all previous refresh tokens for the user.

### 5.3 General Authentication Flow

```
Client                  API                    Identity              Database
  |                      |                       |                     |
  |  1. Login Request    |                       |                     |
  |--------------------->|                       |                     |
  |                      |  2. Validate via      |                     |
  |                      |     Identity          |                     |
  |                      |  3. Disable old       |                     |
  |                      |     refresh tokens    |------------------->|
  |                      |  4. Generate tokens   |                     |
  |                      |  5. Store refresh     |------------------->|
  |  6. Access + Refresh |     token hash        |                     |
  |<---------------------|                       |                     |
  |                      |                       |                     |
  |  7. API Request      |                       |                     |
  |  (Bearer Access)     |                       |                     |
  |--------------------->|                       |                     |
  |                      |  8. Validate JWT      |                     |
  |  9. Response         |                       |                     |
  |<---------------------|                       |                     |
  |                      |                       |                     |
  |  10. Access Expired  |                       |                     |
  |  11. Refresh Request |                       |                     |
  |--------------------->|                       |                     |
  |                      |  12. Validate hash    |                     |
  |                      |     in DB             |------------------->|
  |                      |  13. Generate new     |                     |
  |  14. New Access Token|     access token      |                     |
  |<---------------------|                       |                     |
```

---

## 6. Access Token Design

### 6.1 Token Structure

| Property          | Value                                           |
| ----------------- | ----------------------------------------------- |
| Format            | JWT (JSON Web Token)                            |
| Signing Algorithm | HMAC-SHA256 (HS256)                             |
| Issuer            | `Edumy.AuthenticationModule`                    |
| Audience          | `Edumy.API`                                     |
| Lifetime          | 15 minutes (configurable)                       |
| Transport         | HTTP Authorization header (Bearer scheme)       |
| Storage           | Client memory (NOT localStorage/sessionStorage) |

### 6.2 JWT Claims

| Claim              | Type   | Example                      | Description                            |
| ------------------ | ------ | ---------------------------- | -------------------------------------- |
| `sub` (subject)    | string | `a1b2c3d4-e5f6-...`          | User ID (ASP.NET Identity GUID)        |
| `jti` (JWT ID)     | string | `unique-token-id`            | Unique token identifier                |
| `iat` (issued at)  | number | `1700000000`                 | Token issuance time (Unix timestamp)   |
| `exp` (expiration) | number | `1700000900`                 | Token expiration time (Unix timestamp) |
| `iss` (issuer)     | string | `Edumy.AuthenticationModule` | Token issuer                           |
| `aud` (audience)   | string | `Edumy.API`                  | Token audience                         |
| `role`             | string | `Admin`                      | User role (from Identity)              |

### 6.3 Token Generation (AuthController)

```csharp
// From AuthenticationService.cs
public async Task<TokenResult> GenerateAccessTokenAsync(string userId)
{
    var user = await _userManager.FindByIdAsync(userId);
    var roles = await _userManager.GetRolesAsync(user);

    var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, userId),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(JwtRegisteredClaimNames.Iat,
            DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
            ClaimValueTypes.Integer64)
    };

    foreach (var role in roles)
    {
        claims.Add(new Claim(ClaimTypes.Role, role));
    }

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtConfig.SecretKey));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: _jwtConfig.Issuer,
        audience: _jwtConfig.Audience,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(_jwtConfig.AccessTokenExpirationMinutes),
        signingCredentials: creds);

    return new TokenResult
    {
        UserId = userId,
        AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
        ExpiresIn = (int)TimeSpan.FromMinutes(_jwtConfig.AccessTokenExpirationMinutes).TotalSeconds
    };
}
```

### 6.4 Token Validation

On every authenticated request, the API verifies:

1. **Signature** - Token must be signed with the server's secret key
2. **Issuer** - Must match configured issuer
3. **Audience** - Must match configured audience
4. **Expiration** - Token must not be expired (with configurable clock skew)
5. **Algorithm** - Only HS256 accepted; `none` algorithm rejected

---

## 7. Refresh Token Design

### 7.1 Design Principles

| Principle     | Implementation                                          |
| ------------- | ------------------------------------------------------- |
| **Persisted** | Token hash stored in `UserActionTokens` table           |
| **Hashed**    | SHA-256 hash stored, never plaintext                    |
| **Revocable** | Login invalidates all previous tokens for the user      |
| **Opaque**    | URL-safe Base64 random string, not a JWT                |
| **Tracked**   | Each token has UserId, Type, ExpiresAt, UsedAt metadata |

### 7.2 Token Generation

```csharp
public string GenerateRefreshToken()
{
    var tokenBytes = RandomNumberGenerator.GetBytes(32);
    return Convert.ToBase64String(tokenBytes)
        .Replace("+", "-")
        .Replace("/", "_")
        .Replace("=", "");
}

public string ComputeRefreshTokenHash(string token)
{
    using var sha256 = SHA256.Create();
    var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(token));
    return Convert.ToBase64String(bytes);
}
```

- 32 bytes (256 bits) of random data
- URL-safe Base64 encoding
- Result: ~43 character string
- **Stored as SHA-256 hash** in database

### 7.3 Token Flow

1. On login, **all existing refresh tokens** for the user are marked `InActive`
2. New refresh token is generated, hashed, and stored in `UserActionTokens`
3. Client sends refresh token to `/auth/RefrestToken`
4. Server validates hash in DB, checks expiration and status
5. Returns new Access Token (refresh token remains valid)

### 7.4 Expiration Policy

| Parameter        | Default               | Configurable |
| ---------------- | --------------------- | ------------ |
| Lifetime         | 7 days                | Yes          |
| Expiration basis | From creation time    | -            |
| Invalidation     | Login invalidates all | -            |

### 7.5 Token Types

| Type              | Enum Value | Lifetime   | Purpose                  |
| ----------------- | ---------- | ---------- | ------------------------ |
| RefreshToken      | 0          | 7 days     | API access renewal       |
| EmailVerification | 1          | 24 hours   | Account activation       |
| PasswordReset     | 2          | 15 minutes | Password reset via email |

---

## 8. Google OAuth

### 8.1 Overview

Google OAuth 2.0 enables users to sign up and sign in with their Google account. The flow uses **Authorization Code grant type** with server-side code exchange.

### 8.2 Complete Flow

```
Client                  API                    Google                Database
  |                      |                       |                     |
  |  1. Get auth URL     |                       |                     |
  |--------------------->|                       |                     |
  |  2. Return URL       |                       |                     |
  |<---------------------|                       |                     |
  |                      |                       |                     |
  |  3. Redirect to      |                       |                     |
  |     Google OAuth     |                       |                     |
  |-------------------------------------------->|                     |
  |                      |                       |                     |
  |  4. User consents    |                       |                     |
  |<--------------------------------------------|                     |
  |                      |                       |                     |
  |  5. Auth code        |                       |                     |
  |--------------------->|                       |                     |
  |                      |                       |                     |
  |                      |  6. Exchange code     |                     |
  |                      |     for tokens        |                     |
  |                      |---------------------->|                     |
  |                      |  7. ID token +        |                     |
  |                      |     access token      |                     |
  |                      |<----------------------|                     |
  |                      |                       |                     |
  |                      |  8. Validate ID token |                     |
  |                      |     (GoogleJsonWebSignature)               |
  |                      |                       |                     |
  |                      |  9. Find or create    |                     |
  |                      |     user              |                     |
  |                      |------------------------------------------->|
  |                      |                       |                     |
  |  10. JWT tokens      |                       |                     |
  |<---------------------|                       |                     |
```

### 8.3 Frontend Flow

1. User clicks "Sign in with Google"
2. Frontend calls `GET /Google/GetGoogleAuthUrl?redirectUri=...`
3. Frontend redirects user to Google OAuth consent screen
4. User grants permission
5. Google redirects back with authorization code
6. Frontend sends code to `POST /Google/Web/Login`

### 8.4 Backend Implementation

```csharp
// GoogleController.cs - POST /Google/Web/Login
public async Task<IActionResult> Login([FromBody] GoogleLoginRequest request)
{
    // 1. Exchange auth code for tokens via Google token endpoint
    var payload = await GoogleJsonWebSignature.ValidateAsync(request.Code);

    // 2. Check existing user by GoogleId
    var user = await _userManager.FindByLoginAsync("Google", payload.Subject);

    if (user == null)
    {
        // 3. Check by email for collision
        user = await _userManager.FindByEmailAsync(payload.Email);
        if (user != null)
        {
            // Email exists but not linked to Google
            return Conflict(new { error = "AUTH_EMAIL_ALREADY_EXISTS" });
        }

        // 4. Create new user
        user = new ApplicationUser
        {
            UserName = payload.Email,
            Email = payload.Email,
            FullName = payload.Name,
            AvatarUrl = payload.Picture,
            GoogleId = payload.Subject,
            EmailConfirmed = true,
            Status = GeneralStatus.Active
        };
        await _userManager.CreateAsync(user);
        await _userManager.AddToRoleAsync(user, "User");
    }

    // 5. Generate JWT tokens
    var tokens = await _authenticationService.GenerateAccessTokenAsync(user.Id);
    return Ok(new { tokens, isNewUser = ... });
}
```

### 8.5 Email Conflict Handling

| Scenario                         | Response                                  |
| -------------------------------- | ----------------------------------------- |
| Email exists, NO GoogleId linked | `AUTH_EMAIL_ALREADY_EXISTS` with guidance |
| Email exists, SAME GoogleId      | Login success                             |
| Email exists, DIFFERENT GoogleId | `AUTH_GOOGLE_EMAIL_CONFLICT`              |
| No existing user                 | Create new user, return tokens            |

---

## 9. Roles & Authorization

### 9.1 Role Definitions

The system uses **ASP.NET Core IdentityRole** with 4 predefined roles:

| Role         | Description          | Responsibilities                                                |
| ------------ | -------------------- | --------------------------------------------------------------- |
| `Admin`      | System administrator | Full access to all features, user management, security config   |
| `Maintainer` | Content maintainer   | Manage courses, catalogs, system content; no user/security mgmt |
| `Instructor` | Course creator       | Create and manage own courses, view own student data            |
| `User`       | End user             | Access purchased/enrolled courses, manage profile               |

### 9.2 Authorization Policies

| Policy              | Requirement                           | Used On                            |
| ------------------- | ------------------------------------- | ---------------------------------- |
| `AdminOnly`         | Role = "Admin"                        | Permission CRUD, system config     |
| `AdminOrMaintainer` | Role = "Admin" OR "Maintainer"        | User listing, instructor approval  |
| `InstructorOnly`    | Role = "Instructor"                   | Instructor-specific endpoints      |
| `AdminOrInstructor` | Role = "Admin" OR "Instructor"        | Course management                  |
| **Fallback Policy** | All endpoints require auth by default | Global (except `[AllowAnonymous]`) |

### 9.3 Authorization Matrix

| Endpoint                                | Admin | Maintainer | Instructor | User | Anonymous |
| --------------------------------------- | ----- | ---------- | ---------- | ---- | --------- |
| POST /Auth/Register                     | -     | -          | -          | -    | Yes       |
| POST /Auth/Login                        | -     | -          | -          | -    | Yes       |
| GET /Auth/GetProfile                    | Yes   | Yes        | Yes        | Yes  | -         |
| POST /Auth/ForgotPassword               | -     | -          | -          | -    | Yes       |
| POST /Auth/ResetPassword                | -     | -          | -          | -    | Yes       |
| POST /Auth/Active                       | -     | -          | -          | -    | Yes       |
| POST /Auth/RefrestToken                 | -     | -          | -          | -    | Yes       |
| POST /Auth/Logout/{userId}              | -     | -          | -          | -    | Yes       |
| POST /Auth/ChangePassword               | Yes   | Yes        | Yes        | Yes  | -         |
| GET /Google/GetGoogleAuthUrl            | -     | -          | -          | -    | Yes       |
| POST /Google/Web/Login                  | -     | -          | -          | -    | Yes       |
| GET /Permission (GetActives)            | Yes   | Yes        | -          | -    | -         |
| POST /Permission (Create)               | Yes   | -          | -          | -    | -         |
| PUT /Permission (Update)                | Yes   | -          | -          | -    | -         |
| DELETE /Permission/{id}                 | Yes   | -          | -          | -    | -         |
| POST /Permission/ConfirmInstructor/{id} | Yes   | Yes        | -          | -    | -         |
| POST /Permission/RejectInstructor/{id}  | Yes   | Yes        | -          | -    | -         |
| POST /User/Pagingnation                 | Yes   | Yes        | -          | -    | -         |

### 9.4 Role Assignment Rules

- **Registration**: New users are always assigned the `User` role via `UserManager.AddToRoleAsync`
- **Admin assignment**: Only existing Admins can assign roles
- **Instructor upgrade**: Via Admin/Maintainer approval of `InstructorRequest`
- **Self-demotion**: Not permitted; users cannot remove their own roles

---

## 10. Database Design

### 10.1 Overview

- **Provider**: PostgreSQL via `Npgsql.EntityFrameworkCore.PostgreSQL`
- **Identity**: ASP.NET Core Identity (`IdentityDbContext<ApplicationUser>`)
- **Soft Delete**: Global query filter on `ApplicationUser` excluding `Status == Deleted`
- **Auto-Audit**: `SaveChangesAsync` override auto-sets `CreatedAt`/`UpdatedAt`

### 10.2 Identity Tables

| Table              | Purpose                           | Notes                                       |
| ------------------ | --------------------------------- | ------------------------------------------- |
| `AspNetUsers`      | User accounts                     | Extended by `ApplicationUser`               |
| `AspNetRoles`      | Role definitions                  | Seeded: Admin, Maintainer, Instructor, User |
| `AspNetUserRoles`  | User-Role mapping (many-to-many)  | -                                           |
| `AspNetUserClaims` | Custom claims per user            | -                                           |
| `AspNetRoleClaims` | Custom claims per role            | -                                           |
| `AspNetUserLogins` | External login providers (Google) | -                                           |
| `AspNetUserTokens` | External tokens                   | -                                           |

### 10.3 Custom Tables

| Table                                   | Purpose                                         |
| --------------------------------------- | ----------------------------------------------- |
| `UserActionTokens`                      | Refresh tokens, reset tokens, activation tokens |
| `InstructorRequests`                    | Instructor application requests                 |
| `UserDocuments`                         | Uploaded instructor documents                   |
| `CAT_InstructorApplicationRequirements` | Document requirement catalog                    |
| `CAT_Provinces`                         | Province/District/Ward lookup                   |

### 10.4 UserActionToken (Unified Token Table)

**Purpose:** Stores all token types (refresh, email verification, password reset) in a single table with a `Type` discriminator.

| Column    | Type         | Nullable | Default | Constraints       | Description                                          |
| --------- | ------------ | -------- | ------- | ----------------- | ---------------------------------------------------- |
| Id        | INT          | NO       | -       | PK, Identity      | Auto-increment ID                                    |
| Code      | VARCHAR(50)  | YES      | -       | UNIQUE            | Unique code                                          |
| UserId    | VARCHAR(255) | NO       | -       | FK -> AspNetUsers | User who owns the token                              |
| TokenHash | VARCHAR(255) | NO       | -       | UNIQUE INDEX      | SHA-256 hash of token                                |
| Email     | VARCHAR(255) | NO       | -       | -                 | Email at time of token creation                      |
| Type      | INT          | NO       | -       | -                 | 0=RefreshToken, 1=EmailVerification, 2=PasswordReset |
| ExpiresAt | TIMESTAMP    | NO       | -       | -                 | Token expiration time                                |
| UsedAt    | TIMESTAMP    | YES      | NULL    | -                 | When token was used                                  |
| Status    | INT          | NO       | 1       | -                 | 0=InActive, 1=Active, -1=Deleted                     |
| CreatedAt | TIMESTAMP    | NO       | NOW()   | -                 | Creation timestamp                                   |
| UpdatedAt | TIMESTAMP    | YES      | NULL    | -                 | Last update timestamp                                |

**Indexes:**

- `IX_UserActionTokens_TokenHash` (UNIQUE)
- `IX_UserActionTokens_UserId`
- `IX_UserActionTokens_Type`

### 10.5 ApplicationUser (Identity Extension)

Extends `IdentityUser` with custom profile fields:

| Column      | Type         | Nullable | Default | Description                            |
| ----------- | ------------ | -------- | ------- | -------------------------------------- |
| Id          | VARCHAR(255) | NO       | -       | PK (Identity GUID)                     |
| UserName    | VARCHAR(256) | YES      | -       | Username (default = Email)             |
| Email       | VARCHAR(256) | NO       | -       | Email (unique)                         |
| FullName    | VARCHAR(255) | YES      | 'Guest' | Full name                              |
| AvatarUrl   | VARCHAR(500) | YES      | NULL    | Profile picture URL                    |
| DateOfBirth | DATE         | YES      | NULL    | Date of birth                          |
| Gender      | TINYINT      | YES      | NULL    | 0=Other, 1=Male, 2=Female              |
| Address     | VARCHAR(500) | YES      | NULL    | Street address                         |
| ProvinceId  | INT          | YES      | NULL    | FK -> CAT_Provinces (ward level)       |
| GoogleId    | VARCHAR(255) | YES      | NULL    | Google OAuth subject ID (unique index) |
| LastLoginAt | TIMESTAMP    | YES      | NULL    | Last login timestamp                   |
| CreatedAt   | TIMESTAMP    | NO       | NOW()   | Account creation time                  |
| UpdatedAt   | TIMESTAMP    | YES      | NULL    | Last update time                       |
| Status      | INT          | NO       | 1       | 0=InActive, 1=Active, -1=Deleted       |

**Indexes:**

- `IX_AspNetUsers_GoogleId` (UNIQUE)
- `IX_AspNetUsers_CreatedAt`
- Global query filter: `Status != Deleted`

### 10.6 InstructorRequest

| Column        | Type         | Nullable | Default | Description                        |
| ------------- | ------------ | -------- | ------- | ---------------------------------- |
| Id            | INT          | NO       | -       | PK, Identity                       |
| UserId        | VARCHAR(255) | NO       | -       | FK -> AspNetUsers (Cascade delete) |
| RequestStatus | INT          | NO       | 0       | 0=Pending, 1=Approved, 2=Rejected  |
| Note          | TEXT         | YES      | NULL    | Admin review notes                 |
| CreatedAt     | TIMESTAMP    | NO       | NOW()   | Request creation time              |
| UpdatedAt     | TIMESTAMP    | YES      | NULL    | Last update time                   |
| Status        | INT          | NO       | 1       | Record status                      |

### 10.7 UserDocument

| Column            | Type          | Nullable | Default | Description                                            |
| ----------------- | ------------- | -------- | ------- | ------------------------------------------------------ |
| Id                | INT           | NO       | -       | PK, Identity                                           |
| UserId            | VARCHAR(255)  | NO       | -       | FK -> AspNetUsers (Cascade delete)                     |
| ApplicationTypeId | INT           | NO       | -       | FK -> CAT_InstructorApplicationRequirements (Restrict) |
| FileUrl           | VARCHAR(1000) | NO       | -       | URL to uploaded file                                   |
| FileName          | VARCHAR(255)  | NO       | -       | Original filename                                      |
| UploadedAt        | TIMESTAMP     | NO       | NOW()   | Upload timestamp                                       |

### 10.8 Entity Relationships

```
ApplicationUser (AspNetUsers)
├── 1:N UserActionTokens (refresh/reset/activation tokens)
├── 1:N InstructorRequests
├── 1:N UserDocuments
├── N:M AspNetRoles (via AspNetUserRoles)
├── N:1 CAT_Provinces (optional)
└── 1:N AspNetUserLogins (Google OAuth)

CAT_InstructorApplicationRequirements
└── 1:N UserDocuments

CAT_Provinces
├── 1:N CAT_Provinces (self-referencing: Province > District > Ward)
```

### 10.9 Seed Data

| Type  | Data                                |
| ----- | ----------------------------------- |
| Roles | Admin, Maintainer, Instructor, User |
| Admin | Pre-seeded admin user (v4.1.0+)     |

---

## 11. API Specification

### 11.1 Base Configuration

| Property          | Value                                           |
| ----------------- | ----------------------------------------------- |
| Base URL          | `authen-module/api/v2`                          |
| Content-Type      | `application/json`                              |
| Response Envelope | `ResultModel` (uniform wrapper)                 |
| Authentication    | Bearer JWT (for protected endpoints)            |
| Localization      | Header `Accept-Language` or query `?culture=vi` |
| Swagger           | `/swagger/v2/swagger.json`                      |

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
        "message": "Email hoặc mật khẩu không đúng."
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
        "errors": {
            "Email": ["Email không được để trống."]
        }
    }
}
```

### 11.3 POST /Auth/Register

Create a new user account.

| Property       | Value                   |
| -------------- | ----------------------- |
| Authentication | AllowAnonymous          |
| Rate Limit     | 3 requests / 60s per IP |

**Request Body:**

```json
{
    "firstName": "Nguyễn",
    "lastName": "Văn A",
    "email": "nguyen.van.a@example.com",
    "password": "Abc@123456",
    "dateOfBirth": "2000-01-15",
    "gender": 1,
    "wardId": 123,
    "address": "123 Đường ABC"
}
```

**Business Rules:**

- New user is created with `Status = InActive`
- Assigned role `User` via Identity
- Activation email sent via job queue (fire-and-forget)
- Returns partial tokens (user must activate email first)

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "userId": "a1b2c3d4-e5f6-...",
        "accessToken": "eyJhbGciOiJIUzI1NiIs...",
        "refreshToken": "abc123def456...",
        "expiresIn": 900
    }
}
```

**Error Responses:**

| Status | Error Code                | Condition                |
| ------ | ------------------------- | ------------------------ |
| 400    | -                         | Validation failed        |
| 409    | AUTH_EMAIL_ALREADY_EXISTS | Email already registered |

---

### 11.4 POST /Auth/Login

Authenticate user with email and password.

| Property       | Value                   |
| -------------- | ----------------------- |
| Authentication | AllowAnonymous          |
| Rate Limit     | 5 requests / 60s per IP |

**Request Body:**

```json
{
    "email": "nguyen.van.a@example.com",
    "password": "Abc@123456"
}
```

**Business Rules:**

- Checks account status: Deleted -> error, InActive -> error, LockedOut -> error
- Validates password via Identity `PasswordSignInAsync`
- On success, **invalidates all existing refresh tokens** for the user
- Stores new refresh token hash in `UserActionTokens`
- Updates `LastLoginAt`

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "userId": "a1b2c3d4-e5f6-...",
        "accessToken": "eyJhbGciOiJIUzI1NiIs...",
        "refreshToken": "abc123def456...",
        "expiresIn": 900
    }
}
```

**Error Responses:**

| Status | Error Code               | Condition                  |
| ------ | ------------------------ | -------------------------- |
| 400    | -                        | Validation failed          |
| 401    | AUTH_INVALID_CREDENTIALS | Wrong email or password    |
| 401    | AUTH_ACCOUNT_LOCKED      | Account temporarily locked |
| 401    | AUTH_ACCOUNT_INACTIVE    | Account deactivated        |

---

### 11.5 POST /Auth/RefrestToken

Obtain a new Access Token using a valid Refresh Token.

| Property       | Value                    |
| -------------- | ------------------------ |
| Authentication | AllowAnonymous           |
| Rate Limit     | 10 requests / 60s per IP |

**Request Body:**

```json
{
    "refreshToken": "abc123def456..."
}
```

**Business Rules:**

- Hashes the provided token and looks up in `UserActionTokens`
- Validates: exists, not expired, status = Active, type = RefreshToken
- Returns new Access Token only (refresh token unchanged)

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "accessToken": "eyJhbGciOiJIUzI1NiIs...",
        "refreshToken": "abc123def456...",
        "expiresIn": 900
    }
}
```

---

### 11.6 POST /Auth/Logout/{userId}

Invalidate all active refresh tokens for a user.

| Property       | Value          |
| -------------- | -------------- |
| Authentication | AllowAnonymous |

**Business Rules:**

- Sets all active `RefreshToken` type tokens for the user to `InActive`
- Client should discard stored tokens

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Đăng xuất thành công."
    }
}
```

---

### 11.7 POST /Auth/ForgotPassword

Send a password reset email.

| Property       | Value                    |
| -------------- | ------------------------ |
| Authentication | AllowAnonymous           |
| Rate Limit     | 3 requests / 120s per IP |

**Request Body:**

```json
{
    "email": "nguyen.van.a@example.com"
}
```

**Business Rules:**

- **Always returns 200** (prevents email enumeration)
- If email exists, generates JWT reset token and sends email via job queue
- Token expires after 15 minutes

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Nếu email tồn tại, bạn sẽ nhận được hướng dẫn đặt lại mật khẩu."
    }
}
```

---

### 11.8 POST /Auth/ResetPassword

Reset password using a valid token from email.

| Property       | Value                    |
| -------------- | ------------------------ |
| Authentication | AllowAnonymous           |
| Rate Limit     | 5 requests / 120s per IP |

**Request Body:**

```json
{
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "newPassword": "NewAbc@123456"
}
```

**Business Rules:**

- Validates JWT token, checks expiration and SecurityStamp claim
- Replaces password via Identity `ResetPasswordAsync`
- Updates `SecurityStamp` to invalidate all existing tokens

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "message": "Mật khẩu đã được đặt lại thành công."
    }
}
```

---

### 11.9 POST /Auth/Active

Activate account using token from email.

| Property       | Value          |
| -------------- | -------------- |
| Authentication | AllowAnonymous |

**Request Body:**

```json
{
    "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

**Business Rules:**

- Validates JWT token, checks expiration
- Sets `EmailConfirmed = true` via Identity
- Sets user `Status = Active`

---

### 11.10 POST /Auth/ChangePassword

Change password for authenticated user.

| Property       | Value                  |
| -------------- | ---------------------- |
| Authentication | Bearer JWT             |
| Authorization  | Any authenticated user |

**Request Body:**

```json
{
    "currentPassword": "Abc@123456",
    "newPassword": "NewAbc@123456"
}
```

**Business Rules:**

- Validates current password via Identity
- Changes to new password via `ChangePasswordAsync`
- Updates `SecurityStamp` to invalidate all existing tokens

---

### 11.11 GET /Auth/GetProfile

Get current user's profile.

| Property       | Value                  |
| -------------- | ---------------------- |
| Authentication | Bearer JWT             |
| Authorization  | Any authenticated user |

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "userId": "a1b2c3d4-e5f6-...",
        "email": "nguyen.van.a@example.com",
        "fullName": "Nguyễn Văn A",
        "avatarUrl": null,
        "dateOfBirth": "2000-01-15",
        "gender": 1
    }
}
```

---

### 11.12 GET /Google/GetGoogleAuthUrl

Get Google OAuth authorization URL.

| Property       | Value          |
| -------------- | -------------- |
| Authentication | AllowAnonymous |

**Query Parameters:**

| Parameter   | Type   | Required | Description           |
| ----------- | ------ | -------- | --------------------- |
| redirectUri | string | Yes      | Frontend callback URL |

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "url": "https://accounts.google.com/o/oauth2/v2/auth?..."
    }
}
```

---

### 11.13 POST /Google/Web/Login

Authenticate or register via Google OAuth.

| Property       | Value          |
| -------------- | -------------- |
| Authentication | AllowAnonymous |

**Request Body:**

```json
{
    "code": "4/0AX4XfWiS5a7q3...",
    "redirectUri": "https://app.edumy.com/auth/callback"
}
```

**Success Response (200 OK):**

```json
{
    "success": true,
    "error": "",
    "data": {
        "userId": "a1b2c3d4-e5f6-...",
        "isNewUser": false,
        "accessToken": "eyJhbGciOiJIUzI1NiIs...",
        "refreshToken": "abc123def456...",
        "expiresIn": 900
    }
}
```

---

### 11.14 GET /Permission (GetActives)

Get all active roles.

| Property       | Value             |
| -------------- | ----------------- |
| Authentication | Bearer JWT        |
| Authorization  | AdminOrMaintainer |

---

### 11.15 POST /Permission (Create)

Create a new role.

| Property       | Value      |
| -------------- | ---------- |
| Authentication | Bearer JWT |
| Authorization  | AdminOnly  |

**Request Body:**

```json
{
    "name": "NewRole"
}
```

---

### 11.16 PUT /Permission (Update)

Update a role name.

| Property       | Value      |
| -------------- | ---------- |
| Authentication | Bearer JWT |
| Authorization  | AdminOnly  |

**Request Body:**

```json
{
    "id": "role-guid",
    "name": "UpdatedRoleName"
}
```

---

### 11.17 DELETE /Permission/{id}

Delete a role (refuses if users are assigned).

| Property       | Value      |
| -------------- | ---------- |
| Authentication | Bearer JWT |
| Authorization  | AdminOnly  |

---

### 11.18 POST /Permission/ConfirmInstructor/{id}

Approve an instructor request.

| Property       | Value             |
| -------------- | ----------------- |
| Authentication | Bearer JWT        |
| Authorization  | AdminOrMaintainer |

**Business Rules:**

- Finds `InstructorRequest` by ID
- Sets `RequestStatus = Approved`
- Assigns `Instructor` role to the user via Identity
- Sends approval email via job queue

---

### 11.19 POST /Permission/RejectInstructor/{id}

Reject an instructor request.

| Property       | Value             |
| -------------- | ----------------- |
| Authentication | Bearer JWT        |
| Authorization  | AdminOrMaintainer |

**Business Rules:**

- Sets `RequestStatus = Rejected`
- Sends rejection email via job queue

---

### 11.20 POST /User/Pagingnation

Paginated user listing.

| Property       | Value             |
| -------------- | ----------------- |
| Authentication | Bearer JWT        |
| Authorization  | AdminOrMaintainer |

**Request Body:**

```json
{
    "pageNumber": 1,
    "pageSize": 10,
    "keyword": "search term",
    "sortBy": "FullName",
    "isDescending": false
}
```

---

## 12. Validation Rules

### 12.1 Password Policy

| Rule              | Value                 | Error Code               |
| ----------------- | --------------------- | ------------------------ |
| Minimum length    | 8 characters          | AUTH_PASSWORD_TOO_SHORT  |
| Maximum length    | 128 characters        | AUTH_PASSWORD_TOO_LONG   |
| Uppercase         | At least 1 [A-Z]      | AUTH_PASSWORD_NO_UPPER   |
| Lowercase         | At least 1 [a-z]      | AUTH_PASSWORD_NO_LOWER   |
| Digit             | At least 1 [0-9]      | AUTH_PASSWORD_NO_DIGIT   |
| Special character | At least 1 [!@#$%^&*] | AUTH_PASSWORD_NO_SPECIAL |

### 12.2 Email Validation

| Rule           | Value              | Error Code          |
| -------------- | ------------------ | ------------------- |
| Format         | RFC 5322 compliant | AUTH_EMAIL_INVALID  |
| Maximum length | 255 characters     | AUTH_EMAIL_TOO_LONG |

### 12.3 Rate Limiting

| Endpoint                     | Limit | Window | Scope |
| ---------------------------- | ----- | ------ | ----- |
| POST /Auth/Register          | 3     | 60s    | IP    |
| POST /Auth/Login             | 5     | 60s    | IP    |
| POST /Auth/ForgotPassword    | 3     | 120s   | IP    |
| POST /Auth/ResetPassword     | 5     | 120s   | IP    |
| POST /Auth/RefrestToken      | 10    | 60s    | IP    |
| Global (all other endpoints) | 100   | 60s    | IP    |

---

## 13. Error Codes

### 13.1 Authentication Errors

| Error Code               | HTTP | Description                |
| ------------------------ | ---- | -------------------------- |
| AUTH_INVALID_CREDENTIALS | 401  | Wrong email or password    |
| AUTH_ACCOUNT_LOCKED      | 401  | Account temporarily locked |
| AUTH_ACCOUNT_INACTIVE    | 403  | Account deactivated        |
| AUTH_EMAIL_NOT_VERIFIED  | 401  | Email not yet verified     |
| AUTH_PASSWORD_INCORRECT  | 400  | Current password incorrect |

### 13.2 Token Errors

| Error Code                 | HTTP | Description                        |
| -------------------------- | ---- | ---------------------------------- |
| AUTH_ACCESS_TOKEN_EXPIRED  | 401  | Access Token expired               |
| AUTH_ACCESS_TOKEN_INVALID  | 401  | Access Token invalid               |
| AUTH_REFRESH_TOKEN_INVALID | 401  | Refresh Token not found or invalid |
| AUTH_REFRESH_TOKEN_EXPIRED | 401  | Refresh Token expired              |

### 13.3 Registration & Email Errors

| Error Code                | HTTP | Description               |
| ------------------------- | ---- | ------------------------- |
| AUTH_EMAIL_ALREADY_EXISTS | 409  | Email already registered  |
| AUTH_EMAIL_INVALID        | 400  | Invalid email format      |
| AUTH_PASSWORD_TOO_SHORT   | 400  | Password too short        |
| AUTH_PASSWORD_TOO_LONG    | 400  | Password too long         |
| AUTH_PASSWORD_NO_UPPER    | 400  | Missing uppercase letter  |
| AUTH_PASSWORD_NO_LOWER    | 400  | Missing lowercase letter  |
| AUTH_PASSWORD_NO_DIGIT    | 400  | Missing digit             |
| AUTH_PASSWORD_NO_SPECIAL  | 400  | Missing special character |
| AUTH_PASSWORD_TOO_COMMON  | 400  | Password too common       |

### 13.4 Google OAuth Errors

| Error Code                        | HTTP | Description                            |
| --------------------------------- | ---- | -------------------------------------- |
| AUTH_GOOGLE_INVALID_TOKEN         | 401  | Google ID token invalid                |
| AUTH_GOOGLE_TOKEN_EXCHANGE_FAILED | 500  | Failed to exchange authorization code  |
| AUTH_GOOGLE_EMAIL_CONFLICT        | 409  | Email registered with different method |

---

## 14. Security

### 14.1 Password Hashing

**Algorithm:** ASP.NET Core Identity default (PBKDF2)

| Parameter   | Value                             | Rationale                       |
| ----------- | --------------------------------- | ------------------------------- |
| Algorithm   | PBKDF2 (Identity default)         | NIST standard, Microsoft-backed |
| Hash format | `AspNet.Identity.HashAlgorithmV1` | Identity managed                |
| Salt        | Auto-generated                    | Identity managed                |

### 14.2 JWT Secret Management

| Practice           | Implementation                                        |
| ------------------ | ----------------------------------------------------- |
| Key length         | Minimum 256 bits (32 bytes)                           |
| Key storage        | Environment variables or Key Vault                    |
| Algorithm          | HS256 only; reject `none` algorithm                   |
| Key in source code | NEVER in source code, config files, or source control |

### 14.3 Token Security

| Measure                | Implementation                                                   |
| ---------------------- | ---------------------------------------------------------------- |
| Access Token lifetime  | 15 minutes (short-lived)                                         |
| Refresh Token lifetime | 7 days                                                           |
| Refresh Token storage  | SHA-256 hash in DB (never plaintext)                             |
| Token revocation       | Login invalidates all previous refresh tokens                    |
| SecurityStamp update   | Password change/reset updates SecurityStamp, invalidating tokens |

### 14.4 Brute Force Protection

ASP.NET Core Identity lockout:

- `MaxFailedAccessAttempts`: 5
- `DefaultLockoutTimeSpan`: 15 minutes
- Auto-reset on successful login

### 14.5 HTTPS

- All API endpoints MUST be served over HTTPS
- HSTS header in production
- HTTP to HTTPS redirect

### 14.6 CORS

| Property          | Development                                  | Production            |
| ----------------- | -------------------------------------------- | --------------------- |
| Allowed origins   | localhost:3000, localhost:5173               | https://app.edumy.com |
| Allowed methods   | GET, POST, PUT, DELETE, OPTIONS              | Same                  |
| Allowed headers   | Authorization, Content-Type, Accept-Language | Same                  |
| Allow credentials | Yes                                          | Yes                   |

### 14.7 Sensitive Data Logging

| Data            | Policy                                        |
| --------------- | --------------------------------------------- |
| Passwords       | NEVER logged (Identity handles)               |
| JWT Tokens      | NEVER logged                                  |
| Email addresses | Logged with limited retention                 |
| Secrets         | NEVER in source code, config, Docker, or logs |

---

## 15. Email Flow

### 15.1 Email Types

| Email Type          | Trigger         | Expiry   | Template                        |
| ------------------- | --------------- | -------- | ------------------------------- |
| Account Activation  | Registration    | 24 hours | `ActiveAccount.html`            |
| Password Reset      | Forgot password | 15 min   | `ResetPassword.html`            |
| Instructor Approved | Admin approval  | -        | `ApproveInstructorRequest.html` |
| Instructor Rejected | Admin rejection | -        | `RejectInstructorRequest.html`  |

### 15.2 Background Job Architecture

Emails are sent via an in-memory Channel-based background job system:

```
Controller
    │
    ▼
IJobPublisher.PublishAsync(EmailJob)
    │
    ▼
JobBuffer (BoundedChannel, capacity: 1000)
    │
    ▼
JobConsumerService (BackgroundService)
    ├── 4 parallel consumers
    ├── Retry logic (up to 3 retries)
    └── JobProgressTracker (ConcurrentDictionary)
    │
    ▼
EmailJobHandler
    │
    ▼
EmailService.SendAsync()
    │
    ▼
System.Net.Mail.SmtpClient (SMTP)
```

### 15.3 Password Reset Flow

```
User requests password reset
    │
    ▼
Always return 200 (prevent email enumeration)
    │
    ▼
Look up email in AspNetUsers
    ├── Found → Generate JWT reset token (15 min expiry)
    │           Send email via job queue
    └── Not found → Do nothing (response already sent)
```

### 15.4 Account Activation Flow

```
User registers
    │
    ▼
Create user with Status = InActive
    │
    ▼
Generate activation JWT token (24h expiry)
    │
    ▼
Send activation email via job queue
    │
    ▼
User clicks link → POST /Auth/Active
    │
    ▼
Validate token → Set EmailConfirmed = true, Status = Active
```

---

## 16. State Diagrams

### 16.1 User Account Status

```
                +-----------+
                | InActive  | (new registration, email not verified)
                +-----+-----+
                      | Email verified / Account activated
                      v
          +--------------------+
     +--->|      Active        |<-------+
     |    +---------+----------+        |
     |              |                    |
     |   Login      | Lockout expires    | Password reset /
     |   failure    |                    | Change password
     |   (5 times)  v                    |
     |    +----------------+             |
     +----|   Locked Out   |-------------+
          +----------------+
                     |
                     | Admin action
                     v
          +--------------------+
          |     Deleted        | (soft delete, excluded by global query filter)
          +--------------------+
```

### 16.2 Token Lifecycle

```
Access Token
    ├── Created (15 min lifetime)
    ├── Used for API requests
    └── Expires → Client must use Refresh Token

Refresh Token
    ├── Created (7 days lifetime)
    ├── Stored as hash in UserActionTokens
    ├── Used to get new Access Token
    ├── Login invalidates ALL previous refresh tokens
    └── Expires → User must re-login

Reset/Activate Token
    ├── Created (15min / 24h lifetime)
    ├── Sent via email
    ├── Used once (Validated via JWT claims)
    └── Expires → Must request new one
```

---

## 17. Sequence Diagrams

### 17.1 Registration

```mermaid
sequenceDiagram
    actor Client
    participant API
    participant AuthService
    participant UserManager
    participant JobPublisher
    participant EmailService

    Client->>API: POST /Auth/Register { email, password, ... }
    API->>AuthService: RegisterAsync(request)
    AuthService->>UserManager: CreateAsync(user, password)
    UserManager-->>AuthService: IdentityResult
    AuthService->>UserManager: AddToRoleAsync(user, "User")
    AuthService->>AuthService: Generate tokens (JWT Access + Refresh)
    AuthService->>JobPublisher: PublishAsync(EmailJob)
    JobPublisher-->>AuthService: Enqueued
    AuthService-->>API: TokenResult
    API-->>Client: 200 { userId, accessToken, refreshToken, expiresIn }

    Note over JobPublisher,EmailService: Background processing
    JobPublisher->>EmailService: EmailJobHandler.HandleAsync()
    EmailService->>EmailService: Send activation email via SMTP
```

### 17.2 Login

```mermaid
sequenceDiagram
    actor Client
    participant API
    participant AuthService
    participant SignInManager
    participant UserManager
    participant TokenRepo

    Client->>API: POST /Auth/Login { email, password }
    API->>AuthService: LoginAsync(request)
    AuthService->>UserManager: FindByEmailAsync(email)
    AuthService->>SignInManager: PasswordSignInAsync(user, password)
    SignInManager-->>AuthService: SignInResult

    alt Succeeded
        AuthService->>TokenRepo: DisableAllRefreshTokensAsync(userId)
        AuthService->>AuthService: Generate tokens
        AuthService->>TokenRepo: AddAsync(refreshToken hash)
        AuthService-->>API: TokenResult
    else IsLockedOut
        AuthService-->>API: 401 AUTH_ACCOUNT_LOCKED
    else IsNotAllowed
        AuthService-->>API: 401 AUTH_ACCOUNT_INACTIVE
    else Failed
        AuthService-->>API: 401 AUTH_INVALID_CREDENTIALS
    end
    API-->>Client: Response
```

### 17.3 Token Refresh

```mermaid
sequenceDiagram
    actor Client
    participant API
    participant AuthService
    participant TokenRepo

    Client->>API: POST /Auth/RefrestToken { refreshToken }
    API->>AuthService: RefreshTokenAsync(refreshToken)
    AuthService->>AuthService: ComputeRefreshTokenHash(refreshToken)
    AuthService->>TokenRepo: GetByTokenHashAsync(hash)
    TokenRepo-->>AuthService: UserActionToken

    alt Token found, valid, Active
        AuthService->>AuthService: Generate new access token
        AuthService-->>API: TokenResult
    else Token not found
        AuthService-->>API: 401 AUTH_REFRESH_TOKEN_INVALID
    else Token expired
        AuthService-->>API: 401 AUTH_REFRESH_TOKEN_EXPIRED
    end
    API-->>Client: Response
```

### 17.4 Google OAuth Login

```mermaid
sequenceDiagram
    actor Client
    participant API
    participant GoogleAPI
    participant UserManager

    Client->>Client: Redirect to Google OAuth consent
    Client->>GoogleAPI: User authorizes
    GoogleAPI-->>Client: Authorization code
    Client->>API: POST /Google/Web/Login { code, redirectUri }

    API->>GoogleAPI: Exchange code for tokens
    GoogleAPI-->>API: id_token, access_token
    API->>API: Validate id_token (GoogleJsonWebSignature)

    API->>UserManager: FindByLoginAsync("Google", googleId)
    alt User found by GoogleId
        API->>API: Existing user, generate tokens
    else No user by GoogleId
        API->>UserManager: FindByEmailAsync(email)
        alt Email collision
            API-->>Client: 409 AUTH_EMAIL_ALREADY_EXISTS
        else No user
            API->>UserManager: CreateAsync(user)
            API->>UserManager: AddToRoleAsync(user, "User")
        end
    end

    API-->>Client: 200 { userId, isNewUser, tokens }
```

### 17.5 Forgot Password

```mermaid
sequenceDiagram
    actor Client
    participant API
    participant AuthService
    participant UserManager
    participant JobPublisher

    Client->>API: POST /Auth/ForgotPassword { email }
    API->>AuthService: ForgotPasswordAsync(email)
    AuthService->>UserManager: FindByEmailAsync(email)

    alt User found
        AuthService->>AuthService: Generate JWT reset token
        AuthService->>JobPublisher: PublishAsync(EmailJob)
    else User not found
        AuthService->>AuthService: Do nothing (prevent enumeration)
    end

    AuthService-->>API: Always return 200
    API-->>Client: 200 { message: "If email exists..." }
```

---

## 18. Project Structure

### 18.1 Presentation.Authentication.API

```
Presentation.Authentication.API/
├── Controllers/
│   ├── AuthController.cs           # Core auth endpoints
│   ├── GoogleController.cs         # Google OAuth
│   ├── PermissionContoller.cs      # Role CRUD + Instructor approval
│   ├── UserController.cs           # User management
│   └── WeatherForecastController.cs # Template placeholder
├── Resources/
│   ├── AuthController.vi.resx
│   ├── AuthController.en.resx
│   ├── PermissionController.vi.resx
│   ├── PermissionController.en.resx
│   ├── GoogleController.vi.resx
│   └── GoogleController.en.resx
├── Properties/
│   └── launchSettings.json
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
└── appsettings.Production.json
```

### 18.2 Presentation.Services

```
Presentation.Services/
├── Interfaces/
│   ├── IAuthenticationService.cs
│   ├── ItokenService.cs
│   ├── IUserService.cs
│   ├── IEmailService.cs
│   ├── IInstructorRequestService.cs
│   └── IUserDocumentService.cs
├── Services/
│   ├── AuthenticationService.cs
│   ├── TokenService.cs
│   ├── UserService.cs
│   ├── EmailService.cs
│   ├── InstructorRequestService.cs
│   └── UserDocumentService.cs
├── EntityServices.cs              # Generic base service (CRUD)
├── IEntityServices.cs
└── Jobs/
    ├── JobBuffer.cs
    ├── JobConsumerService.cs
    ├── JobPublisher.cs
    ├── JobProgressTracker.cs
    └── Handlers/
        └── EmailJobHandler.cs
```

### 18.3 Presentation.Repository

```
Presentation.Repository/
├── IRepository.cs                 # Generic repository interface
├── Repository.cs                  # Generic repository implementation
├── Interfaces/
│   ├── IUserRepository.cs
│   ├── IUserActionTokenRepository.cs
│   ├── ICatProvinceRepository.cs
│   ├── ICatInstructorApplicationRequirementRepository.cs
│   ├── IInstructorRequestRepository.cs
│   └── IUserDocumentRepository.cs
└── Repositories/
    ├── UserRepository.cs
    ├── UserActionTokenRepository.cs
    ├── CatProvinceRepository.cs
    ├── CatInstructorApplicationRequirementRepository.cs
    ├── InstructorRequestRepository.cs
    └── UserDocumentRepository.cs
```

### 18.4 Presentation.Context

```
Presentation.Context/
├── CoreDBModelContext/
│   └── ApplicationDbContext.cs
├── DTOs/
│   ├── Auth/
│   │   ├── LoginRequest.cs
│   │   ├── RegisterRequest.cs
│   │   ├── RefreshTokenRequest.cs
│   │   ├── RefreshTokenResponse.cs
│   │   ├── AuthResponse.cs
│   │   ├── ForgotPasswordRequest.cs
│   │   ├── ResetPasswordRequest.cs
│   │   ├── ChangePasswordRequest.cs
│   │   ├── TokenResult.cs
│   │   └── GoogleLoginRequest.cs
│   ├── InstructorRequest/
│   ├── Pagination/
│   ├── Role/
│   └── UserDocument/
└── ViewModels/
    ├── UserVM.cs
    ├── RoleVM.cs
    ├── JwtVM.cs
    ├── InstructorRequestVM.cs
    └── UserDocumentVM.cs
```

### 18.5 Presentation.Models

```
Presentation.Models/
├── BaseEntity.cs
├── IBaseEntity.cs
├── Models/
│   ├── ApplicationUser.cs
│   ├── UserActionToken.cs
│   ├── ResultModel.cs
│   ├── CAT_Province.cs
│   ├── CAT_InstructorApplicationRequirement.cs
│   └── Core/
│       ├── InstructorRequest.cs
│       └── UserDocument.cs
└── Configurations/
    ├── JwtConfiguration.cs
    ├── GoogleOAuthConfiguration.cs
    ├── SmtpConfiguration.cs
    ├── FrontendConfiguration.cs
    ├── RateLimitConfiguration.cs
    └── SecurityConfiguration.cs
```

### 18.6 Presentation.Common

```
Presentation.Common/
├── Constants/
│   ├── GeneralConstant.cs
│   ├── EnumExtension.cs
│   ├── CustomClaimTypes.cs
│   ├── AuthorizePolicies.cs
│   └── TemplateConstants.cs
├── Helpers/
│   └── TemplateHelper.cs
├── Jobs/
│   ├── JobBase.cs
│   ├── JobItem.cs
│   ├── JobResult.cs
│   ├── JobProgressInfo.cs
│   └── Interfaces/
│       ├── IJobHandler.cs
│       ├── IJobPublisher.cs
│       └── IJobProgressTracker.cs
├── Jobs/Messages/
│   └── EmailJob.cs
└── Templates/
    ├── ActiveAccount.html
    ├── ResetPassword.html
    ├── ApproveInstructorRequest.html
    └── RejectInstructorRequest.html
```

---

## 19. DTO Design

### 19.1 Request DTOs

#### RegisterRequest

| Field       | Type     | Nullable | Validation                           |
| ----------- | -------- | -------- | ------------------------------------ |
| FirstName   | string   | No       | Required                             |
| LastName    | string   | No       | Required                             |
| Email       | string   | No       | Required, valid email, max 256 chars |
| Password    | string   | No       | Required, 8-128 chars                |
| DateOfBirth | DateTime | Yes      | Optional                             |
| Gender      | int?     | Yes      | 0=Other, 1=Male, 2=Female            |
| WardId      | int?     | Yes      | Optional (FK -> CAT_Provinces)       |
| Address     | string   | Yes      | Optional                             |

#### LoginRequest

| Field    | Type   | Nullable | Validation            |
| -------- | ------ | -------- | --------------------- |
| Email    | string | No       | Required, valid email |
| Password | string | No       | Required              |

#### RefreshTokenRequest

| Field        | Type   | Nullable | Validation |
| ------------ | ------ | -------- | ---------- |
| RefreshToken | string | No       | Required   |

#### ForgotPasswordRequest

| Field | Type   | Nullable | Validation            |
| ----- | ------ | -------- | --------------------- |
| Email | string | No       | Required, valid email |

#### ResetPasswordRequest

| Field       | Type   | Nullable | Validation            |
| ----------- | ------ | -------- | --------------------- |
| Token       | string | No       | Required              |
| NewPassword | string | No       | Required, 8-128 chars |

#### ChangePasswordRequest

| Field           | Type   | Nullable | Validation            |
| --------------- | ------ | -------- | --------------------- |
| CurrentPassword | string | No       | Required              |
| NewPassword     | string | No       | Required, 8-128 chars |

#### GoogleLoginRequest

| Field       | Type   | Nullable | Validation |
| ----------- | ------ | -------- | ---------- |
| Code        | string | No       | Required   |
| RedirectUri | string | No       | Required   |

### 19.2 Response DTOs

#### AuthResponse / TokenResult

| Field        | Type   | Nullable | Description                      |
| ------------ | ------ | -------- | -------------------------------- |
| UserId       | string | No       | User ID                          |
| AccessToken  | string | No       | JWT Access Token                 |
| RefreshToken | string | No       | Refresh Token                    |
| ExpiresIn    | int    | No       | Access Token lifetime in seconds |

#### GoogleLoginResponse

| Field        | Type   | Nullable | Description                      |
| ------------ | ------ | -------- | -------------------------------- |
| UserId       | string | No       | User ID                          |
| IsNewUser    | bool   | No       | Whether account was just created |
| AccessToken  | string | No       | JWT Access Token                 |
| RefreshToken | string | No       | Refresh Token                    |
| ExpiresIn    | int    | No       | Access Token lifetime in seconds |

### 19.3 ViewModels

#### UserVM

| Field       | Type     | Nullable | Description         |
| ----------- | -------- | -------- | ------------------- |
| Id          | string   | No       | User ID             |
| UserName    | string   | No       | Username            |
| Email       | string   | No       | Email               |
| FullName    | string   | Yes      | Full name           |
| AvatarUrl   | string   | Yes      | Profile picture URL |
| DateOfBirth | DateTime | Yes      | Date of birth       |
| Gender      | int?     | Yes      | Gender              |

#### RoleVM

| Field | Type   | Nullable | Description |
| ----- | ------ | -------- | ----------- |
| Id    | string | No       | Role ID     |
| Name  | string | No       | Role name   |

#### InstructorRequestVM

| Field         | Type     | Nullable | Description                       |
| ------------- | -------- | -------- | --------------------------------- |
| Id            | int      | No       | Request ID                        |
| UserId        | string   | No       | User ID                           |
| FullName      | string   | Yes      | User's full name                  |
| Email         | string   | No       | User's email                      |
| RequestStatus | int      | No       | 0=Pending, 1=Approved, 2=Rejected |
| Note          | string   | Yes      | Admin notes                       |
| CreatedAt     | DateTime | No       | Request creation time             |

---

## 20. Entity Design

### 20.1 BaseEntity (Abstract)

```csharp
public abstract class BaseEntity : IBaseEntity
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
    public GeneralStatus Status { get; set; } = GeneralStatus.Active;
}
```

### 20.2 ApplicationUser

```csharp
public class ApplicationUser : IdentityUser
{
    // Profile
    public string? FullName { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public string? Address { get; set; }
    public int? ProvinceId { get; set; }

    // Authentication
    public string? GoogleId { get; set; }
    public DateTime? LastLoginAt { get; set; }

    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public GeneralStatus Status { get; set; }

    // Navigation
    public ICollection<UserActionToken> ActionTokens { get; set; }
    public ICollection<UserDocument> UserDocuments { get; set; }
    public ICollection<InstructorRequest> InstructorRequests { get; set; }
    public CAT_Province? Province { get; set; }
}
```

### 20.3 UserActionToken

```csharp
public class UserActionToken : BaseEntity
{
    public string UserId { get; set; }
    public string TokenHash { get; set; }
    public string Email { get; set; }
    public TokenType Type { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }

    public ApplicationUser User { get; set; }
}

public enum TokenType
{
    RefreshToken = 0,
    EmailVerification = 1,
    PasswordReset = 2
}
```

### 20.4 GeneralStatus Enum

```csharp
public enum GeneralStatus
{
    InActive = 0,
    Active = 1,
    Deleted = -1
}
```

---

## 21. Service Design

### 21.1 Generic Base Service

`EntityServices<T>` provides common CRUD operations for all entities:

```csharp
public class EntityServices<T> : IEntityServices<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
    Task<bool> IsDuplicateCodeAsync(string code, int? excludeId = null);
}
```

### 21.2 AuthenticationService

**Namespace:** `Presentation.Services.Services`
**File:** `AuthenticationService.cs` (156 lines)

Core authentication operations:

| Method                             | Description                            |
| ---------------------------------- | -------------------------------------- |
| `GenerateAccessTokenAsync(userId)` | Create JWT with Sub, Jti, Role claims  |
| `GenerateRefreshToken()`           | Create URL-safe Base64 random string   |
| `ComputeRefreshTokenHash(token)`   | SHA-256 hash for secure storage        |
| `GenerateResetPasswordToken(...)`  | JWT with SecurityStamp claim for reset |
| `GenerateActiveAccountToken(...)`  | JWT with longer expiry for activation  |

### 21.3 TokenService

**Namespace:** `Presentation.Services.Services`

Wraps `UserActionToken` repository operations:

| Method                                 | Description                             |
| -------------------------------------- | --------------------------------------- |
| `DisableAllRefreshTokensAsync(userId)` | Mark all user's refresh tokens InActive |
| `AddAsync(token)`                      | Store new token hash                    |
| `GetByTokenHashAsync(hash)`            | Look up token by hash                   |

### 21.4 EmailService

**Namespace:** `Presentation.Services.Services`
**File:** `EmailService.cs` (56 lines)

Synchronous SMTP email sending via `System.Net.Mail.SmtpClient`. Being supplemented by the job-based `EmailJobHandler`.

### 21.5 Job Processing System

| Component            | Description                                        |
| -------------------- | -------------------------------------------------- |
| `JobBuffer`          | BoundedChannel (capacity: 1000) for job buffering  |
| `JobPublisher`       | Publishes jobs to the channel                      |
| `JobConsumerService` | BackgroundService with 4 parallel consumers        |
| `JobProgressTracker` | Singleton ConcurrentDictionary tracking job states |
| `EmailJobHandler`    | Handles EmailJob messages via SMTP                 |

---

## 22. Repository Design

### 22.1 Generic Repository

`Repository<T>` provides common data access operations:

```csharp
public interface IRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> GetManyAsync(Expression<Func<T, bool>> predicate);
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}
```

### 22.2 Specific Repositories

| Repository                                      | Entity                               | Key Methods                       |
| ----------------------------------------------- | ------------------------------------ | --------------------------------- |
| `UserRepository`                                | ApplicationUser                      | FindByEmail, Paginate             |
| `UserActionTokenRepository`                     | UserActionToken                      | GetByTokenHash, DisableAllForUser |
| `InstructorRequestRepository`                   | InstructorRequest                    | GetByUserId, GetAll               |
| `UserDocumentRepository`                        | UserDocument                         | GetByUserId                       |
| `CatProvinceRepository`                         | CAT_Province                         | GetAll, GetById                   |
| `CatInstructorApplicationRequirementRepository` | CAT_InstructorApplicationRequirement | GetAll                            |

---

## 23. Configuration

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

### 23.2 GoogleOAuthConfiguration

```json
{
    "GoogleOAuth": {
        "Web": {
            "ClientId": "<env:GOOGLE_CLIENT_ID>",
            "ClientSecret": "<env:GOOGLE_CLIENT_SECRET>"
        },
        "TokenEndpoint": "https://oauth2.googleapis.com/token"
    }
}
```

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

### 23.5 RateLimitConfiguration

```json
{
    "RateLimit": {
        "GlobalPolicy": { "PermitLimit": 100, "Window": 60 },
        "LoginPolicy": { "PermitLimit": 5, "Window": 60 },
        "RegisterPolicy": { "PermitLimit": 3, "Window": 60 },
        "ForgotPasswordPolicy": { "PermitLimit": 3, "Window": 120 },
        "ResetPasswordPolicy": { "PermitLimit": 5, "Window": 120 },
        "RefreshTokenPolicy": { "PermitLimit": 10, "Window": 60 }
    }
}
```

### 23.6 FrontendConfiguration

```json
{
    "FrontendSettings": {
        "ResetPasswordBaseUrl": "https://app.edumy.com/auth/reset-password",
        "ActiveAccountBaseUrl": "https://app.edumy.com/auth/activate"
    }
}
```

### 23.7 Configuration Loading Order

1. `appsettings.json` (base)
2. `appsettings.{Environment}.json` (environment-specific)
3. Environment variables (`AddEnvironmentVariables()`)

---

## 24. Background Job System

### 24.1 Architecture

The project uses an in-memory Channel-based job queue for asynchronous email processing:

```
┌─────────────┐     ┌─────────────┐     ┌──────────────────────┐
│ JobPublisher │────>│  JobBuffer  │────>│ JobConsumerService   │
│             │     │ (Channel)   │     │ (BackgroundService)  │
└─────────────┘     │ Capacity:   │     │ 4 parallel consumers │
                    │ 1000 items  │     │ 3 retries            │
                    └─────────────┘     └──────────┬───────────┘
                                                   │
                                                   ▼
                                        ┌──────────────────────┐
                                        │  EmailJobHandler     │
                                        │  (IJobHandler)       │
                                        └──────────┬───────────┘
                                                   │
                                                   ▼
                                        ┌──────────────────────┐
                                        │  EmailService        │
                                        │  (SMTP)              │
                                        └──────────────────────┘
```

### 24.2 Job Progress Tracking

`JobProgressTracker` is a singleton that tracks job status via `ConcurrentDictionary`:

| Status     | Description                  |
| ---------- | ---------------------------- |
| Queued     | Job is in the buffer         |
| Processing | Job is being handled         |
| Completed  | Job finished successfully    |
| Failed     | Job failed after all retries |

### 24.3 DI Registration (Autofac)

```csharp
// ServicesModule.cs
builder.RegisterType<JobBuffer>().SingleInstance();
builder.RegisterType<JobPublisher>().As<IJobPublisher>().SingleInstance();
builder.RegisterType<JobProgressTracker>().As<IJobProgressTracker>().SingleInstance();
builder.RegisterType<JobConsumerService>().As<IHostedService>().SingleInstance();
builder.RegisterType<EmailJobHandler>().As<IJobHandler<EmailJob>>();
```

---

## 25. Docker & CI/CD

### 25.1 Dockerfile

Multi-stage Alpine-based build:

```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
# ... restore, build, publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine
RUN adduser -D -u 1001 appuser
USER appuser
EXPOSE 5083
HEALTHCHECK --interval=30s CMD curl -f http://localhost:5083/health || exit 1
ENTRYPOINT ["dotnet", "Presentation.Authentication.API.dll"]
```

### 25.2 CI/CD Workflows

| Workflow                  | Trigger            | Purpose                                        |
| ------------------------- | ------------------ | ---------------------------------------------- |
| `ci.yaml`                 | Push/PR to main    | Build, format check, publish, upload artifacts |
| `docker-build.yml`        | Release published  | Build multi-arch Docker, push to GHCR          |
| `release-please.yaml`     | CI success on main | Automated release-please PR + Telegram notify  |
| `pr-telegram-notify.yaml` | PR events          | Telegram notifications for PR lifecycle        |

### 25.3 Health Check

- **Endpoint:** `GET /health`
- **Authentication:** Anonymous
- **Used by:** Docker HEALTHCHECK, load balancers

---

## 26. Best Practices

### 26.1 OWASP Compliance

- ASP.NET Core Identity for password storage (PBKDF2)
- Generic error messages (no email enumeration)
- Identity lockout for brute force protection
- HTTPS required for all endpoints
- Stateless token design with DB-backed refresh tokens

### 26.2 JWT Best Practices

- Short-lived Access Tokens (15 min)
- Refresh tokens tracked in DB for revocation
- HS256 signing with secure key
- All claims validated on every request
- No sensitive data in JWT payload

### 26.3 Clean Architecture

- Controllers handle only HTTP concerns (no business logic)
- Services contain all business rules
- Repository handles data access only
- DTOs separated from Entities
- Interfaces for all dependencies

### 26.4 SOLID Principles

| Principle             | Application                                                      |
| --------------------- | ---------------------------------------------------------------- |
| Single Responsibility | Each service class has one responsibility                        |
| Open/Closed           | Services extensible via DI, closed for modification              |
| Liskov Substitution   | Interface implementations are interchangeable                    |
| Interface Segregation | Small, focused interfaces (IAuthenticationService, IUserService) |
| Dependency Inversion  | High-level modules depend on abstractions                        |

### 26.5 Localization

- All user-facing messages use `IStringLocalizer<T>`
- Error codes are language-independent (e.g., `AUTH_INVALID_CREDENTIALS`)
- Email templates support vi/en via HTML files
- Resource files organized by controller

### 26.6 Testing Strategy

| Test Type         | Scope                           | Framework                     |
| ----------------- | ------------------------------- | ----------------------------- |
| Unit tests        | Services, Validators, Helpers   | xUnit + Moq                   |
| Integration tests | Identity + Repository with DB   | xUnit + Testcontainers        |
| API tests         | Full request/response cycle     | xUnit + WebApplicationFactory |
| Security tests    | Auth bypass, token manipulation | OWASP ZAP                     |

> **Note:** Test project is scaffolded but tests are not yet implemented.

---

## 27. Known Issues & Technical Debt

### 27.1 Bugs

| Issue                                                      | Severity | Location                         |
| ---------------------------------------------------------- | -------- | -------------------------------- |
| Typo: `RefrestToken` (should be `RefreshToken`)            | Medium   | `AuthController.cs` endpoint     |
| Typo: `PermissionContoller.cs` (missing 'r')               | Low      | Filename                         |
| `HandleNotFoundException` throws `NotImplementedException` | High     | `ApiExceptionFilterAttribute.cs` |

### 27.2 Technical Debt

| Item                                             | Priority | Notes                                         |
| ------------------------------------------------ | -------- | --------------------------------------------- |
| No FluentValidation validators implemented       | High     | Package referenced but unused                 |
| No unit/integration tests                        | High     | Test project scaffolded but empty             |
| `.env` file contains real secrets                | Critical | Should be in .gitignore, not committed        |
| `appsettings.Development.json` has real creds    | High     | Should use User Secrets or env vars           |
| `WeatherForecastController` placeholder          | Low      | Should be removed                             |
| Empty `Class1.cs` files in multiple projects     | Low      | Scaffolding leftovers, should be removed      |
| User soft delete commented out                   | Medium   | `UserController.Delete` not implemented       |
| No `[Required]` or validation attributes on DTOs | Medium   | Relies on manual controller checks            |
| CORS policy allows any origin in development     | Low      | Should be restricted to specific origins      |
| `EmailService` uses synchronous `SmtpClient`     | Medium   | Being replaced by job queue but still present |

### 27.3 Recommended Improvements

1. **Implement FluentValidation** for all DTOs
2. **Write unit tests** for AuthenticationService, TokenService
3. **Write integration tests** for all API endpoints
4. **Remove secrets** from source control (use User Secrets, Azure Key Vault)
5. **Fix typos** in endpoint names and filenames
6. **Implement NotFoundException handler** properly
7. **Add `[Required]` attributes** to all DTOs
8. **Remove placeholder code** (WeatherForecast, Class1.cs)
9. **Complete user management** (soft delete, bulk operations)
10. **Add structured logging** for security events (login attempts, token operations)

---

> **End of Document**
