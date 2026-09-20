using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class ExamAttemptService : EntityServices<ExamAttempt>, IExamAttemptService
    {
        public ExamAttemptService(IExamAttemptRepository repository) : base(repository)
        {
        }
    }
}
