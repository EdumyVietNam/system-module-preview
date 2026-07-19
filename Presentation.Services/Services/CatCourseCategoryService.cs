using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatCourseCategoryService : EntityServices<CAT_CourseCategory>, ICatCourseCategoryService
    {
        public CatCourseCategoryService(ICourseCategoryRepository repository) : base(repository)
        {
        }
    }
}