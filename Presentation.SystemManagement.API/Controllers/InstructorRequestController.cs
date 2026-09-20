using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;
using Presentation.Context.DTOs.InstructorRequest;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class InstructorRequestController : ControllerBase
    {
        private readonly ILogger<InstructorRequestController> _logger;
        private readonly IStringLocalizer _localizer;
        private readonly IInstructorRequestService _service;

        public InstructorRequestController(
            ILogger<InstructorRequestController> logger,
            IInstructorRequestService service,
            IStringLocalizerFactory stringLocalizerFactory)
        {
            _logger = logger;
            _service = service;
            _localizer = stringLocalizerFactory.Create("InstructorRequestController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy tất cả đơn đăng ký giảng viên chưa bị xóa.
        /// </summary>
        [HttpGet]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public IActionResult GetActive()
        {
            try
            {
                var records = _service.GetMany(x => x.Status != GeneralStatus.Deleted)
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id);
                return Ok(_service.MapToViewModels(records));
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi lấy danh sách đơn đăng ký giảng viên");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy danh sách đơn đăng ký giảng viên theo trang
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null) return BadRequest(_localizer["invalid_request"].Value);

                var records = _service.MapToViewModels(
                    _service.GetMany(x => x.Status != GeneralStatus.Deleted));
                if (!string.IsNullOrWhiteSpace(request.Keyword))
                {
                    var keyword = request.Keyword.Trim();
                    records = records.Where(x =>
                        (x.Code?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false)
                        || (x.Name?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false)
                        || x.UserId.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                        || (x.UserFullName?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false)
                        || (x.UserEmail?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false))
                        .ToList();
                }

                var pageNumber = Math.Max(1, request.PageNumber);
                return Ok(new PagingResponse<InstructorRequestVM>
                {
                    Records = records.OrderByDescending(x => x.CreatedAt)
                        .ThenByDescending(x => x.Id)
                        .Skip((pageNumber - 1) * request.PageSize)
                        .Take(request.PageSize)
                        .ToList(),
                    TotalRecords = records.Count,
                    PageNumber = pageNumber
                });
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi phân trang đơn đăng ký giảng viên");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy một đơn đăng ký giảng viên theo ID
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                if (id <= 0) return NotFound(_localizer["request_not_found"].Value);
                var entity = _service.GetById(id);
                if (entity == null || entity.Status == GeneralStatus.Deleted)
                    return NotFound(_localizer["request_not_found"].Value);

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (entity.UserId != userId && !IsAdminOrMaintainer()) return Forbid();

                return Ok(_service.MapToViewModels(new[] { entity })[0]);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi lấy đơn đăng ký giảng viên {RequestId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo một đơn đăng ký giảng viên mới
        /// </summary>
        [HttpPost]
        public IActionResult Create([FromBody] InstructorRequestCreate request)
        {
            try
            {
                if (request == null || request.Code?.Length > 50 || request.Name?.Length > 255)
                    return BadRequest(_localizer["invalid_request"].Value);

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                if (_service.GetMany(x => x.UserId == userId
                    && x.Status != GeneralStatus.Deleted
                    && (x.RequestStatus == 0 || x.RequestStatus == 1)).Any())
                    return BadRequest(_localizer["request_already_open"].Value);
                if (_service.GetMany(x => x.UserId == userId).Count() >= 3)
                    return BadRequest(_localizer["request_limit_reached"].Value);

                var entity = new InstructorRequest
                {
                    Code = request.Code?.Trim(),
                    Name = request.Name?.Trim(),
                    Description = request.Description,
                    UserId = userId,
                    RequestStatus = 0,
                    Note = request.Note,
                    Status = GeneralStatus.Active,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = null
                };
                _service.Add(entity);
                _service.SaveChanges();
                return Ok(_service.MapToViewModels(new[] { entity })[0]);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi tạo đơn đăng ký giảng viên");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>C
        /// ập nhật nội dung đơn đăng ký giảng viên đang chờ xử lý.
        /// </summary>
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] InstructorRequestCreate request)
        {
            try
            {
                if (request == null || request.Code?.Length > 50 || request.Name?.Length > 255)
                    return BadRequest(_localizer["invalid_request"].Value);

                if (id <= 0) return NotFound(_localizer["request_not_found"].Value);
                var current = _service.GetById(id);
                if (current == null || current.Status == GeneralStatus.Deleted)
                    return NotFound(_localizer["request_not_found"].Value);

                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (current.UserId != userId && !IsAdminOrMaintainer()) return Forbid();
                if (current.RequestStatus != 0)
                    return BadRequest(_localizer["request_not_editable"].Value);

                current.Code = request.Code?.Trim();
                current.Name = request.Name?.Trim();
                current.Description = request.Description;
                current.UpdatedAt = DateTime.UtcNow;
                _service.Update(current);
                _service.SaveChanges();
                return Ok(_service.MapToViewModels(new[] { current })[0]);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi cập nhật đơn đăng ký giảng viên {RequestId}", id);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        private bool IsAdminOrMaintainer() =>
            User.IsInRole(SystemRole.Admin.ToRoleName())
            || User.IsInRole(SystemRole.Maintainer.ToRoleName());


        /// <summary>Lấy tất cả đơn đăng ký giảng viên, nhóm theo trạng thái xét duyệt.</summary>
        [HttpGet("grouped-by-status")]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public IActionResult GetGroupedByStatus()
        {
            try
            {
                return Ok(_service.GetAllGroupedByStatus());
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi lấy đơn đăng ký giảng viên theo trạng thái");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy đơn đăng ký giảng viên của người dùng hiện tại, nhóm theo trạng thái xét duyệt.
        /// Thuộc về user
        /// </summary>
        [HttpGet("my/grouped-by-status")]
        public IActionResult GetMyGroupedByStatus()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId)) return Unauthorized();

                return Ok(_service.GetByUserGroupedByStatus(userId));
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi lấy đơn đăng ký giảng viên của người dùng");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }
    }
}
