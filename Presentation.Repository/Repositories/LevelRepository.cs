using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class LevelRepository : Repository<CAT_Level>, ILevelRepository
    {
        public LevelRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
