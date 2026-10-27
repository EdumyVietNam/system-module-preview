using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services;

public class ConversationService : EntityServices<Conversation>, IConversationService
{
    public ConversationService(IConversationRepository repository) : base(repository)
    {
    }
}
