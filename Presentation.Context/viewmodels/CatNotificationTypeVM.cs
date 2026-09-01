using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    public class CatNotificationTypeVM
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public string? Color { get; set; }
        public bool IsDefault { get; set; }
        public int SortOrder { get; set; }

        public GeneralStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
