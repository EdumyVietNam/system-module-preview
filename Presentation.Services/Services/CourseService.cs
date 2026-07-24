using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CourseService : EntityServices<Course>, ICourseService
    {
        public CourseService(ICourseRepository repository) : base(repository)
        {
        }
    }
}