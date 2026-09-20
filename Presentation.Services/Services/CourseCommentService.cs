using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CourseCommentService : EntityServices<CourseComment>, ICourseCommentService
    {
        public CourseCommentService(ICourseCommentRepository repository) : base(repository)
        {
        }
    }
}
