using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class CourseSectionRepository : Repository<CourseSection>, ICourseSectionRepository
    {
        public CourseSectionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
