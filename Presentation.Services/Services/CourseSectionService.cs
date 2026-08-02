using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CourseSectionService : EntityServices<CourseSection>, ICourseSectionService
    {
        public CourseSectionService(ICourseSectionRepository repository) : base(repository)
        {
        }
    }
}
