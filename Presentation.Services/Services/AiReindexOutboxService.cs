using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class AiReindexOutboxService : EntityServices<AiReindexOutbox>, IAiReindexOutboxService
{
    public AiReindexOutboxService(IAiReindexOutboxRepository repository) : base(repository)
    {
    }
}
