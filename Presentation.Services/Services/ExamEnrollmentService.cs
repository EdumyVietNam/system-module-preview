using Presentation.Models;
using Presentation.Repository;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class ExamEnrollmentService : EntityServices<ExamEnrollment>, IExamEnrollmentService
{
    public ExamEnrollmentService(IRepository<ExamEnrollment> repository) : base(repository)
    {
    }
}
