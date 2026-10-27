using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Context.DTOs.Pagination;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    // Controller quản lý voucher
    public class VoucherController : ControllerBase
    {
        private readonly ILogger<UserNotificationController> _logger;
        private readonly IStringLocalizer _localizer;
        private readonly Presentation.Services.Interfaces.IUserNotificationService _userNotificationService;

        public VoucherController(
            ILogger<UserNotificationController> logger,
            IUserNotificationService userNotificationService,
            IStringLocalizerFactory stringLocalizerFactory)
        {
            _logger = logger;
            _userNotificationService = userNotificationService;
            _localizer = stringLocalizerFactory.Create("VoucherController", "Presentation.SystemManagement.API");
        }

        /// <summary>
        /// Lấy danh sác tất cả voucher đang hoạt động.
        /// dành cho admin/maintainer
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
        public IActionResult GetActive()
        {
            try
            {
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi lấy danh sách voucher đang hoạt động");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// lấy voucher khả dụng của user hiện tại.
        /// </summary>
        /// <returns></returns>
        [HttpGet("voucher-available")]
        public IActionResult GetAvailable()
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                {
                    return Ok();
                }
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi lấy danh sách voucher có sẵn");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Lấy thông tin chi tiết của 1 voucher
        /// </summary>
        /// <param name="voucherId"></param>
        /// <returns></returns>
        [HttpGet("voucherId")]
        public IActionResult GetById(int voucherId)
        {
            try
            {
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi lấy voucher {VoucherId}", voucherId);
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// trả về voucher khả dụng phân trang
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("[action]")]
        public IActionResult Pagination([FromBody] PagingRequest request)
        {
            try
            {
                if (request == null)
                    return BadRequest(_localizer["invalid_request"].Value);

                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi lấy danh sách thông báo của người dùng");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Tạo voucher
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IActionResult Create()
        {
            try
            {
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi tạo voucher");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Sửa voucher
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        public IActionResult Update()
        {
            try
            {
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi sửa voucher");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Xóa mềm voucher
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        public IActionResult Delete()
        {
            try
            {
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi xóa voucher");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }

        /// <summary>
        /// Thu hồi 1 voucher
        /// xử lý disable user voucher tương ứng
        /// </summary>
        /// <returns></returns>
        [HttpPost("revoke/{voucherId}")]
        public async Task<IActionResult> Revoke(int voucherId)
        {
            try
            {
                return Ok();
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Lỗi khi xóa voucher");
                return StatusCode(500, _localizer["interal_server_error"].Value);
            }
        }
    }
}