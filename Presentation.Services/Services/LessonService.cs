using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class LessonService : EntityServices<Lesson>, ILessonService
    {
        public LessonService(ILessonRepository repository) : base(repository)
        {
        }
    }
}
