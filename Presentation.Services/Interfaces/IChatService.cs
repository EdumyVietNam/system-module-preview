using Presentation.Context.DTOs.Chat;
using Presentation.Context.ViewModels;

namespace Presentation.Services.Interfaces;

public enum ChatError
{
    InvalidRequest,
    UserInactive,
    CourseNotFound,
    EnrollmentRequired,
    ConversationNotFound,
    InvalidParticipant,
    MessageNotFound,
    SendDisabled,
    DuplicateClientMessage
}

public sealed class ChatServiceException : Exception
{
    public ChatServiceException(ChatError error) : base(error.ToString())
    {
        Error = error;
    }

    public ChatError Error { get; }
}

public sealed record ChatMessageSendResult(ChatMessageVM Message, bool Created);

public interface IChatService
{
    Task<ChatConversationVM> CreateOrGetAsync(string currentUserId, int courseId, CancellationToken cancellationToken);
    Task<ChatConversationPagingVM> GetPageAsync(string currentUserId, int pageNumber, int pageSize, string? keyword, CancellationToken cancellationToken);
    Task<ChatConversationVM> GetAsync(string currentUserId, int conversationId, CancellationToken cancellationToken);
    Task<ChatMessageCursorVM> GetMessagesAsync(string currentUserId, int conversationId, long? beforeMessageId, int pageSize, CancellationToken cancellationToken, long? afterMessageId = null);
    Task<ChatUnreadCountVM> GetUnreadCountAsync(string currentUserId, CancellationToken cancellationToken);
    Task<ChatMessageSendResult> SendAsync(string currentUserId, int conversationId, ChatMessageCreate request, CancellationToken cancellationToken);
    Task<ChatReadReceiptVM> MarkReadAsync(string currentUserId, int conversationId, long upToMessageId, CancellationToken cancellationToken);
    void DeactivateCourseConversations(int courseId, DateTime updatedAt);
}
