using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class ExamEnrollmentRepository : Repository<ExamEnrollment>, IExamEnrollmentRepository
{
    public ExamEnrollmentRepository(ApplicationDbContext context) : base(context)
    {
    }
}
