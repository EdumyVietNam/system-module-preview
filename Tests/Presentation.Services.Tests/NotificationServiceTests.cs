using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Moq;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Notification;
using Presentation.Models;
using Presentation.Services.Hubs;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

/// <summary>Kiểm tra liên kết danh mục và chống tạo thông báo trùng khi gửi lại.</summary>
public class NotificationServiceTests
{
    /// <summary>Một sự kiện gửi lại vẫn chỉ có một notification liên kết với catalog.</summary>
    [Fact]
    public async Task PushNotification_RetryKeepsSingleCatalogLinkedNotification()
    {
        await using var db = CreateContext();
        db.CAT_NotificationTypes.Add(new CAT_NotificationType
        {
            Code = NotificationType.PaymentSuccess,
            Name = "Thanh toán thành công",
            Status = GeneralStatus.Active
        });
        await db.SaveChangesAsync();

        var client = new Mock<IClientProxy>();
        client.Setup(proxy => proxy.SendCoreAsync(
                It.IsAny<string>(), It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var clients = new Mock<IHubClients>();
        clients.Setup(group => group.User("user-1")).Returns(client.Object);
        var hub = new Mock<IHubContext<NotificationHub>>();
        hub.SetupGet(context => context.Clients).Returns(clients.Object);
        var service = new NotificationService(db, hub.Object);
        var request = new PushNotificationRequest
        {
            EventKey = "payment:42:buyer",
            UserId = "user-1",
            NotificationTypeCode = NotificationType.PaymentSuccess,
            Title = "Thanh toán thành công",
            Message = "Đơn hàng đã được thanh toán.",
            TemplateData = """{"orderCode":"42"}"""
        };

        await service.PushNotificationAsync(request);
        await service.PushNotificationAsync(request);

        var notification = Assert.Single(await db.Notifications.ToListAsync());
        Assert.Equal(NotificationType.PaymentSuccess,
            (await db.CAT_NotificationTypes.FindAsync(notification.NotificationTypeId))?.Code);
        Assert.Equal(request.TemplateData, notification.TemplateData);
        Assert.Single(await db.UserNotifications.ToListAsync());
        client.Verify(proxy => proxy.SendCoreAsync(
            "NotificationReceived", It.IsAny<object?[]>(), It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }

    private static ApplicationDbContext CreateContext() =>
        new(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}
