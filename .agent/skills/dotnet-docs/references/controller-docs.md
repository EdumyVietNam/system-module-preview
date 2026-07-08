# Hướng dẫn viết Controller Documentation

## Format chuẩn

```markdown
# {ControllerName}

## Overview
Mô tả controller này làm gì.

## Base Route
`api/{ControllerName}`

## Authentication
- [ ] Yêu cầu JWT Bearer token
- [ ] Public (AllowAnonymous)

## Response Envelope
Tất cả response được wrap trong `ResultModel` format.

## Quick Start
```bash
curl -X POST https://localhost:5001/api/{Controller}/Login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test@123"}'
```

## Use Cases
| Use Case | Endpoint | Method | Description |
|----------|----------|--------|-------------|
| Đăng nhập | /api/Auth/Login | POST | ... |

## Endpoint Reference

### POST /api/Auth/Login
**Request:**
```json
{
  "email": "string",
  "password": "string"
}
```

**Response (200):**
```json
{
  "success": true,
  "data": {
    "userId": "string",
    "accessToken": "string",
    "refreshToken": "string",
    "expiresIn": 900
  }
}
```

**Error Response (400):**
```json
{
  "success": false,
  "error": "Invalid login information"
}
```

## Error Handling
| HTTP Status | Condition |
|-------------|-----------|
| 400 | Invalid credentials, validation errors |
| 401 | Missing/invalid JWT |
| 500 | Internal server error |

## Business Rules
- Mỗi email chỉ đăng ký một tài khoản
- Refresh token bị disable khi login mới

## Notes for Frontend
- Lưu access token và refresh token an toàn
- Gọi refresh token khi access token sắp hết hạn

## TODO
- [ ] Thêm rate limiting
```
