using Presentation.Common.Constants;

namespace Presentation.Context.DTOs.Profile
{
    public class ProfileUpdateReq
    {
        public string FullName { get; set; } = null!;
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? Address { get; set; }
        public int? ProvinceId { get; set; }
        public int? OccupationId { get; set; }
        public int? LevelId { get; set; }
        public string? Description { get; set; }
    }
}