using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class CourseEssayAssignmentRepository : Repository<CourseEssayAssignment>, ICourseEssayAssignmentRepository
    {
        public CourseEssayAssignmentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
