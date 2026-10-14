using Microsoft.EntityFrameworkCore;
using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.DocumentType;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class CatDocumentTypeController : ControllerBase
    {
        private readonly ILogger<CatDocumentTypeController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatDocumentTypeService _service;
        private readonly IReferenceChecker _referenceChecker;

        public CatDocumentTypeController(
            ILogger<CatDocumentTypeController> logger,
            IMapper mapper,
            ICatDocumentTypeService service,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _service = service;
            _localizer = stringLocalizerFactory.Create("CatDocumentTypeController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả loại tài liệu đang hoạt động
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                var items = _service
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();
                return Ok(_mapper.Map<List<CatDocumentTypeVM>>(items));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách các loại tài liệu trong một trang, hỗ trợ tìm kiếm và sắp xếp
        /// </summary>
        [HttpPost("[action]")]
        public async Task<IActionResult> Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var standardPageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
                IQueryable<CAT_DocumentType> record = _service.GetMany(x => x.Status != Common.Constants.GeneralStatus.Deleted)
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id);

                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    // The helper runs in C#; materialize once before client-side search.
                    record = record.AsEnumerable().Where(x =>
                        VietnameseStringHelper.ContainsNormalized(x.Name, request.Keyword)).ToList().AsQueryable();
                }

                var items = record
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var res = new PagingResponse<CatDocumentTypeVM>()
                {
                    Records = _mapper.Map<List<CatDocumentTypeVM>>(items),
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
        /// Lấy thông tin một loại tài liệu theo mã định danh
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var entity = _service.GetById(id);
                if (entity == null) return NotFound(_localizer["document_type_not_found"].Value);
                return Ok(_mapper.Map<CatDocumentTypeVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo mới một loại tài liệu
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatDocumentTypeVM request)
        {
            try
            {
                var isDuplicate = await _service.IsDuplicateCode(request.Code);
                if (isDuplicate) return BadRequest(_localizer["document_type_code_duplicate"].Value);

                var entity = _mapper.Map<CAT_DocumentType>(request);
                _service.Add(entity);
                _service.SaveChanges();
                return Ok(_mapper.Map<CatDocumentTypeVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật thông tin một loại tài liệu
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DocumentTypeCreate request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var entity = _service.GetById(id);
                if (entity == null) return NotFound(_localizer["document_type_not_found"].Value);

                _mapper.Map(request, entity);
                _service.Update(entity);
                _service.SaveChanges();
                return Ok(_mapper.Map<CatDocumentTypeVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xoá mềm một loại tài liệu (chuyển trạng thái Deleted), chỉ xoá khi không còn được tham chiếu
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = _service.GetById(id);
                if (entity == null) return NotFound(_localizer["document_type_not_found"].Value);

                var isUsed = await _referenceChecker.IsReferencedAsync<CAT_DocumentType>(id);
                if (isUsed) return BadRequest(_localizer["document_type_is_inuse"].Value);

                entity.Status = GeneralStatus.Deleted;
                _service.Update(entity);
                _service.SaveChanges();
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
