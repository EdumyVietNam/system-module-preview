using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authorization;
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
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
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
        /// Lấy toàn bộ danh sách tỉnh thành
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                var items = _catProvinceService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();

                var vmMap = items.ToDictionary(
                    x => x.Id,
                    x => _mapper.Map<CatProvinceVM>(x)
                );

                foreach (var entity in items)
                {
                    var vm = vmMap[entity.Id];

                    if (entity.ParentId.HasValue && vmMap.TryGetValue(entity.ParentId.Value, out var parentVm))
                    {
                        vm.Parent = parentVm;
                    }

                    var childVms = items
                        .Where(c => c.ParentId == entity.Id)
                        .Select(c => vmMap[c.Id])
                        .ToList();

                    vm.Children = childVms.Count > 0 ? childVms : null;
                }

                var result = vmMap.Values
                    .OrderBy(x => x.ParentId == null ? 0 : 1)
                    .ThenBy(x => x.CreatedAt)
                    .ToList();

                return Ok(result);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách địa bàn hành chính phân trang dạng cây 2 cấp (tỉnh → phường), hỗ trợ tìm kiếm và sắp xếp
        /// </summary>
        /// <param name="request">Thông tin phân trang, tìm kiếm, sắp xếp</param>
        /// <returns>Danh sách tỉnh/phường dạng lồng (mỗi tỉnh chứa danh sách phường bên trong)</returns>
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

        /// <summary>
        /// Lấy thông tin một địa bàn hành chính theo mã định danh
        /// </summary>
        /// <param name="id">Mã định danh của địa bàn</param>
        /// <returns>Thông tin chi tiết địa bàn</returns>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var province = _catProvinceService.GetById(id);
                if (province == null)
                {
                    return NotFound(_localizer["province_not_found"].Value);
                }
                return Ok(_mapper.Map<CatProvinceVM>(province));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo mới một địa bàn hành chính
        /// </summary>
        /// <param name="request">Thông tin địa bàn cần tạo</param>
        /// <returns>Địa bàn vừa được tạo</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatProvinceVM request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }
                var isDuplicate = await _catProvinceService.IsDuplicateCode(request.Code);
                if (isDuplicate)
                {
                    return BadRequest(_localizer["province_code_duplicate"].Value);
                }
                var entity = _mapper.Map<CAT_Province>(request);

                _catProvinceService.Add(entity);
                _catProvinceService.SaveChanges();
                return Ok(_mapper.Map<CatProvinceVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật thông tin một địa bàn hành chính
        /// </summary>
        /// <param name="id">Mã định danh địa bàn cần cập nhật</param>
        /// <param name="request">Thông tin cập nhật</param>
        /// <returns>Địa bàn sau khi cập nhật</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CatProvinceVM request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                var province = _catProvinceService.GetById(id);
                if (province == null)
                {
                    return NotFound(_localizer["province_not_found"].Value);
                }

                _mapper.Map(request, province);
                _catProvinceService.Update(province);
                _catProvinceService.SaveChanges();
                return Ok(_mapper.Map<CatProvinceVM>(province));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xoá mềm một địa bàn hành chính (chuyển trạng thái Deleted), chỉ xoá khi không còn được tham chiếu
        /// </summary>
        /// <param name="id">Mã định danh địa bàn cần xoá</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var province = _catProvinceService.GetById(id);
                if (province == null)
                {
                    return NotFound(_localizer["province_not_found"].Value);
                }

                var isUsed = await _referenceChecker.IsReferencedAsync<CAT_Province>(id);
                if (isUsed)
                {
                    return BadRequest(_localizer["province_is_inuse"].Value);
                }

                province.Status = GeneralStatus.Deleted;
                _catProvinceService.Update(province);
                _catProvinceService.SaveChanges();
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }
    }
}
