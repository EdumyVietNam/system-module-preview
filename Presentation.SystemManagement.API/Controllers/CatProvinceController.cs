using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.Extensions.Localization;
using Presentation.Services.interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    public class CatProvinceController
    {
        private readonly ILogger<OccupationController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly IProvinceService _catProvinceService;
        private readonly IReferenceChecker _referenceChecker;

        public CatProvinceController(
            ILogger<OccupationController> logger,
            IMapper mapper,
            IProvinceService catProvinceService,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory
        )
        {
            _catProvinceService = catProvinceService;
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _localizer = stringLocalizerFactory.Create("CatProvinceController", "Presentation.SystemManagement.API");
        }


    }
}