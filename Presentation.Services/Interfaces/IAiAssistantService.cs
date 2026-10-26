using Presentation.Context.DTOs.AI;

namespace Presentation.Services.Interfaces;

public interface IAiAssistantService
{
    Task<AiAssistantResponse> AnswerAsync(
        string userId,
        int courseId,
        AiAssistantRequest request,
        string requestId,
        CancellationToken cancellationToken = default);

    Task<AiAssistantHistoryResponse> GetHistoryAsync(
        string userId,
        int courseId,
        string requestId,
        CancellationToken cancellationToken = default);
}
