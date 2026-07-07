# Thiet ke Module SystemManagement

> **Phien ban:** 1.0.0
> **Trang thai:** Ban nhap
> **Cap nhat lan cuoi:** 2026-07-07

## Muc luc

1. [Gioi thieu](#1-gioi-thieu)
2. [Cong nghe su dung](#2-cong-nghe-su-dung)
3. [Tong quan kien truc](#3-tong-quan-kien-truc)
4. [Thiet ke Database](#4-thiet-ke-database)
5. [Thiet ke API](#5-thiet-ke-api)
6. [Thiet ke thu muc](#6-thiet-ke-thu-muc)
7. [Cau hinh](#7-cau-hinh)

---

## 1. Gioi thieu

Module SystemManagement cung cap he thong quan ly he thong cho nen tang Edumy.

---

## 2. Cong nghe su dung

| Thanh phan | Cong nghe | Phien ban |
|------------|-----------|-----------|
| Runtime | .NET | 8.0 |
| Framework | ASP.NET Core | 8.0 |
| Ngon ngu | C# | 12.0 |
| Database | MySQL | 8.0+ |
| ORM | EF Core | Qua Pomelo |

---

## 3. Tong quan kien truc

### 3.1 Cac lop Clean Architecture

```
Presentation.SystemManagement.API
Presentation.Extensions
Presentation.Services
Presentation.Repository
Presentation.Context
Presentation.Models
Presentation.Common
CommonLibrary
```

---

## 4. Thiet ke Database

### 4.1 Cac bang

Module SystemManagement su dung chung database `lxctpfwi_edumy_master` voi cac module khac.

---

## 5. Thiet ke API

### 5.1 Cau hinh co ban

| Thuoc tinh | Gia tri |
|------------|---------|
| Base URL | `/api/system` |
| Content-Type | `application/json` |
| Response Envelope | `ResultModel` |
| Authentication | Bearer JWT |

---

## 6. Thiet ke thu muc

Cau truc thu muc tuan theo chuan chung cua he thong Edumy.

---

## 7. Cau hinh

Tham khao `docs/rules/` va `docs/techs/` de biet chi tiet.
