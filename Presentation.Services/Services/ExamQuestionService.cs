using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class ExamQuestionService : EntityServices<ExamQuestion>, IExamQuestionService
    {
        public ExamQuestionService(IExamQuestionRepository repository) : base(repository)
        {
        }
    }
}
