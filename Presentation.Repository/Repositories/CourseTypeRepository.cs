using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class CourseTypeRepository : Repository<CAT_CourseType>, ICourseTypeRepository
    {
        public CourseTypeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}