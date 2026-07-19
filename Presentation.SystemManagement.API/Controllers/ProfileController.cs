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
using Presentation.Models.Configurations;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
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

        public ProfileController(
            ILogger<ProfileController> logger,
            IMapper mapper,
            IReferenceChecker referenceChecker,
            UserManager<ApplicationUser> userManager,
            IStringLocalizerFactory stringLocalizerFactory,
            ISupabaseService supabaseService,
            IImageProcessingUtil imageProcessingUtil,
            IOptions<SupabaseConfiguration> supabaseConfig
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _userManager = userManager;
            _supabaseService = supabaseService;
            _imageProcessingUtil = imageProcessingUtil;
            _supabaseConfig = supabaseConfig;
            _localizer = stringLocalizerFactory.Create("ProfileController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// cập nhật thông tin cá nhân
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("{userId}")]
        public async Task<IActionResult> update(string userId, [FromBody] ProfileUpdateReq request)
        {
            try
            {
                if (request == null)
                    return BadRequest(_localizer["invalid_request"].Value);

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

        [HttpPut("{userId}/avatar")]
        public async Task<IActionResult> Avatar(string userId, IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(_localizer["invalid_request"].Value);

                if (!_imageProcessingUtil.IsImageFile(file))
                    return BadRequest(_localizer["invalid_image_file"].Value);

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                    return NotFound(_localizer["user_not_found"].Value);

                if (!string.IsNullOrEmpty(user.AvatarUrl))
                {
                    await _supabaseService.DeleteFileAsync(user.AvatarUrl);
                }

                var (fileBytes, contentType, extension) = await _imageProcessingUtil.ProcessToWebPAsync(file);

                var folderPath = $"{_supabaseConfig.Value.UserAssetUrl}/{_supabaseConfig.Value.BaseImage}/avatars";
                var supabasePath = await _supabaseService.UploadProcessedFileAsync(fileBytes, contentType, extension, folderPath);

                user.AvatarUrl = _supabaseService.GetPublicUrl(supabasePath);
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
    }
}