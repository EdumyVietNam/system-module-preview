using System.ComponentModel.DataAnnotations;

namespace Presentation.Context.DTOs.Chat;

public class ChatConversationCreate
{
    [Range(1, int.MaxValue)]
    public int CourseId { get; set; }
}
