using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class AiReindexJobService : EntityServices<AiReindexJob>, IAiReindexJobService
{
    public AiReindexJobService(IAiReindexJobRepository repository) : base(repository)
    {
    }
}
