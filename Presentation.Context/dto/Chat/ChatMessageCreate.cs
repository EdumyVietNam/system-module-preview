using System.ComponentModel.DataAnnotations;

namespace Presentation.Context.DTOs.Chat;

public class ChatMessageCreate
{
    public Guid ClientMessageId { get; set; }

    [Required]
    [StringLength(4000, MinimumLength = 1)]
    public string Content { get; set; } = string.Empty;
}
