using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class QuestionService : EntityServices<Question>, IQuestionService
    {
        public QuestionService(IQuestionRepository repository) : base(repository)
        {
        }
    }
}
