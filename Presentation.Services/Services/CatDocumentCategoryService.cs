using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatDocumentCategoryService : EntityServices<CAT_DocumentCategory>, ICatDocumentCategoryService
    {
        public CatDocumentCategoryService(IDocumentCategoryRepository repository) : base(repository)
        {
        }
    }
}