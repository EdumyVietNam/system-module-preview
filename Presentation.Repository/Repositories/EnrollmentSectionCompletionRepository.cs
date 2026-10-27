using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class EnrollmentSectionCompletionRepository : Repository<EnrollmentSectionCompletion>, IEnrollmentSectionCompletionRepository
{
    public EnrollmentSectionCompletionRepository(ApplicationDbContext context) : base(context)
    {
    }
}
