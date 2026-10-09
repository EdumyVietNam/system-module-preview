namespace Presentation.Context.ViewModels;

public class ChatParticipantVM
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? AvatarUrl { get; set; }
}

public class ChatUnreadCountVM
{
    public int UnreadCount { get; set; }
}

public class ChatConversationVM
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public ChatParticipantVM OtherParticipant { get; set; } = new();
    public DateTime? LastMessageAt { get; set; }
    public string? LastMessageSnippet { get; set; }
    public int UnreadCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool CanSendMessage { get; set; }
    public string? SendDisabledReason { get; set; }
}

public class ChatConversationPagingVM
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public IReadOnlyList<ChatConversationVM> Records { get; set; } = [];
}

public class ChatMessageVM
{
    public long Id { get; set; }
    public Guid ClientMessageId { get; set; }
    public int ConversationId { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ChatMessageCursorVM
{
    public IReadOnlyList<ChatMessageVM> Records { get; set; } = [];
    public long? NextCursor { get; set; }
    public bool HasMore { get; set; }
}

public class ChatReadReceiptVM
{
    public int ConversationId { get; set; }
    public string ReaderId { get; set; } = string.Empty;
    public long UpToMessageId { get; set; }
    public DateTime ReadAt { get; set; }
    public int UpdatedCount { get; set; }
}
