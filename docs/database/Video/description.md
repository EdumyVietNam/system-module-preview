# Video

**Bảng:** `Videos`  
**Entity source:** [`Video.cs`](../../../Presentation.Models/Models/Core/Video.cs)  
**Base type:** `BaseEntity`

## Chức năng

Video lesson và metadata encode/storage.

Entity kế thừa `BaseEntity`; các field dùng chung (`Id`, `Code`, `Name`, `Description`, `IsDefault`, `SortOrder`, `CreatedAt`, `CreatedBy`, `UpdatedAt`, `Status`) được liệt kê cùng các field riêng.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `int` | `integer` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `AudioBitrate` | `AudioBitrate` | `int?` | `integer` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `AudioCodec` | `AudioCodec` | `string` | `varchar(50)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `Bitrate` | `Bitrate` | `long?` | `bigint` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `Code` | `Code` | `string` | `varchar(50)` | Có | — | Mã nghiệp vụ/định danh hiển thị. |
| `Codec` | `Codec` | `string` | `varchar(50)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `CreatedBy` | `CreatedBy` | `string` | `varchar(255)` | Có | — | Người tạo (UserId hoặc email). |
| `Description` | `Description` | `string` | `text` | Có | — | Mô tả chi tiết. |
| `Duration` | `Duration` | `Double?` | `double precision` | Có | — | Thời lượng. |
| `EncodedFileName` | `EncodedFileName` | `string` | `varchar(500)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `EncodedFileSize` | `EncodedFileSize` | `long?` | `bigint` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `EncoderPreset` | `EncoderPreset` | `string` | `varchar(50)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `ErrorMessage` | `ErrorMessage` | `string` | `varchar(2000)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `FPS` | `FPS` | `Double?` | `double precision` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `HasStorage` | `HasStorage` | `bool?` | `boolean` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `Height` | `Height` | `int?` | `integer` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `IsDefault` | `IsDefault` | `bool?` | `boolean` | Có | — | Đánh dấu giá trị mặc định. |
| `JobId` | `JobId` | `string` | `varchar(100)` | Có | — | Mã job xử lý video. |
| `LessonId` | `LessonId` | `int` | `integer` | Không | — | Bài học liên quan. |
| `MaxRetries` | `MaxRetries` | `int` | `integer` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `Name` | `Name` | `string` | `varchar(255)` | Có | — | Tên hiển thị. |
| `OriginalFileName` | `OriginalFileName` | `string` | `varchar(500)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `OriginalFileSize` | `OriginalFileSize` | `long?` | `bigint` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `RetryCount` | `RetryCount` | `int` | `integer` | Không | — | Thuộc tính nghiệp vụ của entity. |
| `SortOrder` | `SortOrder` | `int?` | `integer` | Có | — | Thứ tự sắp xếp. |
| `Status` | `Status` | `GeneralStatus` | `integer` | Không | — | Trạng thái bản ghi/soft-delete. |
| `StoragePath` | `StoragePath` | `string` | `varchar(1000)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `TempFilePath` | `TempFilePath` | `string` | `varchar(1000)` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `Title` | `Title` | `string` | `varchar(255)` | Không | — | Tiêu đề. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |
| `Url` | `Url` | `string` | `varchar(1000)` | Có | — | URL tài nguyên. |
| `VideoStatus` | `VideoStatus` | `VideoStatus` | `smallint` | Không | — | Trạng thái xử lý video. |
| `Width` | `Width` | `int?` | `integer` | Có | — | Thuộc tính nghiệp vụ của entity. |
| `YoutubeEmbed` | `YoutubeEmbed` | `string` | `varchar(1000)` | Có | — | Thuộc tính nghiệp vụ của entity. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `LessonId` | `Lessons` | `Id` | `Lesson` | N:1 | `Cascade` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_Videos_JobId` | `JobId` | Không | — |
| `IX_Videos_LessonId` | `LessonId` | Có | — |
| `IX_Videos_VideoStatus` | `VideoStatus` | Không | — |

## Ghi chú audit

- Quan hệ 1:1 với `Lesson`, enforced bởi unique index trên `LessonId`; xóa lesson cascade.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
