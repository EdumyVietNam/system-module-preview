using Microsoft.EntityFrameworkCore;
using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.GradingRule;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class GradingRuleController : ControllerBase
    {
        private readonly ILogger<GradingRuleController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatGradingRuleService _service;
        private readonly IReferenceChecker _referenceChecker;

        public GradingRuleController(
            ILogger<GradingRuleController> logger,
            IMapper mapper,
            ICatGradingRuleService service,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _service = service;
            _localizer = stringLocalizerFactory.Create("GradingRuleController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả thang điểm đang hoạt động
        /// </summary>
        [HttpGet]
        public IActionResult GetActive()
        {
            try
            {
                var items = _service
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();
                return Ok(_mapper.Map<List<CatGradingRuleVM>>(items));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách các thang điểm đánh giá trong một trang
        /// có thể truy cập theo từ đầu, theo số trang, theo từ khoá, v.v.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public async Task<IActionResult> Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var standardPageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
                IQueryable<CAT_GradingRule> record = _service.GetMany(x => x.Status != Common.Constants.GeneralStatus.Deleted)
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

                var res = new PagingResponse<CatGradingRuleVM>()
                {
                    Records = _mapper.Map<List<CatGradingRuleVM>>(items),
                    TotalRecords = items.Count,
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
        /// Lấy một thang điểm đánh giá theo id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var entity = _service.GetById(id);
                if (entity == null) return NotFound(_localizer["gradingrule_not_found"].Value);
                return Ok(_mapper.Map<CatGradingRuleVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo một thang điểm đánh giá mới
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatGradingRuleVM request)
        {
            try
            {
                var isDuplicate = await _service.IsDuplicateCode(request.Code);
                if (isDuplicate) return BadRequest(_localizer["gradingrule_code_duplicate"].Value);

                var entity = _mapper.Map<CAT_GradingRule>(request);
                _service.Add(entity);
                _service.SaveChanges();
                return Ok(_mapper.Map<CatGradingRuleVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật một thang điểm đánh giá
        /// </summary>
        /// <param name="request"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] GradingRuleCreate request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var entity = _service.GetById(id);
                if (entity == null) return NotFound(_localizer["gradingrule_not_found"].Value);

                _mapper.Map(request, entity);
                _service.Update(entity);
                _service.SaveChanges();
                return Ok(_mapper.Map<CatGradingRuleVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa một thang điểm đánh giá
        /// chỉ đổi status, không xóa cứng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = _service.GetById(id);
                if (entity == null) return NotFound(_localizer["gradingrule_not_found"].Value);

                var isUsed = await _referenceChecker.IsReferencedAsync<CAT_GradingRule>(id);
                if (isUsed) return BadRequest(_localizer["gradingrule_is_inuse"].Value);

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
