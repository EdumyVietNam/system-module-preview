# AiReindexJob

**Bảng:** `ai.reindex_jobs`  
**Entity source:** [`AiModels.cs`](../../../Presentation.Models/Models/AI/AiModels.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Theo dõi job xây dựng lại chỉ mục RAG và lease/retry của worker.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `id` | `Guid` | `uuid` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `ChunkCount` | `chunk_count` | `int` | `integer` | Không | — | Số chunk được tạo. |
| `CourseId` | `course_id` | `int` | `integer` | Không | — | Khóa học liên quan. |
| `CreatedAt` | `created_at` | `DateTime` | `timestamp with time zone` | Không | DB: `CURRENT_TIMESTAMP` | Thời điểm tạo. |
| `ErrorCode` | `error_code` | `string` | `character varying(100)` | Có | — | Mã lỗi đã sanitize. |
| `FinishedAt` | `finished_at` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm kết thúc. |
| `GenerationId` | `generation_id` | `Guid` | `uuid` | Không | — | Định danh generation của chỉ mục. |
| `SourceCount` | `source_count` | `int` | `integer` | Không | — | Số nguồn được xử lý. |
| `StartedAt` | `started_at` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm bắt đầu xử lý. |
| `Status` | `status` | `AiReindexJobStatus` | `character varying(16)` | Không | — | Trạng thái bản ghi/soft-delete. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `CourseId, GenerationId` | `course_indexes` | `CourseId, GenerationId` | `CourseIndex` | N:1 | `Cascade` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `ux_reindex_jobs_in_progress` | `CourseId` | Có | `status IN ('queued','running')` |
| `ix_reindex_jobs_course_generation` | `CourseId, GenerationId` | Không | — |
| `ix_reindex_jobs_status_created` | `Status, CreatedAt` | Không | — |

### Check constraint

| Tên | Điều kiện |
|---|---|
| `ck_reindex_jobs_counts` | `source_count >= 0 AND chunk_count >= 0` |
| `ck_reindex_jobs_status` | `status IN ('queued','running','completed','failed','interrupted')` |

## Ghi chú audit

- Chỉ được map khi provider là PostgreSQL; SQLite/InMemory bỏ qua entity AI.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Configurations/AiModelConfiguration.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
