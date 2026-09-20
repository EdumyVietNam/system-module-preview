using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class QuestionOptionService : EntityServices<QuestionOption>, IQuestionOptionService
    {
        public QuestionOptionService(IQuestionOptionRepository repository) : base(repository)
        {
        }
    }
}
