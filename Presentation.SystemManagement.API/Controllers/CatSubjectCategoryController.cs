using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.SubjectCategory;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class SubjectCategoryController : ControllerBase
    {
        private readonly ILogger<SubjectCategoryController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatSubjectCategoryService _catSubjectCategoryService;
        private readonly IReferenceChecker _referenceChecker;

        public SubjectCategoryController(
            ILogger<SubjectCategoryController> logger,
            IMapper mapper,
            ICatSubjectCategoryService catSubjectCategoryService,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _catSubjectCategoryService = catSubjectCategoryService;
            // Đổi key đa ngôn ngữ phù hợp với Controller này
            _localizer = stringLocalizerFactory.Create("SubjectCategoryController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả danh mục môn học đang hoạt động, trả về cấu trúc cây (cha → con)
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                var items = _catSubjectCategoryService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();

                var vmMap = items.ToDictionary(
                    x => x.Id,
                    x => _mapper.Map<CatSubjectCategoryVM>(x)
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
        /// Lấy danh sách các danh mục môn học trong một trang
        /// Có thể truy cập theo từ đầu, theo số trang, theo từ khoảng, v.v.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public async Task<IActionResult> Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                var standardPageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
                var record = _catSubjectCategoryService.GetMany(x => x.Status != Common.Constants.GeneralStatus.Deleted)
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id)
                    .AsQueryable();
                
                var totalRecord = record.Count();

                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    record = record.Where(
                        x => VietnameseStringHelper.ContainsNormalized(x.Name, request.Keyword)
                    );
                }

                var items = record
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var res = new PagingResponse<CatSubjectCategoryVM>()
                {
                    Records = _mapper.Map<List<CatSubjectCategoryVM>>(items),
                    TotalRecords = record.Count(),
                    PageNumber = request.PageNumber
                };

                return Ok(res);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy một danh mục môn học theo id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var subjectCategory = _catSubjectCategoryService.GetById(id);
                if (subjectCategory == null)
                {
                    return NotFound(_localizer["subject_category_not_found"].Value);
                }
                return Ok(_mapper.Map<CatSubjectCategoryVM>(subjectCategory));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo một danh mục môn học
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatSubjectCategoryVM request)
        {
            try
            {
                var isDuplicate = await _catSubjectCategoryService.IsDuplicateCode(request.Code);
                if (isDuplicate)
                {
                    return BadRequest(_localizer["subject_category_code_duplicate"].Value);
                }
                var entity = _mapper.Map<CAT_SubjectCategory>(request);

                _catSubjectCategoryService.Add(entity);
                _catSubjectCategoryService.SaveChanges();
                return Ok(_mapper.Map<CatSubjectCategoryVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật một danh mục môn học
        /// </summary>
        /// <param name="request"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SubjectCategoryCreate request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest(_localizer["invalid_request"].Value);
                }

                var subjectCategory = _catSubjectCategoryService.GetById(id);
                if (subjectCategory == null)
                {
                    return NotFound(_localizer["subject_category_not_found"].Value);
                }

                _mapper.Map(request, subjectCategory);
                _catSubjectCategoryService.Update(subjectCategory);
                _catSubjectCategoryService.SaveChanges();
                return Ok(_mapper.Map<CatSubjectCategoryVM>(subjectCategory));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xoá một danh mục môn học
        /// chỉ được xoá khi không được sử dụng
        /// chỉ đổi status, không xóa cứng, chỉ xóa mềm
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var subjectCategory = _catSubjectCategoryService.GetById(id);
                if (subjectCategory == null)
                {
                    return NotFound(_localizer["subject_category_not_found"].Value);
                }

                var isUsed = await _referenceChecker.IsReferencedAsync<CAT_SubjectCategory>(id);
                if (isUsed)
                {
                    return BadRequest(_localizer["subject_category_is_inuse"].Value);
                }

                subjectCategory.Status = GeneralStatus.Deleted;
                _catSubjectCategoryService.Update(subjectCategory);
                _catSubjectCategoryService.SaveChanges();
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
