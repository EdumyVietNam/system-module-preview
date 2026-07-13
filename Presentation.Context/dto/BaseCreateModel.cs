using Presentation.Common.Constants;

namespace Presentation.Context.DTOs
{
    public class BaseCreateModel
    {
        public int Id { get; set; }
        public string? Code { get; set; } = string.Empty;
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
        public string? CreatedBy { get; set; } = "";

        public GeneralStatus Status { get; set; } = GeneralStatus.Active;
    }
}