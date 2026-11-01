using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CourseEssaySubmissionService : EntityServices<CourseEssaySubmission>, ICourseEssaySubmissionService
    {
        public CourseEssaySubmissionService(ICourseEssaySubmissionRepository repository) : base(repository)
        {
        }
    }
}
