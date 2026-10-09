using Presentation.Models;

namespace Presentation.Repository.Interfaces;

/// <summary>
/// Repository riêng cho ChatMessage vì entity sử dụng khóa chính long thay vì int.
/// </summary>
public interface IChatMessageRepository
{
    void Add(ChatMessage message);
    Task<IReadOnlyList<ChatMessage>> GetMessagesAsync(
        int conversationId,
        long? beforeMessageId,
        int take,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<ChatMessage>> GetMessagesAfterAsync(int conversationId, long afterMessageId, int take, CancellationToken cancellationToken);
    Task<int> GetTotalUnreadCountAsync(string userId, CancellationToken cancellationToken);
    Task<int> GetUnreadCountAsync(int conversationId, string userId, CancellationToken cancellationToken);
    Task<IReadOnlyDictionary<int, int>> GetUnreadCountsAsync(
        IReadOnlyCollection<int> conversationIds,
        string userId,
        CancellationToken cancellationToken);
    Task<ChatMessage?> GetAsync(int conversationId, long messageId, CancellationToken cancellationToken);
    Task<ChatMessage?> GetByClientMessageIdAsync(
        string senderId,
        Guid clientMessageId,
        CancellationToken cancellationToken);
    Task<int> MarkReadAsync(
        int conversationId,
        string readerId,
        long upToMessageId,
        DateTime readAt,
        CancellationToken cancellationToken);
}
