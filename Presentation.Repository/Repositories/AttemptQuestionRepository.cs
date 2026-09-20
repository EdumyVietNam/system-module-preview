using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class AttemptQuestionRepository : Repository<AttemptQuestion>, IAttemptQuestionRepository
    {
        public AttemptQuestionRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
