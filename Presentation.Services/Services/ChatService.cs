using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.Chat;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Hubs;
using Presentation.Services.Interfaces;
using Presentation.Context.CoreDBModelContext;
using System.Text.Json;

namespace Presentation.Services.Services;

public class ChatService : IChatService
{
    private const int MaxMessagePageSize = 50;
    private readonly IApplicationUserRepository _userRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IEnrollmentRepository _enrollmentRepository;
    private readonly IConversationRepository _conversationRepository;
    private readonly IChatMessageRepository _messageRepository;
    private readonly IHubContext<ChatHub> _hubContext;
    private readonly ILogger<ChatService> _logger;
    private readonly ApplicationDbContext _notificationDb;

    public ChatService(
        IApplicationUserRepository userRepository,
        ICourseRepository courseRepository,
        IEnrollmentRepository enrollmentRepository,
        IConversationRepository conversationRepository,
        IChatMessageRepository messageRepository,
        IHubContext<ChatHub> hubContext,
        ILogger<ChatService> logger,
        ApplicationDbContext notificationDb)
    {
        _userRepository = userRepository;
        _courseRepository = courseRepository;
        _enrollmentRepository = enrollmentRepository;
        _conversationRepository = conversationRepository;
        _messageRepository = messageRepository;
        _hubContext = hubContext;
        _logger = logger;
        _notificationDb = notificationDb;
    }

    public async Task<ChatConversationVM> CreateOrGetAsync(
        string currentUserId,
        int courseId,
        CancellationToken cancellationToken)
    {
        await EnsureActiveUserAsync(currentUserId, cancellationToken);
        var course = await _courseRepository.GetActiveWithCreatorAsync(courseId, cancellationToken)
            ?? throw new ChatServiceException(ChatError.CourseNotFound);

        if (course.CreatorId == currentUserId || course.Creator?.Status != GeneralStatus.Active)
            throw new ChatServiceException(ChatError.InvalidParticipant);

        if (!await _enrollmentRepository.HasActiveAsync(currentUserId, courseId, cancellationToken))
            throw new ChatServiceException(ChatError.EnrollmentRequired);

        var existing = await _conversationRepository.GetByParticipantsAsync(
            currentUserId, course.CreatorId, courseId, true, cancellationToken);

        if (existing is not null)
        {
            if (existing.Status != GeneralStatus.Active)
            {
                existing.Status = GeneralStatus.Active;
                existing.UpdatedAt = DateTime.UtcNow;
                await _conversationRepository.SaveChangesAsync(cancellationToken);
            }

            var unreadCount = await _messageRepository.GetUnreadCountAsync(
                existing.Id, currentUserId, cancellationToken);
            return await MapConversationAsync(existing, currentUserId, unreadCount, cancellationToken);
        }

        var conversation = new Conversation
        {
            StudentId = currentUserId,
            InstructorId = course.CreatorId,
            CourseId = courseId,
            CreatedBy = currentUserId,
            Status = GeneralStatus.Active
        };

        _conversationRepository.Add(conversation);
        try
        {
            await _conversationRepository.SaveChangesAsync(cancellationToken);
            var created = await _conversationRepository.GetForParticipantAsync(
                conversation.Id, currentUserId, false, cancellationToken)
                ?? throw new ChatServiceException(ChatError.ConversationNotFound);
            return await MapConversationAsync(created, currentUserId, 0, cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is Npgsql.PostgresException { SqlState: "23505" })
        {
            _notificationDb.ChangeTracker.Clear();
            existing = await _conversationRepository.GetByParticipantsAsync(
                currentUserId, course.CreatorId, courseId, false, cancellationToken);
            if (existing is null) throw;
            return await MapConversationAsync(existing, currentUserId, await _messageRepository.GetUnreadCountAsync(existing.Id, currentUserId, cancellationToken), cancellationToken);
        }
    }

    public async Task<ChatConversationPagingVM> GetPageAsync(
        string currentUserId,
        int pageNumber,
        int pageSize,
        string? keyword,
        CancellationToken cancellationToken)
    {
        await EnsureActiveUserAsync(currentUserId, cancellationToken);
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Clamp(pageSize, 1, 20);
        var page = await _conversationRepository.GetPageAsync(
            currentUserId, pageNumber, pageSize, keyword, cancellationToken);
        var unreadCounts = await _messageRepository.GetUnreadCountsAsync(
            page.Records.Select(x => x.Id).ToList(), currentUserId, cancellationToken);

        var records = new List<ChatConversationVM>();
        foreach (var item in page.Records)
            records.Add(await MapConversationAsync(item, currentUserId, unreadCounts.GetValueOrDefault(item.Id), cancellationToken));

        return new ChatConversationPagingVM
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = page.TotalRecords,
            Records = records
        };
    }

    public async Task<ChatConversationVM> GetAsync(
        string currentUserId,
        int conversationId,
        CancellationToken cancellationToken)
    {
        await EnsureActiveUserAsync(currentUserId, cancellationToken);
        var conversation = await GetParticipantConversationAsync(
            currentUserId, conversationId, false, cancellationToken);
        var unreadCount = await _messageRepository.GetUnreadCountAsync(
            conversationId, currentUserId, cancellationToken);
        return await MapConversationAsync(conversation, currentUserId, unreadCount, cancellationToken);
    }

    public async Task<ChatMessageCursorVM> GetMessagesAsync(
        string currentUserId,
        int conversationId,
        long? beforeMessageId,
        int pageSize,
        CancellationToken cancellationToken,
        long? afterMessageId = null)
    {
        await EnsureActiveUserAsync(currentUserId, cancellationToken);
        await GetParticipantConversationAsync(currentUserId, conversationId, false, cancellationToken);

        if (beforeMessageId <= 0 || afterMessageId < 0 || (beforeMessageId.HasValue && afterMessageId.HasValue))
            throw new ChatServiceException(ChatError.InvalidRequest);

        pageSize = Math.Clamp(pageSize, 1, MaxMessagePageSize);
        var messages = afterMessageId.HasValue
            ? await _messageRepository.GetMessagesAfterAsync(conversationId, afterMessageId.Value, pageSize + 1, cancellationToken)
            : await _messageRepository.GetMessagesAsync(conversationId, beforeMessageId, pageSize + 1, cancellationToken);
        var hasMore = messages.Count > pageSize;
        var selected = messages.Take(pageSize).ToList();
        if (!afterMessageId.HasValue) selected.Reverse();

        return new ChatMessageCursorVM
        {
            Records = selected.Select(MapMessage).ToList(),
            HasMore = hasMore,
            NextCursor = hasMore ? (afterMessageId.HasValue ? selected[^1].Id : selected[0].Id) : null
        };
    }

    public async Task<ChatUnreadCountVM> GetUnreadCountAsync(string currentUserId, CancellationToken cancellationToken)
    {
        await EnsureActiveUserAsync(currentUserId, cancellationToken);
        return new ChatUnreadCountVM { UnreadCount = await _messageRepository.GetTotalUnreadCountAsync(currentUserId, cancellationToken) };
    }

    public async Task<ChatMessageSendResult> SendAsync(
        string currentUserId,
        int conversationId,
        ChatMessageCreate request,
        CancellationToken cancellationToken)
    {
        await EnsureActiveUserAsync(currentUserId, cancellationToken);
        // Serialize sends for one room so its last-message metadata cannot move backwards.
        await using var transaction = _notificationDb.Database.IsRelational()
            ? await _notificationDb.Database.BeginTransactionAsync(cancellationToken) : null;
        if (_notificationDb.Database.ProviderName == "Npgsql.EntityFrameworkCore.PostgreSQL")
            await _notificationDb.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock(73421, {conversationId})", cancellationToken);
        var conversation = await GetParticipantConversationAsync(
            currentUserId, conversationId, true, cancellationToken);
        var content = request.Content?.Trim();

        if (request.ClientMessageId == Guid.Empty || string.IsNullOrWhiteSpace(content) || content.Length > 4000)
            throw new ChatServiceException(ChatError.InvalidRequest);

        var existing = await _messageRepository.GetByClientMessageIdAsync(
            currentUserId, request.ClientMessageId, cancellationToken);
        if (existing is not null)
        {
            if (existing.ConversationId != conversationId || existing.Content != content)
                throw new ChatServiceException(ChatError.DuplicateClientMessage);
            return new ChatMessageSendResult(MapMessage(existing), false);
        }

        if (await GetSendDisabledReasonAsync(conversation, cancellationToken) is not null)
            throw new ChatServiceException(ChatError.SendDisabled);

        var now = DateTime.UtcNow;
        var message = new ChatMessage
        {
            ClientMessageId = request.ClientMessageId,
            ConversationId = conversationId,
            SenderId = currentUserId,
            Content = content,
            IsRead = false,
            CreatedAt = now
        };

        conversation.LastMessageAt = now;
        conversation.LastMessageSnippet = content[..Math.Min(content.Length, 500)];
        conversation.UpdatedAt = now;
        _messageRepository.Add(message);
        var recipientId = currentUserId == conversation.StudentId ? conversation.InstructorId : conversation.StudentId;
        var actorName = await _notificationDb.Users.AsNoTracking()
            .Where(user => user.Id == currentUserId).Select(user => user.FullName)
            .FirstOrDefaultAsync(cancellationToken) ?? currentUserId;
        _notificationDb.NotificationOutbox.Add(new NotificationOutbox
        {
            EventKey = $"chat:{currentUserId}:{message.ClientMessageId}:recipient:{recipientId}",
            RecipientUserId = recipientId,
            TypeCode = "CHAT_MESSAGE_RECEIVED",
            Title = "Có tin nhắn mới",
            Content = $"{actorName} đã gửi tin nhắn cho bạn.",
            TemplateData = JsonSerializer.Serialize(new { actorName }),
            EntityType = "ChatConversation",
            EntityId = conversationId,
            ActionUrl = $"/messages/{conversationId}"
        });

        try
        {
            await _conversationRepository.SaveChangesAsync(cancellationToken);
            if (transaction is not null) await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is Npgsql.PostgresException { SqlState: "23505" })
        {
            if (transaction is not null) await transaction.RollbackAsync(cancellationToken);
            _notificationDb.ChangeTracker.Clear();
            existing = await _messageRepository.GetByClientMessageIdAsync(
                currentUserId, request.ClientMessageId, cancellationToken);
            if (existing is null) throw;
            if (existing.ConversationId != conversationId || existing.Content != content)
                throw new ChatServiceException(ChatError.DuplicateClientMessage);
            return new ChatMessageSendResult(MapMessage(existing), false);
        }

        var result = MapMessage(message);
        await PublishSafelyAsync(
            new[] { conversation.StudentId, conversation.InstructorId },
            "ChatMessageReceived",
            result,
            cancellationToken);
        return new ChatMessageSendResult(result, true);
    }

    public async Task<ChatReadReceiptVM> MarkReadAsync(
        string currentUserId,
        int conversationId,
        long upToMessageId,
        CancellationToken cancellationToken)
    {
        await EnsureActiveUserAsync(currentUserId, cancellationToken);
        var conversation = await GetParticipantConversationAsync(
            currentUserId, conversationId, false, cancellationToken);

        if (upToMessageId <= 0
            || await _messageRepository.GetAsync(conversationId, upToMessageId, cancellationToken) is null)
            throw new ChatServiceException(ChatError.MessageNotFound);

        var readAt = DateTime.UtcNow;
        var updatedCount = await _messageRepository.MarkReadAsync(
            conversationId, currentUserId, upToMessageId, readAt, cancellationToken);
        var receipt = new ChatReadReceiptVM
        {
            ConversationId = conversationId,
            ReaderId = currentUserId,
            UpToMessageId = upToMessageId,
            ReadAt = readAt,
            UpdatedCount = updatedCount
        };

        if (updatedCount > 0) await PublishSafelyAsync(
            new[] { conversation.StudentId, conversation.InstructorId },
            "ChatMessagesRead",
            receipt,
            cancellationToken);
        return receipt;
    }

    public void DeactivateCourseConversations(int courseId, DateTime updatedAt)
        => _conversationRepository.DeactivateByCourse(courseId, updatedAt);

    private async Task EnsureActiveUserAsync(string currentUserId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(currentUserId)
            || await _userRepository.GetActiveAsync(currentUserId, cancellationToken) is null)
            throw new ChatServiceException(ChatError.UserInactive);
    }

    private async Task<Conversation> GetParticipantConversationAsync(
        string currentUserId,
        int conversationId,
        bool tracking,
        CancellationToken cancellationToken)
        => await _conversationRepository.GetForParticipantAsync(
            conversationId, currentUserId, tracking, cancellationToken)
            ?? throw new ChatServiceException(ChatError.ConversationNotFound);

    private async Task PublishSafelyAsync<T>(
        IReadOnlyList<string> userIds,
        string eventName,
        T payload,
        CancellationToken cancellationToken)
    {
        try
        {
            await _hubContext.Clients.Users(userIds)
                .SendAsync(eventName, payload, cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Chat event {EventName} could not be delivered", eventName);
        }
    }

    private async Task<string?> GetSendDisabledReasonAsync(Conversation conversation, CancellationToken cancellationToken)
    {
        var course = await _courseRepository.GetActiveWithCreatorAsync(conversation.CourseId, cancellationToken);
        if (course is null) return "course_inactive";
        if (course.CreatorId != conversation.InstructorId) return "instructor_changed";
        if (await _userRepository.GetActiveAsync(conversation.StudentId, cancellationToken) is null
            || await _userRepository.GetActiveAsync(conversation.InstructorId, cancellationToken) is null)
            return "participant_inactive";
        if (!await _enrollmentRepository.HasActiveAsync(conversation.StudentId, conversation.CourseId, cancellationToken))
            return "enrollment_inactive";
        return null;
    }

    private async Task<ChatConversationVM> MapConversationAsync(Conversation conversation, string currentUserId, int unreadCount, CancellationToken cancellationToken)
    {
        var result = MapConversation(conversation, currentUserId, unreadCount);
        result.SendDisabledReason = await GetSendDisabledReasonAsync(conversation, cancellationToken);
        result.CanSendMessage = result.SendDisabledReason is null;
        return result;
    }

    private static ChatConversationVM MapConversation(
        Conversation conversation,
        string currentUserId,
        int unreadCount)
    {
        var other = conversation.StudentId == currentUserId
            ? conversation.Instructor
            : conversation.Student;

        return new ChatConversationVM
        {
            Id = conversation.Id,
            CourseId = conversation.CourseId,
            CourseTitle = conversation.Course?.Title ?? string.Empty,
            OtherParticipant = new ChatParticipantVM
            {
                Id = other?.Id ?? string.Empty,
                FullName = other?.FullName ?? string.Empty,
                AvatarUrl = other?.AvatarUrl
            },
            LastMessageAt = conversation.LastMessageAt,
            LastMessageSnippet = conversation.LastMessageSnippet,
            UnreadCount = unreadCount,
            CreatedAt = conversation.CreatedAt
        };
    }

    private static ChatMessageVM MapMessage(ChatMessage message)
        => new()
        {
            Id = message.Id,
            ClientMessageId = message.ClientMessageId,
            ConversationId = message.ConversationId,
            SenderId = message.SenderId,
            Content = message.Content,
            IsRead = message.IsRead,
            ReadAt = message.ReadAt,
            CreatedAt = message.CreatedAt,
            UpdatedAt = message.UpdatedAt
        };
}
