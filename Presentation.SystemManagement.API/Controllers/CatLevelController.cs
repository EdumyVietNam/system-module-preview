using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.Level;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    /// <summary>
    /// Quản lý danh mục trình độ học vấn
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class CatLevelController : ControllerBase
    {
        private readonly ILogger<CatLevelController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatLevelService _service;
        private readonly IReferenceChecker _referenceChecker;

        public CatLevelController(
            ILogger<CatLevelController> logger,
            IMapper mapper,
            ICatLevelService service,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory)
        {
            _logger = logger;
            _mapper = mapper;
            _service = service;
            _referenceChecker = referenceChecker;
            _localizer = stringLocalizerFactory.Create("CatLevelController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả trình độ chưa bị xóa
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                var items = _service.GetMany(x => x.Status != GeneralStatus.Deleted)
                    .OrderBy(x => x.SortOrder)
                    .ThenBy(x => x.Name)
                    .ToList();
                return Ok(_mapper.Map<List<CatLevelVM>>(items));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi lấy danh sách trình độ học vấn");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách trình độ phân trang, hỗ trợ tìm kiếm và sắp xếp
        /// </summary>
        [HttpPost("[action]")]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var pageNumber = Math.Max(request.PageNumber, 1);
                var records = _service.GetMany(x => x.Status != GeneralStatus.Deleted);
                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    records = records.Where(x =>
                        (x.Name?.Contains(request.Keyword, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (x.Code?.Contains(request.Keyword, StringComparison.OrdinalIgnoreCase) ?? false));
                }

                var totalRecords = records.Count();
                var sorted = (request.SortBy?.ToLowerInvariant()) switch
                {
                    "name" => request.IsDescending == true
                        ? records.OrderByDescending(x => x.Name)
                        : records.OrderBy(x => x.Name),
                    "code" => request.IsDescending == true
                        ? records.OrderByDescending(x => x.Code)
                        : records.OrderBy(x => x.Code),
                    "sortorder" => request.IsDescending == true
                        ? records.OrderByDescending(x => x.SortOrder)
                        : records.OrderBy(x => x.SortOrder),
                    _ => request.IsDescending == true
                        ? records.OrderByDescending(x => x.CreatedAt)
                        : records.OrderBy(x => x.CreatedAt)
                };

                var items = sorted.Skip((pageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                return Ok(new PagingResponse<CatLevelVM>
                {
                    Records = _mapper.Map<List<CatLevelVM>>(items),
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi phân trang trình độ học vấn");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy thông tin một trình độ theo mã định danh
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var entity = _service.GetById(id);
                if (entity == null || entity.Status == GeneralStatus.Deleted)
                    return NotFound(_localizer["level_not_found"].Value);

                return Ok(_mapper.Map<CatLevelVM>(entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi lấy trình độ học vấn {LevelId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo mới một trình độ học vấn
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatLevelVM request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);
                if (string.IsNullOrWhiteSpace(request.Code))
                    return BadRequest(_localizer["level_code_required"].Value);
                if (await _service.IsDuplicateCode(request.Code))
                    return BadRequest(_localizer["level_code_duplicate"].Value);

                var entity = _mapper.Map<CAT_Level>(request);
                _service.Add(entity);
                _service.SaveChanges();
                return Ok(_mapper.Map<CatLevelVM>(entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi tạo trình độ học vấn");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật thông tin một trình độ học vấn
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LevelCreate request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var entity = _service.GetById(id);
                if (entity == null || entity.Status == GeneralStatus.Deleted)
                    return NotFound(_localizer["level_not_found"].Value);
                if (string.IsNullOrWhiteSpace(request.Code))
                    return BadRequest(_localizer["level_code_required"].Value);
                if (await _service.IsDuplicateCode(request.Code, id))
                    return BadRequest(_localizer["level_code_duplicate"].Value);

                _mapper.Map(request, entity);
                _service.Update(entity);
                _service.SaveChanges();
                return Ok(_mapper.Map<CatLevelVM>(entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi cập nhật trình độ học vấn {LevelId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa mềm một trình độ học vấn nếu chưa được tham chiếu
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = _service.GetById(id);
                if (entity == null || entity.Status == GeneralStatus.Deleted)
                    return NotFound(_localizer["level_not_found"].Value);

                if (await _referenceChecker.IsReferencedAsync<CAT_Level>(id))
                    return BadRequest(_localizer["level_is_inuse"].Value);

                entity.Status = GeneralStatus.Deleted;
                _service.Update(entity);
                _service.SaveChanges();
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi xóa trình độ học vấn {LevelId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }
    }
}
