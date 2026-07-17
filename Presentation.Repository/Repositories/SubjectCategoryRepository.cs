using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class SubjectCategoryRepository : Repository<CAT_SubjectCategory>, ISubjectCategoryRepository
    {
        public SubjectCategoryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}