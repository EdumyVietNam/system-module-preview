using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using AutoMapper;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

/// <summary>Kiểm tra thao tác đánh dấu toàn bộ thông báo đã đọc trên cơ sở dữ liệu quan hệ.</summary>
public class UserNotificationServiceTests
{
    /// <summary>Chỉ thông báo chưa đọc của user hiện tại được cập nhật, kể cả ngoài trang đầu.</summary>
    [Fact]
    public async Task MarkAllAsRead_UpdatesOnlyCurrentUsersUnreadNotifications()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE "UserNotifications" (
                "UserId" TEXT NOT NULL,
                "NotificationId" INTEGER NOT NULL,
                "IsRead" INTEGER NOT NULL,
                "ReadAt" TEXT NULL,
                "CreatedAt" TEXT NOT NULL,
                PRIMARY KEY ("UserId", "NotificationId")
            )
            """);

        var previousReadAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        db.UserNotifications.AddRange(Enumerable.Range(1, 12).Select(id => new UserNotification
        {
            UserId = "user-a",
            NotificationId = id
        }));
        db.UserNotifications.Add(new UserNotification
        {
            UserId = "user-a",
            NotificationId = 13,
            IsRead = true,
            ReadAt = previousReadAt
        });
        db.UserNotifications.Add(new UserNotification
        {
            UserId = "user-b",
            NotificationId = 1
        });
        await db.SaveChangesAsync();

        var service = new UserNotificationService(db, Mock.Of<IMapper>());
        Assert.Equal(12, await service.MarkAllAsReadAsync("user-a"));
        db.ChangeTracker.Clear();

        var firstUsersItems = await db.UserNotifications
            .Where(item => item.UserId == "user-a")
            .OrderBy(item => item.NotificationId)
            .ToListAsync();
        Assert.All(firstUsersItems.Take(12), item =>
        {
            Assert.True(item.IsRead);
            Assert.NotNull(item.ReadAt);
        });
        Assert.Equal(previousReadAt, firstUsersItems[12].ReadAt);
        var otherUsersItem = await db.UserNotifications.SingleAsync(item => item.UserId == "user-b");
        Assert.False(otherUsersItem.IsRead);
        Assert.Null(otherUsersItem.ReadAt);
        Assert.Equal(0, await service.MarkAllAsReadAsync("user-a"));
    }
}
