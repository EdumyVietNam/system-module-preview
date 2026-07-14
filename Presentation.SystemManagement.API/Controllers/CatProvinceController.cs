using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatProvinceController : ControllerBase
    {
        private readonly ILogger<CatProvinceController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly IProvinceService _catProvinceService;
        private readonly IReferenceChecker _referenceChecker;

        public CatProvinceController(
            ILogger<CatProvinceController> logger,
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

        /// <summary>
        /// Lấy danh sách địa bàn hành chính phân trang dạng cây 2 cấp (tinh -> phường),
        /// tìm kiếm và sắp xếp theo tên/mã/ngày tạo
        /// </summary>
        [HttpPost("[action]")]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                var allItems = _catProvinceService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();

                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    allItems = allItems.Where(x =>
                        x.Name != null && x.Name.Contains(request.Keyword)
                    ).ToList();
                }

                var parents = allItems.Where(x => x.ParentId == null).ToList();
                var children = allItems.Where(x => x.ParentId != null).ToList();

                var totalRecords = parents.Count;

                var sortedParents = (request.SortBy?.ToLower()) switch
                {
                    "name" => request.IsDescending == true
                        ? parents.OrderByDescending(x => x.Name)
                        : parents.OrderBy(x => x.Name),
                    "code" => request.IsDescending == true
                        ? parents.OrderByDescending(x => x.Code)
                        : parents.OrderBy(x => x.Code),
                    _ => request.IsDescending == true
                        ? parents.OrderByDescending(x => x.CreatedAt)
                        : parents.OrderBy(x => x.CreatedAt)
                };

                var pagedParents = sortedParents
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var vmItems = pagedParents.Select(parent =>
                {
                    var vm = _mapper.Map<CatProvinceVM>(parent);
                    vm.Children = children
                        .Where(c => c.ParentId == parent.Id)
                        .Select(c => _mapper.Map<CatProvinceVM>(c))
                        .ToList();
                    return vm;
                }).ToList();

                var res = new PagingResponse<CatProvinceVM>
                {
                    Records = vmItems,
                    PageNumber = request.PageNumber,
                    TotalRecords = totalRecords
                };

                return Ok(res);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Pagination error");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            
            return Ok();
        }
    }
}
