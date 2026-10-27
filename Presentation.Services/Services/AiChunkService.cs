using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class AiChunkService : EntityServices<AiChunk>, IAiChunkService
{
    public AiChunkService(IAiChunkRepository repository) : base(repository)
    {
    }
}
