using Microsoft.EntityFrameworkCore;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class ChatMessageRepository : IChatMessageRepository
{
    private readonly ApplicationDbContext _context;

    public ChatMessageRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public void Add(ChatMessage message) => _context.ChatMessages.Add(message);

    public async Task<IReadOnlyList<ChatMessage>> GetMessagesAsync(
        int conversationId,
        long? beforeMessageId,
        int take,
        CancellationToken cancellationToken)
    {
        var query = _context.ChatMessages.AsNoTracking()
            .Where(x => x.ConversationId == conversationId);

        if (beforeMessageId.HasValue)
            query = query.Where(x => x.Id < beforeMessageId.Value);

        return await query.OrderByDescending(x => x.Id)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ChatMessage>> GetMessagesAfterAsync(
        int conversationId, long afterMessageId, int take, CancellationToken cancellationToken)
        => await _context.ChatMessages.AsNoTracking()
            .Where(x => x.ConversationId == conversationId && x.Id > afterMessageId)
            .OrderBy(x => x.Id).Take(take).ToListAsync(cancellationToken);

    public Task<int> GetTotalUnreadCountAsync(string userId, CancellationToken cancellationToken)
        => _context.ChatMessages.AsNoTracking().CountAsync(x =>
            x.Conversation!.Status == Presentation.Common.Constants.GeneralStatus.Active
            && (x.Conversation.StudentId == userId || x.Conversation.InstructorId == userId)
            && x.SenderId != userId && !x.IsRead, cancellationToken);

    public Task<int> GetUnreadCountAsync(
        int conversationId,
        string userId,
        CancellationToken cancellationToken)
        => _context.ChatMessages.AsNoTracking().CountAsync(
            x => x.ConversationId == conversationId
                && x.SenderId != userId
                && !x.IsRead,
            cancellationToken);

    public async Task<IReadOnlyDictionary<int, int>> GetUnreadCountsAsync(
        IReadOnlyCollection<int> conversationIds,
        string userId,
        CancellationToken cancellationToken)
    {
        if (conversationIds.Count == 0)
            return new Dictionary<int, int>();

        return await _context.ChatMessages.AsNoTracking()
            .Where(x => conversationIds.Contains(x.ConversationId)
                && x.SenderId != userId
                && !x.IsRead)
            .GroupBy(x => x.ConversationId)
            .ToDictionaryAsync(x => x.Key, x => x.Count(), cancellationToken);
    }

    public Task<ChatMessage?> GetAsync(
        int conversationId,
        long messageId,
        CancellationToken cancellationToken)
        => _context.ChatMessages.AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.ConversationId == conversationId && x.Id == messageId,
                cancellationToken);

    public Task<ChatMessage?> GetByClientMessageIdAsync(
        string senderId,
        Guid clientMessageId,
        CancellationToken cancellationToken)
        => _context.ChatMessages.AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.SenderId == senderId && x.ClientMessageId == clientMessageId,
                cancellationToken);

    public Task<int> MarkReadAsync(
        int conversationId,
        string readerId,
        long upToMessageId,
        DateTime readAt,
        CancellationToken cancellationToken)
        => _context.ChatMessages
            .Where(x => x.ConversationId == conversationId
                && x.Id <= upToMessageId
                && x.SenderId != readerId
                && !x.IsRead)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.IsRead, true)
                .SetProperty(x => x.ReadAt, readAt)
                .SetProperty(x => x.UpdatedAt, readAt), cancellationToken);
}
