using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class ExamCommentRepository : Repository<ExamComment>, IExamCommentRepository
    {
        public ExamCommentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
