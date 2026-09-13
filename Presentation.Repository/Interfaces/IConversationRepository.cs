using Presentation.Models;

namespace Presentation.Repository.Interfaces;

public sealed record ConversationPage(
    IReadOnlyList<Conversation> Records,
    int TotalRecords);

public interface IConversationRepository : IRepository<Conversation>
{
    Task<Conversation?> GetByParticipantsAsync(
        string studentId,
        string instructorId,
        int courseId,
        bool tracking,
        CancellationToken cancellationToken);

    Task<Conversation?> GetForParticipantAsync(
        int conversationId,
        string userId,
        bool tracking,
        CancellationToken cancellationToken);

    Task<ConversationPage> GetPageAsync(
        string userId,
        int pageNumber,
        int pageSize,
        string? keyword,
        CancellationToken cancellationToken);

    void DeactivateByCourse(int courseId, DateTime updatedAt);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
