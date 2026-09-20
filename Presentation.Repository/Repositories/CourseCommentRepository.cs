using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class CourseCommentRepository : Repository<CourseComment>, ICourseCommentRepository
    {
        public CourseCommentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
