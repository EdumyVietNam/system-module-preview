using Presentation.Common.Constants;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    public class InstructorRequestService : EntityServices<InstructorRequest>, IInstructorRequestService
    {
        private readonly IApplicationUserRepository _userRepository;

        public InstructorRequestService(
            IInstructorRequestRepository repository,
            IApplicationUserRepository userRepository) : base(repository)
        {
            _userRepository = userRepository;
        }

        public List<InstructorRequestVM> MapToViewModels(IEnumerable<InstructorRequest> requests)
        {
            var records = requests.ToList();
            var userIds = records.Select(x => x.UserId).Distinct().ToArray();
            if (userIds.Length == 0) return new List<InstructorRequestVM>();

            var users = _userRepository.GetMany(x => userIds.Contains(x.Id))
                .ToDictionary(x => x.Id);

            return records.Select(x =>
            {
                users.TryGetValue(x.UserId, out var user);
                return Map(x, user);
            }).ToList();
        }

        public InstructorRequestGroupedVM GetAllGroupedByStatus()
            => GroupByStatus(GetMany(x => x.Status != GeneralStatus.Deleted));

        public InstructorRequestGroupedVM GetByUserGroupedByStatus(string userId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(userId);
            return GroupByStatus(GetMany(x => x.UserId == userId && x.Status != GeneralStatus.Deleted));
        }

        private InstructorRequestGroupedVM GroupByStatus(IEnumerable<InstructorRequest> requests)
        {
            var records = MapToViewModels(requests.Where(x => x.RequestStatus is >= 0 and <= 2));
            return new InstructorRequestGroupedVM
            {
                Pending = records.Where(x => x.RequestStatus == 0).ToList(),
                Approved = records.Where(x => x.RequestStatus == 1).ToList(),
                Denied = records.Where(x => x.RequestStatus == 2).ToList()
            };
        }

        private static InstructorRequestVM Map(InstructorRequest entity, ApplicationUser? user) => new()
        {
            Id = entity.Id,
            Code = entity.Code,
            Name = entity.Name,
            Description = entity.Description,
            UserId = entity.UserId,
            UserFullName = user?.FullName,
            UserEmail = user?.Email,
            UserPhoneNumber = user?.PhoneNumber,
            UserAvatarUrl = user?.AvatarUrl,
            UserDateOfBirth = user?.DateOfBirth,
            UserGender = user?.Gender,
            UserAddress = user?.Address,
            UserProvinceId = user?.ProvinceId,
            UserOccupationId = user?.OccupationId,
            UserLevelId = user?.LevelId,
            RequestStatus = entity.RequestStatus,
            Note = entity.Note,
            Status = entity.Status,
            CreatedAt = entity.CreatedAt,
            CreatedBy = entity.CreatedBy,
            UpdatedAt = entity.UpdatedAt,
            SortOrder = entity.SortOrder,
            IsDefault = entity.IsDefault
        };
    }
}
