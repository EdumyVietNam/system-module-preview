using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class NotificationOutboxService : EntityServices<NotificationOutbox>, INotificationOutboxService
{
    public NotificationOutboxService(INotificationOutboxRepository repository) : base(repository)
    {
    }
}
