using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class ExamCategoryRepository : Repository<CAT_ExamCategory>, IExamCategoryRepository
    {
        public ExamCategoryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}