using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class AiCourseIndexService : EntityServices<AiCourseIndex>, IAiCourseIndexService
{
    public AiCourseIndexService(IAiCourseIndexRepository repository) : base(repository)
    {
    }
}
