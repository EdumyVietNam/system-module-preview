using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Presentation.Common.Constants;
using Presentation.Context.CoreDBModelContext;
using Presentation.Context.DTOs.Chat;
using Presentation.Models;
using Presentation.Repository.Repositories;
using Presentation.Services.Hubs;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

public sealed class ChatPersistenceTests
{
    [Fact]
    public async Task ConversationAndMessages_PersistWithUnreadAndBidirectionalOutbox()
    {
        await using var fixture = await Fixture.CreateAsync();
        var service = fixture.Service;
        var room = await service.CreateOrGetAsync("chat-student", 901, CancellationToken.None);
        Assert.Equal(room.Id, (await service.CreateOrGetAsync("chat-student", 901, CancellationToken.None)).Id);
        var uuid = Guid.NewGuid();
        var sent = await service.SendAsync("chat-student", room.Id, new() { ClientMessageId = uuid, Content = " question " }, CancellationToken.None);
        Assert.True(sent.Created);
        Assert.Equal("question", sent.Message.Content);
        var retry = await service.SendAsync("chat-student", room.Id, new() { ClientMessageId = uuid, Content = "question" }, CancellationToken.None);
        Assert.False(retry.Created);
        Assert.Equal(sent.Message.Id, retry.Message.Id);
        Assert.Equal(1, (await service.GetUnreadCountAsync("chat-instructor", CancellationToken.None)).UnreadCount);
        await service.MarkReadAsync("chat-instructor", room.Id, sent.Message.Id, CancellationToken.None);
        Assert.Equal(0, (await service.GetUnreadCountAsync("chat-instructor", CancellationToken.None)).UnreadCount);
        await service.SendAsync("chat-instructor", room.Id, new() { ClientMessageId = Guid.NewGuid(), Content = "answer" }, CancellationToken.None);
        var outbox = await fixture.Db.NotificationOutbox.ToListAsync();
        Assert.Equal(2, outbox.Count);
        Assert.Contains(outbox, x => x.RecipientUserId == "chat-student");
        Assert.Contains(outbox, x => x.RecipientUserId == "chat-instructor");
        Assert.All(outbox, x => Assert.Equal($"/messages/{room.Id}", x.ActionUrl));
        var enrollment = await fixture.Db.Enrollments.SingleAsync(x => x.UserId == "chat-student");
        enrollment.Status = GeneralStatus.InActive;
        await fixture.Db.SaveChangesAsync();
        Assert.False((await service.GetAsync("chat-instructor", room.Id, CancellationToken.None)).CanSendMessage);
        var error = await Assert.ThrowsAsync<ChatServiceException>(() => service.SendAsync("chat-instructor", room.Id,
            new() { ClientMessageId = Guid.NewGuid(), Content = "blocked" }, CancellationToken.None));
        Assert.Equal(ChatError.SendDisabled, error.Error);
        Assert.Equal(2, (await service.GetMessagesAsync("chat-student", room.Id, null, 30, CancellationToken.None)).Records.Count);
    }

    [Fact]
    public async Task FailedOutboxInsert_RollsBackMessageAndLastActivity()
    {
        await using var fixture = await Fixture.CreateAsync();
        var room = await fixture.Service.CreateOrGetAsync("chat-student", 901, CancellationToken.None);
        var uuid = Guid.NewGuid();
        fixture.Db.NotificationOutbox.Add(new NotificationOutbox {
            EventKey = $"chat:chat-student:{uuid}:recipient:chat-instructor", RecipientUserId = "chat-instructor", TypeCode = "CHAT_MESSAGE_RECEIVED"
        });
        await fixture.Db.SaveChangesAsync();
        await Assert.ThrowsAsync<DbUpdateException>(() => fixture.Service.SendAsync("chat-student", room.Id,
            new() { ClientMessageId = uuid, Content = "must roll back" }, CancellationToken.None));
        fixture.Db.ChangeTracker.Clear();
        Assert.Empty(await fixture.Db.ChatMessages.ToListAsync());
        Assert.Null((await fixture.Db.Conversations.SingleAsync()).LastMessageAt);
        Assert.Single(await fixture.Db.NotificationOutbox.ToListAsync());
    }

    [Fact]
    public async Task CursorAndInboxOrdering_UseMessageActivity()
    {
        await using var fixture = await Fixture.CreateAsync();
        var first = await fixture.Service.CreateOrGetAsync("chat-student", 901, CancellationToken.None);
        fixture.Db.Courses.Add(new Course { Id = 902, CreatorId = "chat-instructor", CourseTypeId = 901, Title = "Another", Status = GeneralStatus.Active });
        fixture.Db.Enrollments.Add(new Enrollment { UserId = "chat-student", CourseId = 902, Status = GeneralStatus.Active });
        await fixture.Db.SaveChangesAsync();
        await fixture.Service.CreateOrGetAsync("chat-student", 902, CancellationToken.None);
        for (var index = 0; index < 4; index++) await fixture.Service.SendAsync("chat-student", first.Id,
            new() { ClientMessageId = Guid.NewGuid(), Content = $"message-{index}" }, CancellationToken.None);
        var rooms = await fixture.Service.GetPageAsync("chat-instructor", 1, 20, null, CancellationToken.None);
        Assert.Equal(first.Id, rooms.Records[0].Id);
        var forward = await fixture.Service.GetMessagesAsync("chat-student", first.Id, null, 2, CancellationToken.None, 0);
        Assert.True(forward.HasMore);
        var next = await fixture.Service.GetMessagesAsync("chat-student", first.Id, null, 2, CancellationToken.None, forward.NextCursor);
        Assert.False(next.HasMore);
        Assert.Equal(4, forward.Records.Concat(next.Records).Select(x => x.Id).Distinct().Count());
        var older = await fixture.Service.GetMessagesAsync("chat-student", first.Id, next.Records[0].Id, 30, CancellationToken.None);
        Assert.Equal(forward.Records.Select(x => x.Id), older.Records.Select(x => x.Id));
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly SqliteConnection _connection;
        public ApplicationDbContext Db { get; }
        public ChatService Service { get; }
        private Fixture(SqliteConnection connection, ApplicationDbContext db)
        {
            _connection = connection; Db = db;
            var proxy = new Mock<IClientProxy>();
            proxy.Setup(x => x.SendCoreAsync(It.IsAny<string>(), It.IsAny<object?[]>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            var clients = new Mock<IHubClients>();
            clients.Setup(x => x.Users(It.IsAny<IReadOnlyList<string>>())).Returns(proxy.Object);
            var hub = new Mock<IHubContext<ChatHub>>(); hub.SetupGet(x => x.Clients).Returns(clients.Object);
            Service = new ChatService(new ApplicationUserRepository(db), new CourseRepository(db), new EnrollmentRepository(db),
                new ConversationRepository(db), new ChatMessageRepository(db), hub.Object, NullLogger<ChatService>.Instance, db);
        }
        public static async Task<Fixture> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:"); await connection.OpenAsync();
            var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(connection).Options);
            await db.Database.EnsureCreatedAsync();
            db.Users.AddRange(new ApplicationUser { Id = "chat-student", UserName = "chat-student", FullName = "Student", Status = GeneralStatus.Active },
                new ApplicationUser { Id = "chat-instructor", UserName = "chat-instructor", FullName = "Instructor", Status = GeneralStatus.Active });
            db.CAT_CourseTypes.Add(new CAT_CourseType { Id = 901, Name = "Chat test", Status = GeneralStatus.Active });
            db.Courses.Add(new Course { Id = 901, CreatorId = "chat-instructor", CourseTypeId = 901, Title = "Chat test", Status = GeneralStatus.Active });
            db.Enrollments.Add(new Enrollment { UserId = "chat-student", CourseId = 901, Status = GeneralStatus.Active });
            await db.SaveChangesAsync(); return new Fixture(connection, db);
        }
        public async ValueTask DisposeAsync() { await Db.DisposeAsync(); await _connection.DisposeAsync(); }
    }
}
