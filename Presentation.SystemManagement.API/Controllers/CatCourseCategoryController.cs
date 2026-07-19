using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.CourseCategory;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CatCourseCategoryController : ControllerBase
    {
        private readonly ILogger<CatCourseCategoryController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatCourseCategoryService _catCourseCategoryService;
        private readonly IReferenceChecker _referenceChecker;

        public CatCourseCategoryController(
            ILogger<CatCourseCategoryController> logger,
            IMapper mapper,
            ICatCourseCategoryService catCourseCategoryService,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _catCourseCategoryService = catCourseCategoryService;
            _localizer = stringLocalizerFactory.Create("CatCourseCategoryController", "Presentation.SystemManagement.API");
        }
        /// <summary>
        /// Lấy tất cả danh mục khóa học đang hoạt động, trả về cấu trúc cây (cha → con)
        /// </summary>
        [HttpGet]
        public IActionResult GetActive()
        {
            try
            {
                var items = _catCourseCategoryService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();

                var vmMap = items.ToDictionary(
                    x => x.Id,
                    x => _mapper.Map<CatCourseCategoryVM>(x)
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
        /// Lấy danh sách danh mục khóa học phân trang dạng cây 2 cấp, hỗ trợ tìm kiếm và sắp xếp
        /// </summary>
        [HttpPost("[action]")]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                var allItems = _catCourseCategoryService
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
                    var vm = _mapper.Map<CatCourseCategoryVM>(parent);
                    vm.Children = children
                        .Where(c => c.ParentId == parent.Id)
                        .Select(c => _mapper.Map<CatCourseCategoryVM>(c))
                        .ToList();
                    return vm;
                }).ToList();

                var res = new PagingResponse<CatCourseCategoryVM>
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
        /// Lấy thông tin một danh mục khóa học theo mã định danh
        /// </summary>        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var entity = _catCourseCategoryService.GetById(id);
                if (entity == null)
                {
                    return NotFound(_localizer["course_category_not_found"].Value);
                }
                return Ok(_mapper.Map<CatCourseCategoryVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }
        /// <summary>
        /// Tạo mới một danh mục khóa học
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatCourseCategoryVM request)
        {
            try
            {
                var isDuplicate = await _catCourseCategoryService.IsDuplicateCode(request.Code);
                if (isDuplicate)
                {
                    return BadRequest(_localizer["course_category_code_duplicate"].Value);
                }
                var entity = _mapper.Map<CAT_CourseCategory>(request);

                _catCourseCategoryService.Add(entity);
                _catCourseCategoryService.SaveChanges();
                return Ok(_mapper.Map<CatCourseCategoryVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật thông tin một danh mục khóa học
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CourseCategoryCreate request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                var entity = _catCourseCategoryService.GetById(id);
                if (entity == null)
                {
                    return NotFound(_localizer["course_category_not_found"].Value);
                }

                _mapper.Map(request, entity);
                _catCourseCategoryService.Update(entity);
                _catCourseCategoryService.SaveChanges();
                return Ok(_mapper.Map<CatCourseCategoryVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xoá mềm một danh mục khóa học (chuyển trạng thái Deleted), chỉ xoá khi không còn được tham chiếu
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = _catCourseCategoryService.GetById(id);
                if (entity == null)
                {
                    return NotFound(_localizer["course_category_not_found"].Value);
                }

                var isUsed = await _referenceChecker.IsReferencedAsync<CAT_CourseCategory>(id);
                if (isUsed)
                {
                    return BadRequest(_localizer["course_category_is_inuse"].Value);
                }

                entity.Status = GeneralStatus.Deleted;
                _catCourseCategoryService.Update(entity);
                _catCourseCategoryService.SaveChanges();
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