using Presentation.Context.CoreDBModelContext;
using Presentation.Models;
using Presentation.Repository.Interfaces;

namespace Presentation.Repository.Repositories;

public class AiChatHistoryRepository : Repository<AiChatHistory>, IAiChatHistoryRepository
{
    public AiChatHistoryRepository(ApplicationDbContext context) : base(context)
    {
    }
}
