using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class DocumentCategoryRepository : Repository<CAT_DocumentCategory>, IDocumentCategoryRepository
    {
        public DocumentCategoryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}