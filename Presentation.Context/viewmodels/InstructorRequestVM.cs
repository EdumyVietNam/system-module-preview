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

    public class InstructorRequestGroupedVM
    {
        public List<InstructorRequestVM> Pending { get; set; } = new();
        public List<InstructorRequestVM> Approved { get; set; } = new();
        public List<InstructorRequestVM> Denied { get; set; } = new();
    }
}
