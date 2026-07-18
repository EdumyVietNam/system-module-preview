using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    public class ProfileVM
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? Address { get; set; }
        public int? ProvinceId { get; set; }
        public int? OccupationId { get; set; }
        public int? LevelId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
