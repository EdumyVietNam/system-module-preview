using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.Profile;
using Presentation.Context.ViewModels;
using Presentation.Models;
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

        public ProfileController(
            ILogger<ProfileController> logger,
            IMapper mapper,
            IReferenceChecker referenceChecker,
            UserManager<ApplicationUser> userManager,
            IStringLocalizerFactory stringLocalizerFactory
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _userManager = userManager;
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
    }
}