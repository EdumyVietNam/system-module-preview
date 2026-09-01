using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class NotificationTypeRepository : Repository<CAT_NotificationType>, INotificationTypeRepository
    {
        public NotificationTypeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
