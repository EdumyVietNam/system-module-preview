using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class AiChatSessionRepository : Repository<AiChatSession>, IAiChatSessionRepository
{
    public AiChatSessionRepository(ApplicationDbContext context) : base(context)
    {
    }
}
