using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatNotificationTypeService : EntityServices<CAT_NotificationType>, ICatNotificationTypeService
    {
        public CatNotificationTypeService(INotificationTypeRepository repository) : base(repository)
        {
        }
    }
}
