# ExamQuestion

**Bảng:** `ExamQuestions`  
**Entity source:** [`ExamQuestion.cs`](../../../Presentation.Models/Models/Core/ExamQuestion.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Bảng nối nhiều-nhiều giữa đề thi và câu hỏi.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `ExamId` | `ExamId` | `int` | `integer` | Không | — | Đề thi liên quan. |
| `QuestionId` | `QuestionId` | `int` | `integer` | Không | — | Câu hỏi liên quan. |
| `SortOrder` | `SortOrder` | `int` | `integer` | Không | — | Thứ tự sắp xếp. |

**Primary key:** `ExamId, QuestionId`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `ExamId` | `Exams` | `Id` | `Exam` | N:1 | `Restrict` |
| `QuestionId` | `Questions` | `Id` | `Question` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_ExamQuestions_QuestionId` | `QuestionId` | Không | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
