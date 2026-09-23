using AutoMapper;
using CommonLibrary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.NotificationType;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public class CatNotificationTypeController : ControllerBase
    {
        private readonly ILogger<CatNotificationTypeController> _logger;
        private readonly IMapper _mapper;
        private readonly IStringLocalizer _localizer;
        private readonly ICatNotificationTypeService _catNotificationTypeService;
        private readonly IReferenceChecker _referenceChecker;

        public CatNotificationTypeController(
            ILogger<CatNotificationTypeController> logger,
            IMapper mapper,
            ICatNotificationTypeService service,
            IReferenceChecker referenceChecker,
            IStringLocalizerFactory stringLocalizerFactory
        )
        {
            _logger = logger;
            _mapper = mapper;
            _referenceChecker = referenceChecker;
            _catNotificationTypeService = service;
            _localizer = stringLocalizerFactory.Create("CatNotificationTypeController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả loại thông báo đang hoạt động
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetActive()
        {
            try
            {
                var items = _catNotificationTypeService
                    .GetMany(x => x.Status != GeneralStatus.Deleted)
                    .ToList();
                return Ok(_mapper.Map<List<CatNotificationTypeVM>>(items));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách các loại thông báo trong một trang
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
                var record = _catNotificationTypeService.GetMany(x => x.Status != Common.Constants.GeneralStatus.Deleted)
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id)
                    .AsQueryable();

                var totalRecord = record.Count();
                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    record = record.Where(x =>
                        VietnameseStringHelper.ContainsNormalized(x.Name, request.Keyword));
                }

                var items = record
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();

                var res = new PagingResponse<CatNotificationTypeVM>()
                {
                    Records = _mapper.Map<List<CatNotificationTypeVM>>(items),
                    TotalRecords = totalRecord,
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
        /// Lấy một loại thông báo theo id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var entity = _catNotificationTypeService.GetMany(x => x.Id == id).FirstOrDefault();
                if (entity == null) return NotFound(_localizer["notificationtype_not_found"].Value);
                return Ok(_mapper.Map<CatNotificationTypeVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo một loại thông báo mới
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CatNotificationTypeVM request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);
                if (string.IsNullOrEmpty(request.Code)) return BadRequest(_localizer["notificationtype_code_required"].Value);
                var isDuplicate = await _catNotificationTypeService.IsDuplicateCode(request.Code);
                if (isDuplicate) return BadRequest(_localizer["notificationtype_code_duplicate"].Value);

                var entity = _mapper.Map<CAT_NotificationType>(request);
                _catNotificationTypeService.Add(entity);
                _catNotificationTypeService.SaveChanges();
                return Ok(_mapper.Map<CatNotificationTypeVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Cập nhật một loại thông báo
        /// </summary>
        /// <param name="request"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] NotificationTypeCreate request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var entity = _catNotificationTypeService.GetMany(x => x.Id == id).FirstOrDefault();
                if (entity == null) return NotFound(_localizer["notificationtype_not_found"].Value);
                if (string.IsNullOrEmpty(request.Code)) return BadRequest(_localizer["notificationtype_code_required"].Value);
                var isDuplicate = await _catNotificationTypeService.IsDuplicateCode(request.Code!, id);

                _mapper.Map(request, entity);
                _catNotificationTypeService.Update(entity);
                _catNotificationTypeService.SaveChanges();
                return Ok(_mapper.Map<CatNotificationTypeVM>(entity));
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa một loại thông báo
        /// chỉ đổi status, không xóa cứng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var entity = _catNotificationTypeService.GetMany(x => x.Id == id).FirstOrDefault();
                if (entity == null) return NotFound(_localizer["notificationtype_not_found"].Value);

                var isUsed = await _referenceChecker.IsReferencedAsync<CAT_NotificationType>(id);
                if (isUsed) return BadRequest(_localizer["notificationtype_is_inuse"].Value);

                entity.Status = GeneralStatus.Deleted;
                _catNotificationTypeService.Update(entity);
                _catNotificationTypeService.SaveChanges();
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
