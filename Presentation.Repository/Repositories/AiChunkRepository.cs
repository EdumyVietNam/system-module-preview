using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class AiChunkRepository : Repository<AiChunk>, IAiChunkRepository
{
    public AiChunkRepository(ApplicationDbContext context) : base(context)
    {
    }
}
