using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatDocumentTypeService : EntityServices<CAT_DocumentType>, ICatDocumentTypeService
    {
        public CatDocumentTypeService(IDocumentTypeRepository repository) : base(repository)
        {
        }
    }
}