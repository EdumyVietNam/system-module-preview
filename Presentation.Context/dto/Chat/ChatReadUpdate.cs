using System.ComponentModel.DataAnnotations;

namespace Presentation.Context.DTOs.Chat;

public class ChatReadUpdate
{
    [Range(1, long.MaxValue)]
    public long UpToMessageId { get; set; }
}
