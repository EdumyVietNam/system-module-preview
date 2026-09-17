using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.DTOs;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class OccupationController : ControllerBase
    {
        private readonly ILogger<OccupationController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatOccupationService _catOccupationService;
        private readonly IReferenceChecker _referenceChecker;

        public OccupationController(
            ILogger<OccupationController> logger,
            IMapper mapper,
            ICatOccupationService catOccupationService,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _catOccupationService = catOccupationService;
            _localizer = stringLocalizerFactory.Create("OccupationController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả ngành nghề đang hoạt động, trả về cấu trúc cây (cha → con)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                var items = _catOccupationService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();

                var vmMap = items.ToDictionary(
                    x => x.Id,
                    x => _mapper.Map<CatOccupationVM>(x)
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
        /// Lấy danh sách ngành nghề phân trang dạng cây 2 cấp (cha → con), hỗ trợ tìm kiếm và sắp xếp
        /// </summary>
        /// <param name="request">Thông tin phân trang, tìm kiếm, sắp xếp</param>
        /// <returns>Danh sách ngành nghề dạng lồng (cha chứa danh sách con bên trong)</returns>
        [HttpPost("[action]")]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                var allItems = _catOccupationService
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
                    var vm = _mapper.Map<CatOccupationVM>(parent);
                    vm.Children = children
                        .Where(c => c.ParentId == parent.Id)
                        .Select(c => _mapper.Map<CatOccupationVM>(c))
                        .ToList();
                    return vm;
                }).ToList();

                var res = new PagingResponse<CatOccupationVM>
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
        /// Lấy thông tin một ngành nghề theo mã định danh
        /// </summary>
        /// <param name="id">Mã định danh ngành nghề</param>
        /// <returns>Thông tin chi tiết ngành nghề</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var occupation = _catOccupationService.GetById(id);
                if (occupation == null)
                {
                    return NotFound(_localizer["occupation_not_found"].Value);
                }
                return Ok(_mapper.Map<CatOccupationVM>(occupation));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo mới một ngành nghề
        /// </summary>
        /// <param name="request">Thông tin ngành nghề cần tạo</param>
        /// <returns>Ngành nghề vừa được tạo</returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatOccupationVM request)
        {
            try
            {
                var isDuplicate = await _catOccupationService.IsDuplicateCode(request.Code);
                if (isDuplicate)
                {
                    return BadRequest(_localizer["occupation_code_duplicate"].Value);
                }
                var entity = _mapper.Map<CAT_Occupation>(request);

                _catOccupationService.Add(entity);
                _catOccupationService.SaveChanges();
                return Ok(_mapper.Map<CatOccupationVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật thông tin một ngành nghề
        /// </summary>
        /// <param name="id">Mã định danh ngành nghề cần cập nhật</param>
        /// <param name="request">Thông tin cập nhật</param>
        /// <returns>Ngành nghề sau khi cập nhật</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] OccupationCreate request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                var occupation = _catOccupationService.GetById(id);
                if (occupation == null)
                {
                    return NotFound(_localizer["occupation_not_found"].Value);
                }

                _mapper.Map(request, occupation);
                _catOccupationService.Update(occupation);
                _catOccupationService.SaveChanges();
                return Ok(_mapper.Map<CatOccupationVM>(occupation));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xoá mềm một ngành nghề (chuyển trạng thái Deleted), chỉ xoá khi không còn được tham chiếu
        /// </summary>
        /// <param name="id">Mã định danh ngành nghề cần xoá</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var occupation = _catOccupationService.GetById(id);
                if (occupation == null)
                {
                    return NotFound(_localizer["occupation_not_found"].Value);
                }

                var isUsed = await _referenceChecker.IsReferencedAsync<CAT_Occupation>(id);
                if (isUsed)
                {
                    return BadRequest(_localizer["occupation_is_inuse"].Value);
                }

                occupation.Status = GeneralStatus.Deleted;
                _catOccupationService.Update(occupation);
                _catOccupationService.SaveChanges();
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