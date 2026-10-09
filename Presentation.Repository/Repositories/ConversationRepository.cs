using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class ConversationRepository : Repository<Conversation>, IConversationRepository
{
    private readonly ApplicationDbContext _context;

    public ConversationRepository(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public Task<Conversation?> GetByParticipantsAsync(
        string studentId,
        string instructorId,
        int courseId,
        bool tracking,
        CancellationToken cancellationToken)
    {
        var query = WithDetails(_context.Conversations);
        if (!tracking) query = query.AsNoTracking();

        return query.FirstOrDefaultAsync(
            x => x.StudentId == studentId
                && x.InstructorId == instructorId
                && x.CourseId == courseId,
            cancellationToken);
    }

    public Task<Conversation?> GetForParticipantAsync(
        int conversationId,
        string userId,
        bool tracking,
        CancellationToken cancellationToken)
    {
        var query = WithDetails(_context.Conversations);
        if (!tracking) query = query.AsNoTracking();

        return query.FirstOrDefaultAsync(
            x => x.Id == conversationId
                && x.Status == GeneralStatus.Active
                && (x.StudentId == userId || x.InstructorId == userId),
            cancellationToken);
    }

    public async Task<ConversationPage> GetPageAsync(
        string userId,
        int pageNumber,
        int pageSize,
        string? keyword,
        CancellationToken cancellationToken)
    {
        var query = WithDetails(_context.Conversations)
            .AsNoTracking()
            .Where(x => x.Status == GeneralStatus.Active
                && (x.StudentId == userId || x.InstructorId == userId));

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var normalized = keyword.Trim().ToLower();
            query = query.Where(x =>
                x.Course!.Title.ToLower().Contains(normalized)
                || x.Student!.FullName.ToLower().Contains(normalized)
                || x.Instructor!.FullName.ToLower().Contains(normalized));
        }

        var totalRecords = await query.CountAsync(cancellationToken);
        var records = await query
            .OrderByDescending(x => x.LastMessageAt ?? x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new ConversationPage(records, totalRecords);
    }

    public void DeactivateByCourse(int courseId, DateTime updatedAt)
    {
        var conversations = _context.Conversations
            .Where(x => x.CourseId == courseId && x.Status != GeneralStatus.Deleted)
            .ToList();

        foreach (var conversation in conversations)
        {
            conversation.Status = GeneralStatus.Deleted;
            conversation.UpdatedAt = updatedAt;
        }
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        => _context.SaveChangesAsync(cancellationToken);

    private static IQueryable<Conversation> WithDetails(IQueryable<Conversation> query)
        => query.Include(x => x.Student)
            .Include(x => x.Instructor)
            .Include(x => x.Course);
}
