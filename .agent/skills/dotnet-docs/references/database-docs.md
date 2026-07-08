# Hướng dẫn viết Database Documentation

## Format chuẩn

```markdown
# {TableOrEntityName}

## Overview
Mô tả bảng/entity này dùng để làm gì.

## Table Mapping
| Entity | Table | Schema |
|--------|-------|--------|
| `ApplicationUser` | `AspNetUsers` | Identity default |

## Columns

### Identity Columns (kế thừa từ IdentityUser)
| Column | Type | Required | Default | Notes |
|--------|------|----------|---------|-------|
| Id | string (PK) | Yes | Auto | GUID |
| UserName | string | No | null | |
| Email | string | No | null | |
| EmailConfirmed | bool | No | false | |
| PasswordHash | string | No | null | |

### Custom Columns
| Column | Type | Required | Default | Notes |
|--------|------|----------|---------|-------|
| FullName | string | No | "Guest" | |
| GoogleId | string | No | null | Unique index |
| CreatedAt | DateTime | No | DateTime.Now | |
| Status | int | No | 1 | GeneralStatus enum |

## Keys and Relationships
- PK: Id (string, GUID)
- FK: UserActionTokens.UserId → AspNetUsers.Id
- Index: IX_AspNetUsers_GoogleId (Unique)

## Lifecycle / Status
- CreatedAt set on INSERT
- UpdatedAt set on UPDATE (via SaveChangesAsync override)
- Status = 1 (Active), 0 (InActive), -1 (Deleted)
- Soft delete: HasQueryFilter loại trừ Status = -1

## Used By
- AuthController, UserController, GoogleController
- AuthenticationService, UserService, TokenService

## Notes
- Không xóa vật lý — soft-delete qua Status field
- GoogleId unique index đảm bảo 1 Google account = 1 user
