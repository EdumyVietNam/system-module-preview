using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class CourseEssaySubmissionRepository : Repository<CourseEssaySubmission>, ICourseEssaySubmissionRepository
    {
        public CourseEssaySubmissionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
