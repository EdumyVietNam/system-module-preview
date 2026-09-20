using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class ExamCommentService : EntityServices<ExamComment>, IExamCommentService
    {
        public ExamCommentService(IExamCommentRepository repository) : base(repository)
        {
        }
    }
}
