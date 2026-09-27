using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.Chat;
using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Hubs;
using Presentation.Services.Interfaces;
using Presentation.Services.Services;
using Xunit;

namespace Presentation.Services.Tests;

public class ChatServiceTests
{
    private const string StudentId = "student-id";
    private const string InstructorId = "instructor-id";

    [Fact]
    public async Task CreateOrGet_RequiresActiveEnrollment()
    {
        var dependencies = CreateDependencies();
        SetupActiveUser(dependencies);
        SetupActiveCourse(dependencies);
        dependencies.Enrollments
            .Setup(x => x.HasActiveAsync(StudentId, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var exception = await Assert.ThrowsAsync<ChatServiceException>(() =>
            dependencies.Service.CreateOrGetAsync(StudentId, 10, CancellationToken.None));

        Assert.Equal(ChatError.EnrollmentRequired, exception.Error);
        dependencies.Conversations.Verify(x => x.Add(It.IsAny<Conversation>()), Times.Never);
    }

    [Fact]
    public async Task Send_ReturnsExistingMessage_ForIdempotentRetry()
    {
        var clientMessageId = Guid.NewGuid();
        var dependencies = CreateDependencies();
        SetupActiveUser(dependencies);
        dependencies.Conversations
            .Setup(x => x.GetForParticipantAsync(7, StudentId, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Conversation());
        dependencies.Messages
            .Setup(x => x.GetByClientMessageIdAsync(StudentId, clientMessageId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ChatMessage
            {
                Id = 42,
                ConversationId = 7,
                SenderId = StudentId,
                ClientMessageId = clientMessageId,
                Content = "hello"
            });

        var result = await dependencies.Service.SendAsync(StudentId, 7, new ChatMessageCreate
        {
            ClientMessageId = clientMessageId,
            Content = "hello"
        }, CancellationToken.None);

        Assert.False(result.Created);
        Assert.Equal(42, result.Message.Id);
        dependencies.Messages.Verify(x => x.Add(It.IsAny<ChatMessage>()), Times.Never);
        dependencies.Conversations.Verify(
            x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetMessages_UsesExclusiveCursor_AndReturnsChronologicalOrder()
    {
        var dependencies = CreateDependencies();
        SetupActiveUser(dependencies);
        dependencies.Conversations
            .Setup(x => x.GetForParticipantAsync(7, StudentId, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Conversation());
        dependencies.Messages
            .Setup(x => x.GetMessagesAsync(7, 100, 3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[] { Message(99), Message(98), Message(97) });

        var result = await dependencies.Service.GetMessagesAsync(
            StudentId, 7, 100, 2, CancellationToken.None);

        Assert.True(result.HasMore);
        Assert.Equal(98, result.NextCursor);
        Assert.Equal(new long[] { 98, 99 }, result.Records.Select(x => x.Id));
    }

    [Fact]
    public async Task GetMessages_HidesConversationFromNonParticipant()
    {
        var dependencies = CreateDependencies();
        SetupActiveUser(dependencies);
        dependencies.Conversations
            .Setup(x => x.GetForParticipantAsync(7, StudentId, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Conversation?)null);

        var exception = await Assert.ThrowsAsync<ChatServiceException>(() =>
            dependencies.Service.GetMessagesAsync(StudentId, 7, null, 20, CancellationToken.None));

        Assert.Equal(ChatError.ConversationNotFound, exception.Error);
        dependencies.Messages.Verify(x => x.GetMessagesAsync(
            It.IsAny<int>(), It.IsAny<long?>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task MarkRead_OnlyUsesValidatedConversationMessageBoundary()
    {
        var dependencies = CreateDependencies();
        SetupActiveUser(dependencies);
        dependencies.Conversations
            .Setup(x => x.GetForParticipantAsync(7, InstructorId, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Conversation());
        dependencies.Messages
            .Setup(x => x.GetAsync(7, 25, It.IsAny<CancellationToken>()))
            .ReturnsAsync(Message(25));
        dependencies.Messages
            .Setup(x => x.MarkReadAsync(
                7, InstructorId, 25, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);

        var result = await dependencies.Service.MarkReadAsync(
            InstructorId, 7, 25, CancellationToken.None);

        Assert.Equal(3, result.UpdatedCount);
        Assert.Equal(25, result.UpToMessageId);
        dependencies.Messages.Verify(x => x.MarkReadAsync(
            7, InstructorId, 25, It.IsAny<DateTime>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static ChatDependencies CreateDependencies()
    {
        var proxy = new Mock<IClientProxy>();
        proxy.Setup(x => x.SendCoreAsync(
                It.IsAny<string>(), It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        var clients = new Mock<IHubClients>();
        clients.Setup(x => x.Users(It.IsAny<IReadOnlyList<string>>())).Returns(proxy.Object);
        var hub = new Mock<IHubContext<ChatHub>>();
        hub.SetupGet(x => x.Clients).Returns(clients.Object);

        var dependencies = new ChatDependencies();
        var notificationDb = new ApplicationDbContext(
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);
        dependencies.Service = new ChatService(
            dependencies.Users.Object,
            dependencies.Courses.Object,
            dependencies.Enrollments.Object,
            dependencies.Conversations.Object,
            dependencies.Messages.Object,
            hub.Object,
            NullLogger<ChatService>.Instance,
            notificationDb);
        return dependencies;
    }

    private static void SetupActiveUser(ChatDependencies dependencies)
        => dependencies.Users
            .Setup(x => x.GetActiveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string id, CancellationToken _) => new ApplicationUser
            {
                Id = id,
                FullName = id,
                Status = GeneralStatus.Active
            });

    private static void SetupActiveCourse(ChatDependencies dependencies)
        => dependencies.Courses
            .Setup(x => x.GetActiveWithCreatorAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Course
            {
                Id = 10,
                Title = "Course",
                CreatorId = InstructorId,
                Creator = new ApplicationUser
                {
                    Id = InstructorId,
                    FullName = "Instructor",
                    Status = GeneralStatus.Active
                },
                Status = GeneralStatus.Active
            });

    private static Conversation Conversation() => new()
    {
        Id = 7,
        CourseId = 10,
        Course = new Course { Id = 10, Title = "Course" },
        StudentId = StudentId,
        Student = new ApplicationUser { Id = StudentId, FullName = "Student" },
        InstructorId = InstructorId,
        Instructor = new ApplicationUser { Id = InstructorId, FullName = "Instructor" },
        Status = GeneralStatus.Active
    };

    private static ChatMessage Message(long id) => new()
    {
        Id = id,
        ConversationId = 7,
        SenderId = StudentId,
        ClientMessageId = Guid.NewGuid(),
        Content = $"message-{id}"
    };

    private sealed class ChatDependencies
    {
        public Mock<IApplicationUserRepository> Users { get; } = new();
        public Mock<ICourseRepository> Courses { get; } = new();
        public Mock<IEnrollmentRepository> Enrollments { get; } = new();
        public Mock<IConversationRepository> Conversations { get; } = new();
        public Mock<IChatMessageRepository> Messages { get; } = new();
        public ChatService Service { get; set; } = null!;
    }
}
