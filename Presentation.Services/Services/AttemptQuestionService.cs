using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class AttemptQuestionService : EntityServices<AttemptQuestion>, IAttemptQuestionService
    {
        public AttemptQuestionService(IAttemptQuestionRepository repository) : base(repository)
        {
        }
    }
}
