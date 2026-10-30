using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.InstructorOnly)]
    public sealed class CourseEssaySubmissionController : ControllerBase
    {
        private readonly ILogger<CourseController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICourseEssaySubmissionService _service;
        public CourseEssaySubmissionController(
            ILogger<CourseController> logger,
            IMapper mapper,
            IStringLocalizerFactory stringLocalizerFactory,
            ICourseEssaySubmissionService service
        )
        {
            _logger = logger;
            _mapper = mapper;
            _localizer = stringLocalizerFactory.Create("CourseEssaySubmissionController", "Presentation.SystemManagement.API");
            _service = service;
        }
    }
}