using Microsoft.EntityFrameworkCore;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;
using Presentation.Services.interfaces;

namespace Presentation.Services.Services
{
    public class InstructorRequestService : EntityServices<InstructorRequest>, IInstructorRequestService
    {
        private readonly IApplicationUserRepository _userRepository;
        private readonly IUserDocumentService _userDocumentService;
        private readonly IProvinceService _provinceService;
        private readonly ICatOccupationService _occupationService;
        private readonly ICatLevelService _levelService;
        private readonly ICatInstructorApplicationRequirementService _applicationRequirementService;

        public InstructorRequestService(
            IInstructorRequestRepository repository,
            IApplicationUserRepository userRepository,
            IUserDocumentService userDocumentService,
            IProvinceService provinceService,
            ICatOccupationService occupationService,
            ICatLevelService levelService,
            ICatInstructorApplicationRequirementService applicationRequirementService) : base(repository)
        {
            _userRepository = userRepository;
            _userDocumentService = userDocumentService;
            _provinceService = provinceService;
            _occupationService = occupationService;
            _levelService = levelService;
            _applicationRequirementService = applicationRequirementService;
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

        public PagingResponse<InstructorRequestPaginationVM> GetPagination(PagingRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            var query = GetMany(x => x.Status != GeneralStatus.Deleted).AsNoTracking();
            var pageNumber = Math.Max(1, request.PageNumber);
            if (string.IsNullOrWhiteSpace(request.Keyword))
            {
                var totalRecords = query.Count();
                var page = query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id)
                    .Skip((pageNumber - 1) * request.PageSize).Take(request.PageSize).ToList();
                var pageUserIds = page.Select(x => x.UserId).Distinct().ToArray();
                var pageUsers = pageUserIds.Length == 0
                    ? new Dictionary<string, ApplicationUser>()
                    : _userRepository.GetMany(x => pageUserIds.Contains(x.Id)).AsNoTracking().ToDictionary(x => x.Id);
                return new PagingResponse<InstructorRequestPaginationVM>
                {
                    Records = MapPaginationRecords(page, pageUsers),
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber
                };
            }

            // Applicant details participate in normalized client-side search.
            var entities = query.ToList();
            var userIds = entities.Select(x => x.UserId).Distinct().ToArray();
            var users = userIds.Length == 0
                ? new Dictionary<string, ApplicationUser>()
                : _userRepository.GetMany(x => userIds.Contains(x.Id)).ToDictionary(x => x.Id);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                entities = entities.Where(x =>
                {
                    users.TryGetValue(x.UserId, out var user);
                    return VietnameseStringHelper.ContainsNormalized(x.Code, keyword)
                        || VietnameseStringHelper.ContainsNormalized(x.Name, keyword)
                        || x.UserId.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                        || VietnameseStringHelper.ContainsNormalized(user?.FullName, keyword)
                        || VietnameseStringHelper.ContainsNormalized(user?.Email, keyword);
                }).ToList();
            }

            var pageEntities = entities.OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Skip((pageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return new PagingResponse<InstructorRequestPaginationVM>
            {
                Records = MapPaginationRecords(pageEntities, users),
                TotalRecords = entities.Count,
                PageNumber = pageNumber
            };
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

        private List<InstructorRequestPaginationVM> MapPaginationRecords(
            IReadOnlyCollection<InstructorRequest> requests,
            IReadOnlyDictionary<string, ApplicationUser> users)
        {
            var pageUserIds = requests.Select(x => x.UserId).Distinct().ToArray();
            if (pageUserIds.Length == 0) return new List<InstructorRequestPaginationVM>();

            var pageUsers = pageUserIds
                .Where(users.ContainsKey)
                .Select(id => users[id])
                .ToList();

            var provinceIds = pageUsers.Where(x => x.ProvinceId.HasValue)
                .Select(x => x.ProvinceId!.Value).Distinct().ToArray();
            var occupationIds = pageUsers.Where(x => x.OccupationId.HasValue)
                .Select(x => x.OccupationId!.Value).Distinct().ToArray();
            var levelIds = pageUsers.Where(x => x.LevelId.HasValue)
                .Select(x => x.LevelId!.Value).Distinct().ToArray();

            var provinces = provinceIds.Length == 0
                ? new Dictionary<int, CAT_Province>()
                : _provinceService.GetMany(x => provinceIds.Contains(x.Id)).ToDictionary(x => x.Id);
            var occupations = occupationIds.Length == 0
                ? new Dictionary<int, CAT_Occupation>()
                : _occupationService.GetMany(x => occupationIds.Contains(x.Id)).ToDictionary(x => x.Id);
            var levels = levelIds.Length == 0
                ? new Dictionary<int, CAT_Level>()
                : _levelService.GetMany(x => levelIds.Contains(x.Id)).ToDictionary(x => x.Id);

            var documents = _userDocumentService.GetMany(x =>
                    pageUserIds.Contains(x.UserId) && x.Status != GeneralStatus.Deleted)
                .OrderByDescending(x => x.UploadedAt)
                .ThenByDescending(x => x.Id)
                .ToList();
            var applicationTypeIds = documents.Select(x => x.ApplicationTypeId).Distinct().ToArray();
            var applicationTypes = applicationTypeIds.Length == 0
                ? new Dictionary<int, CAT_InstructorApplicationRequirement>()
                : _applicationRequirementService.GetMany(x => applicationTypeIds.Contains(x.Id))
                    .ToDictionary(x => x.Id);
            var documentsByUser = documents.GroupBy(x => x.UserId)
                .ToDictionary(x => x.Key, x => x.ToList());

            return requests.Select(entity =>
            {
                users.TryGetValue(entity.UserId, out var user);
                return MapPaginationRecord(
                    entity,
                    user,
                    provinces,
                    occupations,
                    levels,
                    documentsByUser,
                    applicationTypes);
            }).ToList();
        }

        private static InstructorRequestPaginationVM MapPaginationRecord(
            InstructorRequest entity,
            ApplicationUser? user,
            IReadOnlyDictionary<int, CAT_Province> provinces,
            IReadOnlyDictionary<int, CAT_Occupation> occupations,
            IReadOnlyDictionary<int, CAT_Level> levels,
            IReadOnlyDictionary<string, List<UserDocument>> documentsByUser,
            IReadOnlyDictionary<int, CAT_InstructorApplicationRequirement> applicationTypes)
        {
            var result = new InstructorRequestPaginationVM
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

            if (user == null) return result;

            CAT_Province? province = null;
            CAT_Occupation? occupation = null;
            CAT_Level? level = null;
            if (user.ProvinceId.HasValue) provinces.TryGetValue(user.ProvinceId.Value, out province);
            if (user.OccupationId.HasValue) occupations.TryGetValue(user.OccupationId.Value, out occupation);
            if (user.LevelId.HasValue) levels.TryGetValue(user.LevelId.Value, out level);
            documentsByUser.TryGetValue(user.Id, out var userDocuments);

            result.User = new InstructorRequestUserVM
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                AvatarUrl = user.AvatarUrl,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                Address = user.Address,
                LastLoginAt = user.LastLoginAt,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                Status = user.Status,
                ProvinceId = user.ProvinceId,
                Province = MapProvince(province),
                OccupationId = user.OccupationId,
                Occupation = MapOccupation(occupation),
                LevelId = user.LevelId,
                Level = MapLevel(level),
                Documents = (userDocuments ?? new List<UserDocument>())
                    .Select(document => MapDocument(document, applicationTypes))
                    .ToList()
            };

            return result;
        }

        private static CatProvinceVM? MapProvince(CAT_Province? entity) => entity == null ? null : new CatProvinceVM
        {
            Id = entity.Id,
            Code = entity.Code ?? string.Empty,
            Name = entity.Name ?? string.Empty,
            Description = entity.Description ?? string.Empty,
            CreatedAt = entity.CreatedAt,
            CreatedBy = entity.CreatedBy ?? string.Empty,
            Status = entity.Status,
            ParentId = entity.ParentId
        };

        private static CatOccupationVM? MapOccupation(CAT_Occupation? entity) => entity == null ? null : new CatOccupationVM
        {
            Id = entity.Id,
            Code = entity.Code ?? string.Empty,
            Name = entity.Name ?? string.Empty,
            Description = entity.Description ?? string.Empty,
            CreatedAt = entity.CreatedAt,
            CreatedBy = entity.CreatedBy ?? string.Empty,
            Status = entity.Status,
            ParentId = entity.ParentId
        };

        private static CatLevelVM? MapLevel(CAT_Level? entity) => entity == null ? null : new CatLevelVM
        {
            Id = entity.Id,
            Code = entity.Code ?? string.Empty,
            Name = entity.Name ?? string.Empty,
            Description = entity.Description,
            IsDefault = entity.IsDefault ?? false,
            SortOrder = entity.SortOrder ?? 0,
            Status = entity.Status,
            CreatedAt = entity.CreatedAt
        };

        private static InstructorRequestDocumentVM MapDocument(
            UserDocument document,
            IReadOnlyDictionary<int, CAT_InstructorApplicationRequirement> applicationTypes)
        {
            applicationTypes.TryGetValue(document.ApplicationTypeId, out var applicationType);
            return new InstructorRequestDocumentVM
            {
                Id = document.Id,
                UserId = document.UserId,
                ApplicationTypeId = document.ApplicationTypeId,
                ApplicationType = MapApplicationType(applicationType),
                FileName = document.FileName,
                FileUrl = document.FileUrl,
                UploadedAt = document.UploadedAt,
                Status = document.Status
            };
        }

        private static CatInstructorApplicationRequirementVM? MapApplicationType(
            CAT_InstructorApplicationRequirement? entity) => entity == null ? null : new CatInstructorApplicationRequirementVM
        {
            Id = entity.Id,
            Code = entity.Code ?? string.Empty,
            Name = entity.Name ?? string.Empty,
            Description = entity.Description,
            SortOrder = entity.SortOrder ?? 0,
            Status = entity.Status,
            CreatedAt = entity.CreatedAt
        };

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
