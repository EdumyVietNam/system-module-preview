using System.Security.Claims;
using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Presentation.Common.Constants;
using Presentation.Common.Interfaces;
using Presentation.Context.DTOs.Profile;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Common.Jobs;
using Presentation.Common.Jobs.Job;
using Presentation.Models.Configurations;
using Presentation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class ProfileController : ControllerBase
    {
        private readonly ILogger<ProfileController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly IReferenceChecker _referenceChecker;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISupabaseService _supabaseService;
        private readonly IImageProcessingUtil _imageProcessingUtil;
        private readonly IOptions<SupabaseConfiguration> _supabaseConfig;
        private readonly IUserService _userService;
        private readonly IJobPublisher _jobPublisher;

        public ProfileController(
            ILogger<ProfileController> logger,
            IMapper mapper,
            IReferenceChecker referenceChecker,
            UserManager<ApplicationUser> userManager,
            IStringLocalizerFactory stringLocalizerFactory,
            ISupabaseService supabaseService,
            IImageProcessingUtil imageProcessingUtil,
            IOptions<SupabaseConfiguration> supabaseConfig,
            IUserService userService,
            IJobPublisher jobPublisher
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _userManager = userManager;
            _supabaseService = supabaseService;
            _imageProcessingUtil = imageProcessingUtil;
            _supabaseConfig = supabaseConfig;
            _userService = userService;
            _jobPublisher = jobPublisher;
            _localizer = stringLocalizerFactory.Create("ProfileController", "Presentation.SystemManagement.API");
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
    }
}