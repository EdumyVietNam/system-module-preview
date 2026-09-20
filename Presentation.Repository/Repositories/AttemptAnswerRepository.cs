using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class AttemptAnswerRepository : Repository<AttemptAnswer>, IAttemptAnswerRepository
    {
        public AttemptAnswerRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
