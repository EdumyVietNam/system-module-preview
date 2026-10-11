using System.Security.Claims;
using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;
using Presentation.Common.Interfaces;
using Presentation.Context.DTOs.Profile;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Common.Jobs;
using Presentation.Common.Jobs.Job;
using Presentation.Models.Configurations;
using Presentation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProfileController : ControllerBase
    {
        private const long DefaultMaxDocumentBytes = 20L * 1024 * 1024;

        private readonly ILogger<ProfileController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly IReferenceChecker _referenceChecker;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISupabaseService _supabaseService;
        private readonly IImageProcessingUtil _imageProcessingUtil;
        private readonly IDocumentFileValidator _documentFileValidator;
        private readonly IOptions<SupabaseConfiguration> _supabaseConfig;
        private readonly IUserService _userService;
        private readonly IJobPublisher _jobPublisher;
        // private readonly IJobProgressTracker _jobProgressTracker;
        private readonly IUserDocumentService _userDocumentService;
        private readonly ICatInstructorApplicationRequirementService _applicationRequirementService;
        private readonly IProfileDashboardService _dashboardService;

        public ProfileController(
            ILogger<ProfileController> logger,
            IMapper mapper,
            IReferenceChecker referenceChecker,
            UserManager<ApplicationUser> userManager,
            IStringLocalizerFactory stringLocalizerFactory,
            ISupabaseService supabaseService,
            IImageProcessingUtil imageProcessingUtil,
            IDocumentFileValidator documentFileValidator,
            IOptions<SupabaseConfiguration> supabaseConfig,
            IUserService userService,
            IJobPublisher jobPublisher,
            // IJobProgressTracker jobProgressTracker,
            IUserDocumentService userDocumentService,
            ICatInstructorApplicationRequirementService applicationRequirementService,
            IProfileDashboardService dashboardService
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _userManager = userManager;
            _supabaseService = supabaseService;
            _imageProcessingUtil = imageProcessingUtil;
            _documentFileValidator = documentFileValidator;
            _supabaseConfig = supabaseConfig;
            _userService = userService;
            _jobPublisher = jobPublisher;
            // _jobProgressTracker = jobProgressTracker;
            _userDocumentService = userDocumentService;
            _applicationRequirementService = applicationRequirementService;
            _dashboardService = dashboardService;
            _localizer = stringLocalizerFactory.Create("ProfileController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Get the authenticated user's complete basic profile and related catalog entries.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetCurrent()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var user = await _userManager.Users
                    .AsNoTracking()
                    .Include(x => x.Province)
                    .Include(x => x.Occupation)
                    .Include(x => x.Level)
                    .FirstOrDefaultAsync(x => x.Id == userId);
                if (user == null)
                    return NotFound(_localizer["user_not_found"].Value);

                static ProfileCatalogItemVM? CatalogItem(Presentation.Model.Interfaces.BaseEntity? item, int? parentId = null) =>
                    item == null ? null : new ProfileCatalogItemVM
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Code = item.Code,
                        Description = item.Description,
                        Status = item.Status,
                        ParentId = parentId
                    };

                var response = new CurrentProfileVM
                {
                    Id = user.Id,
                    UserName = user.UserName ?? string.Empty,
                    Email = user.Email ?? string.Empty,
                    EmailConfirmed = user.EmailConfirmed,
                    PhoneNumber = user.PhoneNumber,
                    PhoneNumberConfirmed = user.PhoneNumberConfirmed,
                    FullName = user.FullName,
                    Description = user.Description,
                    AvatarUrl = user.AvatarUrl,
                    DateOfBirth = user.DateOfBirth,
                    Gender = user.Gender,
                    Address = user.Address,
                    ProvinceId = user.ProvinceId,
                    OccupationId = user.OccupationId,
                    LevelId = user.LevelId,
                    Province = CatalogItem(user.Province, user.Province?.ParentId),
                    Occupation = CatalogItem(user.Occupation, user.Occupation?.ParentId),
                    Level = CatalogItem(user.Level),
                    Roles = (await _userManager.GetRolesAsync(user)).OrderBy(role => role).ToArray(),
                    Status = user.Status,
                    IsGoogleLinked = !string.IsNullOrEmpty(user.GoogleId),
                    TwoFactorEnabled = user.TwoFactorEnabled,
                    LockoutEnabled = user.LockoutEnabled,
                    LockoutEnd = user.LockoutEnd,
                    LastLoginAt = user.LastLoginAt,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving the current user profile.");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// cập nhật thông tin cá nhân
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> update([FromBody] ProfileUpdateReq request)
        {
            try
            {
                if (request == null)
                    return BadRequest(_localizer["invalid_request"].Value);

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return NotFound(_localizer["user_not_found"].Value);

                _mapper.Map(request, user);
                user.UpdatedAt = DateTime.UtcNow;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(errors);
                }

                return Ok(_mapper.Map<ProfileVM>(user));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Upload avatar cho user hiện tại, xử lý bất đồng bộ qua job queue
        /// </summary>
        /// <param name="file"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        [HttpPut("avatar")]
        public async Task<IActionResult> Avatar(IFormFile file, CancellationToken cancellationToken)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(_localizer["invalid_request"].Value);

                if (!_imageProcessingUtil.IsImageFile(file))
                    return BadRequest(_localizer["invalid_image_file"].Value);

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return NotFound(_localizer["user_not_found"].Value);

                var (fileBytes, contentType, extension) = await _imageProcessingUtil.ProcessToWebPAsync(file);

                var job = new AvatarUploadJob
                {
                    UserId = userId,
                    FileBytes = fileBytes,
                    ContentType = contentType,
                    Extension = extension,
                    OldAvatarUrl = user.AvatarUrl,
                    CorrelationId = Guid.NewGuid().ToString()
                };


                var jobId = await _jobPublisher.PublishAsync(job, cancellationToken);
                return Ok(new
                {
                    JobId = jobId,
                    Message = "Avatar upload is processing in the background."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi đưa tác vụ upload avatar vào hàng đợi.");
                return StatusCode(StatusCodes.Status500InternalServerError, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa mềm user và vô hiệu hóa các tài nguyên liên quan
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    return NotFound(_localizer["user_not_found"].Value);
                }

                var isHandleDisableReferencesSuccess = _userService.HandleReferences(id);
                if (!isHandleDisableReferencesSuccess)
                {
                    return BadRequest(_localizer["error_handling_disable_references"].Value);
                }

                user.Status = GeneralStatus.InActive;
                user.UpdatedAt = DateTime.UtcNow;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(errors);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the user profile.");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Khôi phục (Active) user và vô hiệu hóa các tài nguyên liên quan đã bị hệ thống khóa
        /// </summary>
        /// <param name="id">ID của User cần khôi phục</param>
        /// <returns></returns>
        [HttpPut("{id}/restore")]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public async Task<IActionResult> Restore(string id)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if (user == null)
                {
                    return NotFound(_localizer["user_not_found"].Value);
                }

                var isHandleRestoreReferencesSuccess = _userService.RestoreReferences(id);
                if (!isHandleRestoreReferencesSuccess)
                {
                    return BadRequest(_localizer["error_handling_restore_references"].Value);
                }

                user.Status = GeneralStatus.Active;
                user.UpdatedAt = DateTime.UtcNow;

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return BadRequest(errors);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while restoring the user profile.");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Upload tài liệu cá nhân (CV, bằng cấp...) qua job queue. Cho phép hình ảnh/pdf/word.
        /// </summary>
        /// <param name="file">File tài liệu</param>
        /// <param name="applicationTypeId">Id loại tài liệu (CAT_InstructorApplicationRequirements)</param>
        /// <param name="cancellationToken"></param>
        /// <returns>JobId để theo dõi tiến trình</returns>
        [HttpPost("document")]
        public async Task<IActionResult> UploadDocument(IFormFile file, [FromForm] int applicationTypeId, CancellationToken cancellationToken)
        {
            try
            {
                var maxDocumentBytes = _supabaseConfig.Value.MaxDocumentBytes > 0
                    ? _supabaseConfig.Value.MaxDocumentBytes
                    : DefaultMaxDocumentBytes;
                var (valid, errorKey) = _documentFileValidator.Validate(file, maxDocumentBytes);
                if (!valid)
                {
                    return BadRequest(_localizer[errorKey].Value);
                }

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(_localizer["user_not_found"].Value);
                }

                var requirement = _applicationRequirementService.GetById(applicationTypeId);
                if (requirement == null || requirement.Status != GeneralStatus.Active)
                {
                    return BadRequest(_localizer["document_type_not_found"].Value);
                }

                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream, cancellationToken);
                    fileBytes = memoryStream.ToArray();
                }

                var job = new DocumentUploadJob
                {
                    UserId = userId,
                    FileBytes = fileBytes,
                    ContentType = file.ContentType,
                    Extension = Path.GetExtension(file.FileName),
                    OriginalFileName = file.FileName,
                    ApplicationTypeId = applicationTypeId,
                    UploadedBy = userId,
                    CorrelationId = Guid.NewGuid().ToString()
                };

                var jobId = await _jobPublisher.PublishAsync(job, cancellationToken);
                return Ok(new
                {
                    JobId = jobId,
                    Message = _localizer["upload_queued"].Value
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi đưa tác vụ upload tài liệu vào hàng đợi.");
                return StatusCode(StatusCodes.Status500InternalServerError, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách tài liệu của user hiện tại
        /// </summary>
        /// <returns></returns>
        [HttpGet("documents")]
        public IActionResult GetMyDocuments()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                var vms = _userDocumentService.GetMany(
                    x => x.UserId == userId && x.Status != GeneralStatus.Deleted,
                    x => new UserDocumentVM
                    {
                        Id = x.Id,
                        UserId = x.UserId,
                        ApplicationTypeId = x.ApplicationTypeId,
                        ApplicationTypeName = x.ApplicationType != null ? x.ApplicationType.Name : null,
                        FileName = x.FileName,
                        FileUrl = x.FileUrl,
                        UploadedAt = x.UploadedAt,
                        Status = x.Status
                    })
                    .OrderByDescending(x => x.UploadedAt)
                    .ToList();

                foreach (var vm in vms)
                {
                    if (!string.IsNullOrWhiteSpace(vm.FileUrl))
                    {
                        vm.FileViewUrl = _supabaseService.GetPublicUrl(vm.FileUrl);
                    }
                }

                return Ok(vms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi lấy danh sách tài liệu của user.");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa mềm một tài liệu
        /// </summary>
        /// <param name="id">Id tài liệu</param>
        /// <returns></returns>
        [HttpDelete("document/{id}")]
        public IActionResult DeleteDocument(int id)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                var entity = _userDocumentService
                    .GetMany(x => x.Id == id && x.Status != GeneralStatus.Deleted)
                    .FirstOrDefault();
                if (entity == null)
                {
                    return NotFound(_localizer["document_not_found"].Value);
                }

                var isOwner = string.Equals(entity.UserId, userId, StringComparison.Ordinal);
                var isPrivileged = User.IsInRole(SystemRole.Admin.ToRoleName())
                    || User.IsInRole(SystemRole.Maintainer.ToRoleName());
                if (!isOwner && !isPrivileged)
                {
                    return Forbid();
                }

                entity.Status = GeneralStatus.Deleted;
                _userDocumentService.Update(entity);
                _userDocumentService.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi xóa tài liệu {DocumentId}.", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy tổng quan khóa học và đề thi của người dùng hiện tại
        /// </summary>
        /// <returns></returns>
        [HttpGet("dashboard")]
        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null) return NotFound(_localizer["user_not_found"].Value);

                var dashboard = _dashboardService.Get(userId);
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi lấy trang chủ Dashboard");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        // /// <summary>
        // /// Tra cứu tiến trình job upload tài liệu/avatar
        // /// </summary>
        // /// <param name="jobId">JobId trả về khi upload</param>
        // /// <returns></returns>
        // [HttpGet("documents/jobs/{jobId}")]
        // public IActionResult GetDocumentJobProgress(string jobId)
        // {
        //     try
        //     {
        //         if (string.IsNullOrWhiteSpace(jobId))
        //         {
        //             return BadRequest(_localizer["invalid_request"].Value);
        //         }
        //
        //         var progress = _jobProgressTracker.GetProgress(jobId);
        //         if (progress == null)
        //         {
        //             return NotFound(_localizer["document_job_not_found"].Value);
        //         }
        //
        //         return Ok(progress);
        //     }
        //     catch (Exception ex)
        //     {
        //         _logger.LogError(ex, "Lỗi tra cứu tiến trình job {JobId}.", jobId);
        //         return StatusCode(500, _localizer["interal_server_error"].Value);
        //     }
        // }
    }
}
