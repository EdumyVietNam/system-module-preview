using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CourseEssayAssignmentService : EntityServices<CourseEssayAssignment>, ICourseEssayAssignmentService
    {
        public CourseEssayAssignmentService(ICourseEssayAssignmentRepository repository) : base(repository)
        {
        }
    }
}
