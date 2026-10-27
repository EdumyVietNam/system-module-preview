using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Extensions;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.Voucher;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers;

/// <summary>
/// API quản trị voucher và tra cứu quyền voucher của user hiện tại.
/// </summary>
[ApiController]
[Route("[controller]")]
public class VoucherController : ControllerBase
{
    private readonly ILogger<VoucherController> _logger;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer _localizer;
    private readonly IVoucherService _voucherService;
    private readonly IUserVoucherService _userVoucherService;
    private readonly IVoucherUsageService _voucherUsageService;
    private readonly ICatVoucherTypeService _voucherTypeService;

    /// <summary>
    /// Khởi tạo controller cùng các service phục vụ voucher.
    /// </summary>
    /// <param name="logger">Bộ ghi log.</param>
    /// <param name="mapper">Mapper entity và VM.</param>
    /// <param name="stringLocalizerFactory">Factory tạo localizer theo controller.</param>
    /// <param name="voucherService">Service voucher.</param>
    /// <param name="userVoucherService">Service quyền voucher.</param>
    /// <param name="voucherUsageService">Service usage voucher.</param>
    /// <param name="voucherTypeService">Service loại voucher.</param>
    public VoucherController(
        ILogger<VoucherController> logger,
        IMapper mapper,
        IStringLocalizerFactory stringLocalizerFactory,
        IVoucherService voucherService,
        IUserVoucherService userVoucherService,
        IVoucherUsageService voucherUsageService,
        ICatVoucherTypeService voucherTypeService)
    {
        _logger = logger;
        _mapper = mapper;
        _voucherService = voucherService;
        _userVoucherService = userVoucherService;
        _voucherUsageService = voucherUsageService;
        _voucherTypeService = voucherTypeService;
        _localizer = stringLocalizerFactory.Create("VoucherController", "Presentation.SystemManagement.API");
    }

    /// <summary>
    /// Lấy toàn bộ voucher đang ở trạng thái Active cho admin hoặc maintainer.
    /// </summary>
    /// <returns>Danh sách voucher đang hoạt động.</returns>
    [HttpGet]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public IActionResult GetActive()
    {
        try
        {
            var records = _voucherService
                .GetMany(x => x.Status == GeneralStatus.Active)
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .ToList();

            return Ok(_mapper.Map<List<VoucherVM>>(records));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while fetching active vouchers");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Lấy các quyền voucher còn khả dụng của user đăng nhập, loại trừ voucher hết hạn,
    /// đã dùng, đã thu hồi hoặc đang được reservation.
    /// </summary>
    /// <returns>Danh sách voucher khả dụng của user hiện tại.</returns>
    [HttpGet("voucher-available")]
    public IActionResult GetAvailable()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(_localizer["voucher_user_not_authenticated"].Value);
            }

            var grants = GetAvailableGrants(userId, DateTime.UtcNow)
                .Include(grant => grant.Voucher)
                .ToList();

            var result = grants
                .Select(grant => new VoucherAvailableVM
                {
                    Voucher = _mapper.Map<VoucherVM>(grant.Voucher),
                    UserId = grant.UserId,
                    VoucherId = grant.VoucherId,
                    ExpireAt = grant.ExpireAt,
                    IsUsed = grant.IsUsed,
                    UsedAt = grant.UsedAt,
                    PaymentOrderId = grant.PaymentOrderId,
                    CreatedAt = grant.CreatedAt,
                    GrantedBy = grant.GrantedBy,
                    GrantSource = grant.GrantSource,
                    GrantCampaignId = grant.GrantCampaignId,
                    RevokedAt = grant.RevokedAt,
                    RevokedBy = grant.RevokedBy,
                    RevokeReason = grant.RevokeReason
                })
                .ToList();

            return Ok(result);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while fetching available vouchers");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Admin/maintainer xem voucher chưa bị soft delete; user khác chỉ xem voucher
    /// thuộc quyền sử dụng hiện còn khả dụng của chính mình.
    /// </summary>
    /// <param name="voucherId">Id voucher cần xem.</param>
    /// <returns>Chi tiết voucher hoặc lỗi không tìm thấy.</returns>
    [HttpGet("{voucherId:int}")]
    [Authorize]
    public IActionResult GetById(int voucherId)
    {
        try
        {
            Voucher? entity;
            if (User.IsInRole(SystemRole.Admin.ToRoleName())
                || User.IsInRole(SystemRole.Maintainer.ToRoleName()))
            {
                entity = _voucherService
                    .GetMany(x => x.Id == voucherId && x.Status != GeneralStatus.Deleted)
                    .AsNoTracking()
                    .FirstOrDefault();
            }
            else
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return NotFound(_localizer["voucher_not_found"].Value);
                }

                entity = GetAvailableGrants(userId, DateTime.UtcNow)
                    .Where(grant => grant.VoucherId == voucherId)
                    .Select(grant => grant.Voucher)
                    .FirstOrDefault();
            }

            return entity == null
                ? NotFound(_localizer["voucher_not_found"].Value)
                : Ok(_mapper.Map<VoucherVM>(entity));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while fetching VoucherId: {VoucherId}", voucherId);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Cùng một predicate cho danh sách và quyền xem chi tiết của user.
    /// Các subquery được thực thi trong database, không truy vấn riêng từng grant.
    /// </summary>
    private IQueryable<UserVoucher> GetAvailableGrants(string userId, DateTime now)
    {
        var vouchers = _voucherService.GetMany(voucher =>
            voucher.Status == GeneralStatus.Active
            && (!voucher.StartDate.HasValue || voucher.StartDate <= now)
            && (!voucher.EndDate.HasValue || voucher.EndDate > now));
        var reservations = _voucherUsageService.GetMany(usage =>
            usage.UserId == userId
            && usage.Status == VoucherUsageStatus.Reserved
            && (!usage.ReservedUntil.HasValue || usage.ReservedUntil > now));

        return _userVoucherService
            .GetMany(grant => grant.UserId == userId
                && !grant.IsUsed
                && grant.RevokedAt == null
                && (!grant.ExpireAt.HasValue || grant.ExpireAt > now))
            .Where(grant => vouchers.Any(voucher => voucher.Id == grant.VoucherId)
                && !reservations.Any(usage => usage.VoucherId == grant.VoucherId))
            .AsNoTracking();
    }

    /// <summary>
    /// Lấy danh sách voucher quản trị theo bộ lọc và phân trang.
    /// </summary>
    /// <param name="request">Từ khóa, trạng thái, loại voucher và thông tin phân trang.</param>
    /// <returns>Danh sách voucher cùng tổng số bản ghi.</returns>
    [HttpPost("[action]")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public IActionResult Pagination([FromBody] VoucherPagingRequest request)
    {
        try
        {
            if (request == null)
            {
                return BadRequest(_localizer["invalid_request"].Value);
            }

            var pageNumber = Math.Max(1, request.PageNumber);
            var query = _voucherService
                .GetMany(x => x.Status != GeneralStatus.Deleted
                    && (!request.Status.HasValue || x.Status == request.Status.Value)
                    && (!request.VoucherTypeId.HasValue || x.VoucherTypeId == request.VoucherTypeId.Value))
                .AsNoTracking();

            int totalRecords;
            List<Voucher> records;
            if (string.IsNullOrWhiteSpace(request.Keyword))
            {
                totalRecords = query.Count();
                records = query
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id)
                    .Skip((pageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();
            }
            else
            {
                var keyword = request.Keyword.Trim();
                var filtered = query
                    .AsEnumerable()
                    .Where(x => VietnameseStringHelper.ContainsNormalized(x.Code, keyword)
                        || VietnameseStringHelper.ContainsNormalized(x.Name, keyword)
                        || VietnameseStringHelper.ContainsNormalized(x.Description, keyword))
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id)
                    .ToList();

                totalRecords = filtered.Count;
                records = filtered
                    .Skip((pageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();
            }

            return Ok(new PagingResponse<VoucherVM>
            {
                Records = _mapper.Map<List<VoucherVM>>(records),
                TotalRecords = totalRecords,
                PageNumber = pageNumber
            });
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while paging vouchers");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Tạo một voucher mới sau khi kiểm tra dữ liệu và mã trùng.
    /// </summary>
    /// <param name="request">Thông tin cấu hình voucher.</param>
    /// <returns>Voucher vừa tạo.</returns>
    [HttpPost]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public async Task<IActionResult> Create([FromBody] VoucherCreateRequest request)
    {
        try
        {
            var validationError = ValidateRequest(request);
            if (validationError != null)
            {
                return BadRequest(_localizer[validationError].Value);
            }

            var code = NormalizeCode(request.Code!);
            if (await _voucherService.IsDuplicateCode(code))
            {
                return BadRequest(_localizer["voucher_code_duplicate"].Value);
            }

            if (!_voucherTypeService.GetMany(x => x.Id == request.VoucherTypeId && x.Status != GeneralStatus.Deleted).Any())
            {
                return BadRequest(_localizer["voucher_type_not_found"].Value);
            }

            var entity = new Voucher
            {
                Code = code,
                Name = request.Name!.Trim(),
                Description = request.Description,
                IsDefault = request.IsDefault ?? false,
                SortOrder = request.SortOrder ?? 0,
                VoucherTypeId = request.VoucherTypeId,
                DiscountType = request.DiscountType,
                DiscountValue = request.DiscountValue,
                Condition = request.Condition,
                MaxUsage = request.MaxUsage,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                MinOrderAmount = request.MinOrderAmount,
                MaxDiscountAmount = request.MaxDiscountAmount,
                Status = GeneralStatus.Active,
                CreatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _voucherService.Add(entity);
            _voucherService.SaveChanges();
            return Ok(_mapper.Map<VoucherVM>(entity));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while creating a voucher");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Cập nhật cấu hình của một voucher chưa bị soft delete.
    /// </summary>
    /// <param name="id">Id voucher cần cập nhật.</param>
    /// <param name="request">Thông tin cấu hình mới.</param>
    /// <returns>Voucher sau khi cập nhật.</returns>
    [HttpPut("{id:int}")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public async Task<IActionResult> Update(int id, [FromBody] VoucherUpdateRequest request)
    {
        try
        {
            var validationError = ValidateRequest(request);
            if (validationError != null)
            {
                return BadRequest(_localizer[validationError].Value);
            }

            var entity = _voucherService
                .GetMany(x => x.Id == id && x.Status != GeneralStatus.Deleted)
                .FirstOrDefault();
            if (entity == null)
            {
                return NotFound(_localizer["voucher_not_found"].Value);
            }

            var code = NormalizeCode(request.Code!);
            if (await _voucherService.IsDuplicateCode(code, id))
            {
                return BadRequest(_localizer["voucher_code_duplicate"].Value);
            }

            if (!_voucherTypeService.GetMany(x => x.Id == request.VoucherTypeId && x.Status != GeneralStatus.Deleted).Any())
            {
                return BadRequest(_localizer["voucher_type_not_found"].Value);
            }

            entity.Code = code;
            entity.Name = request.Name!.Trim();
            entity.Description = request.Description;
            entity.IsDefault = request.IsDefault ?? false;
            entity.SortOrder = request.SortOrder ?? 0;
            entity.VoucherTypeId = request.VoucherTypeId;
            entity.DiscountType = request.DiscountType;
            entity.DiscountValue = request.DiscountValue;
            entity.Condition = request.Condition;
            entity.MaxUsage = request.MaxUsage;
            entity.StartDate = request.StartDate;
            entity.EndDate = request.EndDate;
            entity.MinOrderAmount = request.MinOrderAmount;
            entity.MaxDiscountAmount = request.MaxDiscountAmount;
            entity.UpdatedAt = DateTime.UtcNow;

            _voucherService.Update(entity);
            _voucherService.SaveChanges();
            return Ok(_mapper.Map<VoucherVM>(entity));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while updating VoucherId: {VoucherId}", id);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Soft delete một voucher bằng cách chuyển trạng thái sang Deleted.
    /// </summary>
    /// <param name="id">Id voucher cần xóa mềm.</param>
    /// <returns>Trạng thái thành công hoặc lỗi không tìm thấy.</returns>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public IActionResult Delete(int id)
    {
        try
        {
            var entity = _voucherService
                .GetMany(x => x.Id == id && x.Status != GeneralStatus.Deleted)
                .FirstOrDefault();
            if (entity == null)
            {
                return NotFound(_localizer["voucher_not_found"].Value);
            }

            entity.Status = GeneralStatus.Deleted;
            entity.UpdatedAt = DateTime.UtcNow;
            _voucherService.Update(entity);
            _voucherService.SaveChanges();
            return Ok();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while deleting VoucherId: {VoucherId}", id);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Thu hồi hàng loạt quyền chưa dùng của voucher.
    /// Quyền đã dùng, đã thu hồi hoặc đang reservation sẽ được giữ nguyên.
    /// </summary>
    /// <param name="voucherId">Id voucher cần thu hồi quyền.</param>
    /// <param name="request">Lý do thu hồi.</param>
    /// <returns>Counters kết quả thu hồi.</returns>
    [HttpPost("revoke/{voucherId:int}")]
    [Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
    public IActionResult Revoke(int voucherId, [FromBody] VoucherRevokeRequest request)
    {
        try
        {
            if (request == null)
            {
                return BadRequest(_localizer["invalid_request"].Value);
            }

            var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(actorUserId))
            {
                return Unauthorized(_localizer["voucher_user_not_authenticated"].Value);
            }

            if (!_voucherService.GetMany(x => x.Id == voucherId && x.Status != GeneralStatus.Deleted).Any())
            {
                return NotFound(_localizer["voucher_not_found"].Value);
            }

            return Ok(_voucherService.RevokeAllUserVouchers(voucherId, actorUserId, request.Reason));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while revoking VoucherId: {VoucherId}", voucherId);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Kiểm tra dữ liệu cấu hình voucher trước khi tạo hoặc cập nhật.
    /// </summary>
    /// <param name="request">Request cần kiểm tra.</param>
    /// <returns>Localization key của lỗi hoặc null nếu hợp lệ.</returns>
    private string? ValidateRequest(VoucherCreateRequest? request)
    {
        if (request == null)
        {
            return "invalid_request";
        }

        if (string.IsNullOrWhiteSpace(request.Code) || request.Code.Trim().Length > 50
            || string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 255)
        {
            return "voucher_fields_invalid";
        }

        if (request.DiscountType is not 0 and not 1)
        {
            return "voucher_discount_type_invalid";
        }

        if (request.DiscountType == 0
            && (request.DiscountValue <= 0 || request.DiscountValue > 100))
        {
            return "voucher_discount_value_invalid";
        }

        if (request.DiscountType == 1
            && (request.DiscountValue <= 0 || request.MaxDiscountAmount.HasValue))
        {
            return "voucher_discount_value_invalid";
        }

        if (request.MaxUsage < 0)
        {
            return "voucher_max_usage_invalid";
        }

        if (request.MaxDiscountAmount.HasValue && request.MaxDiscountAmount <= 0)
        {
            return "voucher_amount_or_date_invalid";
        }

        if (request.MinOrderAmount < 0
            || request.MaxDiscountAmount < 0
            || (request.StartDate.HasValue && request.EndDate.HasValue && request.StartDate >= request.EndDate))
        {
            return "voucher_amount_or_date_invalid";
        }

        return null;
    }

    /// <summary>
    /// Chuẩn hóa mã voucher theo quy tắc lưu trữ của hệ thống.
    /// </summary>
    /// <param name="code">Mã voucher đầu vào.</param>
    /// <returns>Mã đã trim và chuyển thành chữ in hoa.</returns>
    private static string NormalizeCode(string code) => code.Trim().ToUpperInvariant();
}
