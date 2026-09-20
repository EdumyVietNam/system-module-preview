using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatLevelService : EntityServices<CAT_Level>, ICatLevelService
    {
        public CatLevelService(ILevelRepository repository) : base(repository)
        {
        }
    }
}
