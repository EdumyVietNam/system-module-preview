namespace Presentation.Context.DTOs.NotificationType
{
    public class NotificationTypeCreate : BaseCreateModel
    {
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }
    }
}
