using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    /// <summary>
    /// Safe current-user profile returned to authenticated clients.
    /// Catalog references are shallow to avoid serializing navigation cycles.
    /// </summary>
    public class CurrentProfileVM
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool EmailConfirmed { get; set; }
        public string? PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? AvatarUrl { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? Address { get; set; }
        public int? ProvinceId { get; set; }
        public int? OccupationId { get; set; }
        public int? LevelId { get; set; }
        public ProfileCatalogItemVM? Province { get; set; }
        public ProfileCatalogItemVM? Occupation { get; set; }
        public ProfileCatalogItemVM? Level { get; set; }
        public IReadOnlyCollection<string> Roles { get; set; } = Array.Empty<string>();
        public GeneralStatus Status { get; set; }
        public bool IsGoogleLinked { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public bool LockoutEnabled { get; set; }
        public DateTimeOffset? LockoutEnd { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class ProfileCatalogItemVM
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public GeneralStatus Status { get; set; }
        public int? ParentId { get; set; }
    }
}
