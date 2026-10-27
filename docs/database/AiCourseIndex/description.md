# AiCourseIndex

**Bảng:** `ai.course_indexes`  
**Entity source:** [`AiModels.cs`](../../../Presentation.Models/Models/AI/AiModels.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Quản lý một generation chỉ mục RAG của khóa học, fingerprint nguồn và metadata embedding.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `CourseId` | `course_id` | `int` | `integer` | Không | — | Khóa học liên quan. |
| `GenerationId` | `generation_id` | `Guid` | `uuid` | Không | — | Định danh generation của chỉ mục. |
| `ChunkingVersion` | `chunking_version` | `string` | `character varying(64)` | Không | — | Phiên bản chunking. |
| `CreatedAt` | `created_at` | `DateTime` | `timestamp with time zone` | Không | DB: `CURRENT_TIMESTAMP` | Thời điểm tạo. |
| `EmbeddingDigest` | `embedding_digest` | `string` | `character varying(64)` | Không | — | Digest của embedding. |
| `EmbeddingDimension` | `embedding_dimension` | `int` | `integer` | Không | DB: `768` | Số chiều vector embedding. |
| `EmbeddingModel` | `embedding_model` | `string` | `character varying(200)` | Không | — | Tên model embedding. |
| `IsActive` | `is_active` | `bool` | `boolean` | Không | DB: `False` | Generation đang được dùng. |
| `NormalizationVersion` | `normalization_version` | `string` | `character varying(64)` | Không | — | Phiên bản chuẩn hóa nội dung. |
| `PrefixVersion` | `prefix_version` | `string` | `character varying(64)` | Không | — | Phiên bản prefix embedding. |
| `SourceFingerprint` | `source_fingerprint` | `string` | `character varying(64)` | Không | — | Fingerprint của nguồn dữ liệu. |
| `Status` | `status` | `AiIndexStatus` | `character varying(16)` | Không | — | Trạng thái bản ghi/soft-delete. |
| `UpdatedAt` | `updated_at` | `DateTime` | `timestamp with time zone` | Không | DB: `CURRENT_TIMESTAMP` | Thời điểm cập nhật. |

**Primary key:** `CourseId, GenerationId`.

## Quan hệ và delete behavior

Không có foreign key được cấu hình trong EF model.


## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `ux_course_indexes_active_course` | `CourseId` | Có | `is_active` |

### Check constraint

| Tên | Điều kiện |
|---|---|
| `ck_course_indexes_active_ready` | `NOT is_active OR status = 'ready'` |
| `ck_course_indexes_course` | `course_id > 0` |
| `ck_course_indexes_dimension` | `embedding_dimension = 768` |
| `ck_course_indexes_status` | `status IN ('building','ready','failed','interrupted')` |

## Ghi chú audit

- Chỉ được map khi provider là PostgreSQL; SQLite/InMemory bỏ qua entity AI.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Configurations/AiModelConfiguration.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
