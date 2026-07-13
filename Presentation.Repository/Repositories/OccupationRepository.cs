using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class OccupationRepository : Repository<CAT_Occupation>, IOccupationRepository
    {
        public OccupationRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}