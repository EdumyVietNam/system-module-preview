using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class ExamAttemptRepository : Repository<ExamAttempt>, IExamAttemptRepository
    {
        public ExamAttemptRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
