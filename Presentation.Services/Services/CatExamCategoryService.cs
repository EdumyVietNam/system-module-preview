using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatExamCategoryService : EntityServices<CAT_ExamCategory>, ICatExamCategoryService
    {
        public CatExamCategoryService(IExamCategoryRepository repository) : base(repository)
        {
        }
    }
}