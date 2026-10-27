# AiChunk

**Bảng:** `ai.chunks`  
**Entity source:** [`AiModels.cs`](../../../Presentation.Models/Models/AI/AiModels.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Lưu các đoạn nội dung đã chunk cùng embedding vector để truy hồi theo generation.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `id` | `Guid` | `uuid` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `ChunkIndex` | `chunk_index` | `int` | `integer` | Không | — | Vị trí chunk. |
| `Content` | `content` | `string` | `text` | Không | — | Nội dung. |
| `ContentHash` | `content_hash` | `string` | `character varying(64)` | Không | — | Hash nội dung chunk. |
| `CourseId` | `course_id` | `int` | `integer` | Không | — | Khóa học liên quan. |
| `CourseTitle` | `course_title` | `string` | `text` | Không | — | Snapshot tiêu đề khóa học. |
| `CreatedAt` | `created_at` | `DateTime` | `timestamp with time zone` | Không | DB: `CURRENT_TIMESTAMP` | Thời điểm tạo. |
| `Embedding` | `embedding` | `Vector` | `vector(768)` | Không | — | Vector embedding. |
| `GenerationId` | `generation_id` | `Guid` | `uuid` | Không | — | Định danh generation của chỉ mục. |
| `Heading` | `heading` | `string` | `text` | Có | — | Heading của chunk. |
| `LessonId` | `lesson_id` | `int?` | `integer` | Có | — | Bài học liên quan. |
| `LessonTitle` | `lesson_title` | `string` | `text` | Có | — | Snapshot tiêu đề lesson. |
| `SectionId` | `section_id` | `int?` | `integer` | Có | — | Chương khóa học liên quan. |
| `SectionTitle` | `section_title` | `string` | `text` | Có | — | Snapshot tiêu đề section. |
| `SourceId` | `source_id` | `int` | `integer` | Không | — | Id nguồn nội dung. |
| `SourceType` | `source_type` | `AiSourceType` | `character varying(24)` | Không | — | Loại nguồn nội dung. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `CourseId, GenerationId` | `course_indexes` | `CourseId, GenerationId` | `CourseIndex` | N:1 | `Cascade` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `ix_chunks_course_generation` | `CourseId, GenerationId` | Không | — |
| `ux_chunks_source_position` | `CourseId, GenerationId, SourceType, SourceId, ChunkIndex` | Có | — |

### Check constraint

| Tên | Điều kiện |
|---|---|
| `ck_chunks_content` | `length(btrim(content)) > 0` |
| `ck_chunks_source` | `source_id > 0 AND chunk_index >= 0` |
| `ck_chunks_source_type` | `source_type IN ('course_metadata','section_metadata','lesson_metadata','article')` |

## Ghi chú audit

- Chỉ được map khi provider là PostgreSQL; SQLite/InMemory bỏ qua entity AI.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Configurations/AiModelConfiguration.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
