using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class AiReindexOutboxRepository : Repository<AiReindexOutbox>, IAiReindexOutboxRepository
{
    public AiReindexOutboxRepository(ApplicationDbContext context) : base(context)
    {
    }
}
