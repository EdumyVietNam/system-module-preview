# Hướng dẫn viết Module Documentation

## Format chuẩn

```markdown
# {Module Name}

## Overview
Mô tả ngắn gọn module này làm gì, thuộc hệ thống nào.

## Scope
Phạm vi chức năng của module — những gì module này bao gồm và không bao gồm.

## Main Flow
Luồng chính của module (dạng bullet points hoặc sequence diagram text).

## Controllers
Danh sách controllers trong module, route, mô tả ngắn.

## Data Model
Các entity chính, mối quan hệ, bảng database.

## Business Rules
Các quy tắc nghiệp vụ quan trọng.

## Integration Notes
Module này tích hợp với module nào khác, gọi API gì.

## Notes for Frontend / QA
Lưu ý cho frontend developers và QA testers.

## TODO
Các chức năng chưa hoàn thiện.
```

## Ví dụ

```markdown
# Authentication Module

## Overview
Module xác thực người dùng cho nền tảng EDUMY. Chịu trách nhiệm đăng ký, đăng nhập,
cấp JWT, refresh token, Google SSO, quản lý phiên làm việc.

## Scope
- Đăng ký tài khoản (email + password)
- Đăng nhập (email/password, Google SSO)
- Quản lý JWT + refresh token
- Quên mật khẩu / đặt lại mật khẩu
- Phân quyền RBAC (Admin, Instructor, Student)
```
