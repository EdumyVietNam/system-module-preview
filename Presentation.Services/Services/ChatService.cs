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
            return MapConversation(existing, currentUserId, unreadCount);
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
            return MapConversation(created, currentUserId, 0);
        }
        catch (DbUpdateException)
        {
            existing = await _conversationRepository.GetByParticipantsAsync(
                currentUserId, course.CreatorId, courseId, false, cancellationToken);
            if (existing is null) throw;
            return MapConversation(existing, currentUserId, 0);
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

        return new ChatConversationPagingVM
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = page.TotalRecords,
            Records = page.Records.Select(x => MapConversation(
                x,
                currentUserId,
                unreadCounts.GetValueOrDefault(x.Id))).ToList()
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
        return MapConversation(conversation, currentUserId, unreadCount);
    }

    public async Task<ChatMessageCursorVM> GetMessagesAsync(
        string currentUserId,
        int conversationId,
        long? beforeMessageId,
        int pageSize,
        CancellationToken cancellationToken)
    {
        await EnsureActiveUserAsync(currentUserId, cancellationToken);
        await GetParticipantConversationAsync(currentUserId, conversationId, false, cancellationToken);

        if (beforeMessageId <= 0)
            throw new ChatServiceException(ChatError.InvalidRequest);

        pageSize = Math.Clamp(pageSize, 1, MaxMessagePageSize);
        var messages = await _messageRepository.GetMessagesAsync(
            conversationId, beforeMessageId, pageSize + 1, cancellationToken);
        var hasMore = messages.Count > pageSize;
        var selected = messages.Take(pageSize).Reverse().ToList();

        return new ChatMessageCursorVM
        {
            Records = selected.Select(MapMessage).ToList(),
            HasMore = hasMore,
            NextCursor = hasMore ? selected[0].Id : null
        };
    }

    public async Task<ChatMessageSendResult> SendAsync(
        string currentUserId,
        int conversationId,
        ChatMessageCreate request,
        CancellationToken cancellationToken)
    {
        await EnsureActiveUserAsync(currentUserId, cancellationToken);
        var conversation = await GetParticipantConversationAsync(
            currentUserId, conversationId, true, cancellationToken);
        var content = request.Content?.Trim();

        if (request.ClientMessageId == Guid.Empty || string.IsNullOrWhiteSpace(content) || content.Length > 4000)
            throw new ChatServiceException(ChatError.InvalidRequest);

        var existing = await _messageRepository.GetByClientMessageIdAsync(
            currentUserId, request.ClientMessageId, cancellationToken);
        if (existing is not null)
        {
            if (existing.ConversationId != conversationId)
                throw new ChatServiceException(ChatError.DuplicateClientMessage);
            return new ChatMessageSendResult(MapMessage(existing), false);
        }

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
        if (currentUserId == conversation.StudentId)
        {
            var actorName = await _notificationDb.Users.AsNoTracking()
                .Where(user => user.Id == currentUserId)
                .Select(user => user.FullName)
                .FirstOrDefaultAsync(cancellationToken) ?? "Học viên";
            _notificationDb.NotificationOutbox.Add(new NotificationOutbox
            {
                EventKey = $"chat:{message.ClientMessageId}:instructor:{conversation.InstructorId}",
                RecipientUserId = conversation.InstructorId,
                TypeCode = "CHAT_MESSAGE_RECEIVED",
                Title = "Có tin nhắn mới",
                Content = $"{actorName} đã gửi tin nhắn cho bạn.",
                TemplateData = JsonSerializer.Serialize(new { actorName }),
                EntityType = "ChatConversation",
                EntityId = conversationId
            });
        }

        try
        {
            await _conversationRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            existing = await _messageRepository.GetByClientMessageIdAsync(
                currentUserId, request.ClientMessageId, cancellationToken);
            if (existing is null) throw;
            if (existing.ConversationId != conversationId)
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

        await PublishSafelyAsync(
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
