using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class CatInstructorApplicationRequirementService : EntityServices<CAT_InstructorApplicationRequirement>, ICatInstructorApplicationRequirementService
    {
        public CatInstructorApplicationRequirementService(IInstructorApplicationRequirementRepository repository) : base(repository)
        {
        }
    }
}