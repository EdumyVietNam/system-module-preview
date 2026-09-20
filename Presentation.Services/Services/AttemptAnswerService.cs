using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class AttemptAnswerService : EntityServices<AttemptAnswer>, IAttemptAnswerService
    {
        public AttemptAnswerService(IAttemptAnswerRepository repository) : base(repository)
        {
        }
    }
}
