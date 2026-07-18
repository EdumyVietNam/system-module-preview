using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    public class ProfileController : ControllerBase
    {
        private readonly ILogger<SubjectCategoryController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly IReferenceChecker _referenceChecker;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(
            ILogger<SubjectCategoryController> logger,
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

        public async Task<IActionResult> updateProfile(string userId)
        {
            return Ok();
        }
    }
}