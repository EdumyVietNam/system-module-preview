# ChatMessage

**Bảng:** `ChatMessages`  
**Entity source:** [`ChatMessage.cs`](../../../Presentation.Models/Models/Core/ChatMessage.cs)  
**Base type:** `Không kế thừa business BaseEntity`

## Chức năng

Tin nhắn trong conversation, hỗ trợ idempotency và trạng thái đọc.

## Khóa và cột

| Property | Cột DB | Kiểu CLR | Kiểu PostgreSQL | Nullable | Default DB | Ý nghĩa |
|---|---|---|---|---:|---|---|
| `Id` | `Id` | `long` | `bigint` | Không | — | Khóa chính tự tăng hoặc khóa định danh do ứng dụng cấp. |
| `ClientMessageId` | `ClientMessageId` | `Guid` | `uuid` | Không | — | Idempotency key do client cấp. |
| `Content` | `Content` | `string` | `text` | Không | — | Nội dung. |
| `ConversationId` | `ConversationId` | `int` | `integer` | Không | — | Phòng trò chuyện liên quan. |
| `CreatedAt` | `CreatedAt` | `DateTime` | `timestamp with time zone` | Không | — | Thời điểm tạo. |
| `IsRead` | `IsRead` | `bool` | `boolean` | Không | — | Đã đọc hay chưa. |
| `ReadAt` | `ReadAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm đọc. |
| `SenderId` | `SenderId` | `string` | `varchar(36)` | Không | — | Người gửi tin nhắn. |
| `UpdatedAt` | `UpdatedAt` | `DateTime?` | `timestamp with time zone` | Có | — | Thời điểm cập nhật. |

**Primary key:** `Id`.

## Quan hệ và delete behavior

| FK local | Bảng đích | PK đích | Navigation | Cardinality | Delete |
|---|---|---|---|---|---|
| `ConversationId` | `Conversations` | `Id` | `Conversation` | N:1 | `Cascade` |
| `SenderId` | `AspNetUsers` | `Id` | `Sender` | N:1 | `Restrict` |

## Index và ràng buộc

| Tên | Cột | Unique | Filter |
|---|---|---:|---|
| `IX_ChatMessages_IsRead` | `IsRead` | Không | — |
| `IX_ChatMessages_ConversationId_Id` | `ConversationId, Id` | Không | — |
| `IX_ChatMessages_SenderId_ClientMessageId` | `SenderId, ClientMessageId` | Có | — |

## Ghi chú audit

- Mapping, khóa, index và constraint được lấy từ model runtime hiện tại; không có phát hiện đặc biệt trong phạm vi tài liệu này.

## Nguồn đối chiếu

- `Presentation.Context/CoreDBModelContext/ApplicationDbContext.cs`
- `Presentation.Context/Migrations/ApplicationDbContextModelSnapshot.cs`
- Migration gần nhất: `20261027031816_SimplifyVoucherGrantCampaignSchema`
