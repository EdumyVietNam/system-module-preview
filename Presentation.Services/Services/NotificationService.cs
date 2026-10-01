using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Notification;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Models;
using Presentation.Services.Hubs;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

/// <summary>
/// Dich vu qu ly notification. Xu ly luu tru vao database va push realtime qua SignalR.
/// Dang ky tu dong boi Autofac qua assembly scanning trong ServicesModule.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationService(
        ApplicationDbContext context,
        IHubContext<NotificationHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    /// <summary>
    /// Gui notification den nguoi dung cu the.
    /// </summary>
    /// <param name="request">Thong tin notification can gui bao gom: UserId, NotificationTypeCode, Title, Message, ...</param>
    /// <exception name="InvalidOperationException">NotificationType voi code cho truoc khong ton tai hoac inactive.</exception>
    public async Task PushNotificationAsync(PushNotificationRequest request)
    {
        var notification = string.IsNullOrWhiteSpace(request.EventKey)
            ? null
            : await _context.Notifications
                .Include(item => item.NotificationType)
                .Include(item => item.UserNotifications)
                .FirstOrDefaultAsync(item => item.EventKey == request.EventKey);
        CAT_NotificationType notificationType;
        UserNotification userNotification;
        if (notification is null)
        {
            notificationType = await _context.CAT_NotificationTypes
                .FirstOrDefaultAsync(item => item.Code == request.NotificationTypeCode
                    && item.Status == GeneralStatus.Active)
                ?? throw new InvalidOperationException(
                    $"NotificationType with code '{request.NotificationTypeCode}' not found or inactive.");
            notification = new Notification
            {
                NotificationType = notificationType,
                EventKey = request.EventKey,
                Title = request.Title,
                Content = request.Message,
                TemplateData = request.TemplateData,
                ActionUrl = request.ActionUrl,
                EntityId = request.EntityId,
                EntityType = request.EntityType,
                Status = GeneralStatus.Active
            };
            userNotification = new UserNotification
            {
                Notification = notification,
                UserId = request.UserId,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };
            _context.Notifications.Add(notification);
            _context.UserNotifications.Add(userNotification);
            await _context.SaveChangesAsync();
        }
        else
        {
            userNotification = notification.UserNotifications.SingleOrDefault(item => item.UserId == request.UserId)
                ?? throw new InvalidOperationException("EventKey belongs to another recipient.");
            notificationType = notification.NotificationType
                ?? throw new InvalidOperationException("Notification type is missing.");
        }

        // 4. Push notification qua SignalR Hub den client
        var payload = new NotificationResponse
        {
            Id = notification.Id,
            NotificationId = notification.Id,
            Title = notification.Title,
            Content = notification.Content,
            TemplateData = notification.TemplateData,
            ActionUrl = notification.ActionUrl,
            EntityId = notification.EntityId,
            EntityType = notification.EntityType,
            TypeCode = notificationType.Code ?? string.Empty,
            TypeName = notificationType.Name ?? string.Empty,
            Icon = notificationType.Icon,
            Color = notificationType.Color,
            IsRead = userNotification.IsRead,
            CreatedAt = userNotification.CreatedAt
        };

        await _hubContext.Clients.User(request.UserId)
            .SendAsync("NotificationReceived", payload);

        // TODO: Tich hop ban FCM/APNs Push Notification qua Background Job cho Mobile Offline
    }
}
