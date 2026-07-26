using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class ExamService : EntityServices<Exam>, IExamService
    {
        public ExamService(IExamRepository repository) : base(repository)
        {
        }
    }
}