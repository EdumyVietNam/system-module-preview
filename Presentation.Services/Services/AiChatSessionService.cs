using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class AiChatSessionService : EntityServices<AiChatSession>, IAiChatSessionService
{
    public AiChatSessionService(IAiChatSessionRepository repository) : base(repository)
    {
    }
}
