using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Notification;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

/// <summary>
/// Implementation quản lý thông báo của người dùng.
/// </summary>
public class UserNotificationService : IUserNotificationService
{
    /// <inheritdoc />
    public Task<int> GetUnreadCountAsync(string userId) =>
        _context.UserNotifications.AsNoTracking()
            .CountAsync(item => item.UserId == userId && !item.IsRead);
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UserNotificationService(
        ApplicationDbContext context,
        IMapper mapper)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <inheritdoc />
    public async Task<PagingResponse<UserNotificationVM>> GetMyNotificationsAsync(
        string userId,
        PagingRequest request)
    {
        var query = _context.UserNotifications
            .AsNoTracking()
            .Include(un => un.Notification)
            .ThenInclude(n => n!.NotificationType)
            .Where(un => un.UserId == userId)
            .OrderByDescending(un => un.CreatedAt)
            .ThenByDescending(un => un.NotificationId);

        var totalRecords = await query.CountAsync();

        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync();

        return new PagingResponse<UserNotificationVM>
        {
            PageNumber = request.PageNumber,
            TotalRecords = totalRecords,
            Records = _mapper.Map<List<UserNotificationVM>>(items)
        };
    }

    /// <inheritdoc />
    public async Task<UserNotificationVM?> GetByIdAsync(string userId, int notificationId)
    {
        var entity = await _context.UserNotifications
            .AsNoTracking()
            .Include(un => un.Notification)
            .ThenInclude(n => n!.NotificationType)
            .FirstOrDefaultAsync(un =>
                un.UserId == userId &&
                un.NotificationId == notificationId);

        return entity == null ? null : _mapper.Map<UserNotificationVM>(entity);
    }

    /// <inheritdoc />
    public async Task<bool> MarkAsReadAsync(string userId, MarkAsReadRequest request)
    {
        var ids = request.NotificationIds
            .Where(id => id > 0)
            .Distinct()
            .ToList();

        if (!ids.Any())
            return true;

        var unreadItems = await _context.UserNotifications
            .Where(un =>
                un.UserId == userId &&
                ids.Contains(un.NotificationId) &&
                !un.IsRead)
            .ToListAsync();

        if (!unreadItems.Any())
            return true;

        foreach (var item in unreadItems)
        {
            item.IsRead = true;
            item.ReadAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public Task<int> MarkAllAsReadAsync(string userId)
    {
        var readAt = DateTime.UtcNow;
        return _context.UserNotifications
            .Where(item => item.UserId == userId && !item.IsRead)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.IsRead, true)
                .SetProperty(item => item.ReadAt, (DateTime?)readAt));
    }
}
