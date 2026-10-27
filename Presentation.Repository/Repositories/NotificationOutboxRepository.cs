using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class NotificationOutboxRepository : Repository<NotificationOutbox>, INotificationOutboxRepository
{
    public NotificationOutboxRepository(ApplicationDbContext context) : base(context)
    {
    }
}
