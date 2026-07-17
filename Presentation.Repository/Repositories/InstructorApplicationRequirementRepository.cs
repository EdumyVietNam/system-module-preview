using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories
{
    public class InstructorApplicationRequirementRepository : Repository<CAT_InstructorApplicationRequirement>, IInstructorApplicationRequirementRepository
    {
        public InstructorApplicationRequirementRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}