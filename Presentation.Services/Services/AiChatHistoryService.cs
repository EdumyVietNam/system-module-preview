using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class AiChatHistoryService : EntityServices<AiChatHistory>, IAiChatHistoryService
{
    public AiChatHistoryService(IAiChatHistoryRepository repository) : base(repository)
    {
    }
}
