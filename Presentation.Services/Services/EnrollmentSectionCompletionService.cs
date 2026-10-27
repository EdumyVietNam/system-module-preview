using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class EnrollmentSectionCompletionService : EntityServices<EnrollmentSectionCompletion>, IEnrollmentSectionCompletionService
{
    public EnrollmentSectionCompletionService(IEnrollmentSectionCompletionRepository repository) : base(repository)
    {
    }
}
