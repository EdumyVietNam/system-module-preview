using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatCourseTypeService : EntityServices<CAT_CourseType>, ICatCourseTypeService
    {
        public CatCourseTypeService(ICourseTypeRepository repository) : base(repository)
        {
        }
    }
}