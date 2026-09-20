using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class InstructorRequestRepository : Repository<InstructorRequest>, IInstructorRequestRepository
    {
        public InstructorRequestRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
