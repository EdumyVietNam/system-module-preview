using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatSubjectCategoryService : EntityServices<CAT_SubjectCategory>, ICatSubjectCategoryService
    {
        public CatSubjectCategoryService(ISubjectCategoryRepository repository) : base(repository)
        {
        }
    }
}