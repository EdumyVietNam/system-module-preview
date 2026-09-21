using Presentation.Common.Constants;

namespace Presentation.Context.ViewModels
{
    public class InstructorRequestVM
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? UserFullName { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPhoneNumber { get; set; }
        public string? UserAvatarUrl { get; set; }
        public DateTime? UserDateOfBirth { get; set; }
        public Gender? UserGender { get; set; }
        public string? UserAddress { get; set; }
        public int? UserProvinceId { get; set; }
        public int? UserOccupationId { get; set; }
        public int? UserLevelId { get; set; }
        public int RequestStatus { get; set; }
        public string? Note { get; set; }
        public GeneralStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? SortOrder { get; set; }
        public bool? IsDefault { get; set; }
    }

    public class InstructorRequestPaginationVM : InstructorRequestVM
    {
        public InstructorRequestUserVM? User { get; set; }
    }

    public class InstructorRequestUserVM
    {
        public string Id { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? AvatarUrl { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public Gender? Gender { get; set; }
        public string? Address { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public GeneralStatus Status { get; set; }
        public int? ProvinceId { get; set; }
        public CatProvinceVM? Province { get; set; }
        public int? OccupationId { get; set; }
        public CatOccupationVM? Occupation { get; set; }
        public int? LevelId { get; set; }
        public CatLevelVM? Level { get; set; }
        public List<InstructorRequestDocumentVM> Documents { get; set; } = new();
    }

    public class InstructorRequestDocumentVM
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int ApplicationTypeId { get; set; }
        public CatInstructorApplicationRequirementVM? ApplicationType { get; set; }
        public string? FileName { get; set; }
        public string? FileUrl { get; set; }
        public DateTime UploadedAt { get; set; }
        public GeneralStatus Status { get; set; }
    }

    public class InstructorRequestGroupedVM
    {
        public List<InstructorRequestVM> Pending { get; set; } = new();
        public List<InstructorRequestVM> Approved { get; set; } = new();
        public List<InstructorRequestVM> Denied { get; set; } = new();
    }
}
