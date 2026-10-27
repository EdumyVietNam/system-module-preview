using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Common.Helpers;
using Presentation.Context.DTOs.Pagination;
using Presentation.Context.DTOs.Voucher;
using Presentation.Context.ViewModels;
using Presentation.Models;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers;

/// <summary>
/// API quản lý campaign cấp voucher và kết quả cấp theo user.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
public sealed class VoucherGrantCampaignController : ControllerBase
{
    /// <summary>
    /// Logger của controller.
    /// </summary>
    private readonly ILogger<VoucherGrantCampaignController> _logger;
    /// <summary>
    /// Mapper entity và view model.
    /// </summary>
    private readonly IMapper _mapper;
    /// <summary>
    /// Localizer resource của controller.
    /// </summary>
    private readonly IStringLocalizer _localizer;
    /// <summary>
    /// Service campaign.
    /// </summary>
    private readonly IVoucherGrantCampaignService _campaignService;
    /// <summary>
    /// Service rules.
    /// </summary>
    private readonly IVoucherGrantRulesService _rulesService;
    /// <summary>
    /// Service result.
    /// </summary>
    private readonly IVoucherGrantCampaignResultService _resultService;
    /// <summary>
    /// Service voucher.
    /// </summary>
    private readonly IVoucherService _voucherService;
    /// <summary>
    /// Service quyền voucher.
    /// </summary>
    private readonly IUserVoucherService _userVoucherService;
    /// <summary>
    /// Service user.
    /// </summary>
    private readonly IUserService _userService;

    /// <summary>
    /// Khởi tạo controller campaign cấp voucher.
    /// </summary>
    /// <param name="logger">Bộ ghi log.</param>
    /// <param name="mapper">Mapper entity và view model.</param>
    /// <param name="stringLocalizerFactory">Factory tạo localizer.</param>
    /// <param name="campaignService">Service campaign.</param>
    /// <param name="rulesService">Service rules.</param>
    /// <param name="resultService">Service kết quả.</param>
    /// <param name="voucherService">Service voucher.</param>
    /// <param name="userVoucherService">Service quyền voucher.</param>
    /// <param name="userService">Service user.</param>
    public VoucherGrantCampaignController(
        ILogger<VoucherGrantCampaignController> logger,
        IMapper mapper,
        IStringLocalizerFactory stringLocalizerFactory,
        IVoucherGrantCampaignService campaignService,
        IVoucherGrantRulesService rulesService,
        IVoucherGrantCampaignResultService resultService,
        IVoucherService voucherService,
        IUserVoucherService userVoucherService,
        IUserService userService)
    {
        _logger = logger;
        _mapper = mapper;
        _campaignService = campaignService;
        _rulesService = rulesService;
        _resultService = resultService;
        _voucherService = voucherService;
        _userVoucherService = userVoucherService;
        _userService = userService;
        _localizer = stringLocalizerFactory.Create("VoucherGrantCampaignController", "Presentation.SystemManagement.API");
    }

    /// <summary>
    /// Lấy các campaign chưa bị xóa mềm.
    /// </summary>
    /// <returns>Danh sách campaign kèm voucher, rules và summary kết quả.</returns>
    [HttpGet]
    public IActionResult GetActive()
    {
        try
        {
            var campaigns = _campaignService
                .GetMany(x => x.Status == GeneralStatus.Active)
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .ToList();
            return Ok(campaigns.Select(x => BuildView(x, includeResults: false)).ToList());
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while fetching voucher grant campaigns");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Lấy đầy đủ một campaign, rules, voucher và kết quả theo user.
    /// </summary>
    /// <param name="id">Id campaign.</param>
    /// <returns>Campaign đầy đủ kèm rules, voucher, summary và kết quả theo user.</returns>
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        try
        {
            var campaign = _campaignService
                .GetMany(x => x.Id == id && x.Status != GeneralStatus.Deleted)
                .AsNoTracking()
                .FirstOrDefault();
            return campaign == null
                ? NotFound(_localizer["voucher_grant_campaign_not_found"].Value)
                : Ok(BuildView(campaign, includeResults: true));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while fetching voucher grant campaign {CampaignId}", id);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Phân trang campaign theo keyword, voucher, trạng thái nghiệp vụ và trạng thái lưu trữ.
    /// </summary>
    /// <param name="request">Bộ lọc và thông tin phân trang.</param>
    /// <returns>Danh sách campaign kèm summary; Results là null ở response phân trang.</returns>
    [HttpPost("[action]")]
    public IActionResult Pagination([FromBody] VoucherGrantCampaignPagingRequest request)
    {
        try
        {
            if (request == null)
            {
                return BadRequest(_localizer["invalid_request"].Value);
            }

            var pageNumber = Math.Max(1, request.PageNumber);
            var query = _campaignService
                .GetMany(x => x.Status != GeneralStatus.Deleted
                    && (!request.VoucherId.HasValue || x.VoucherId == request.VoucherId.Value)
                    && (!request.BusinessStatus.HasValue || x.BusinessStatus == request.BusinessStatus.Value)
                    && (!request.Status.HasValue || x.Status == request.Status.Value))
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id);

            var recordsQuery = query.AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                recordsQuery = recordsQuery.AsEnumerable()
                    .Where(x => VietnameseStringHelper.ContainsNormalized(x.Code, keyword)
                        || VietnameseStringHelper.ContainsNormalized(x.Name, keyword)
                        || VietnameseStringHelper.ContainsNormalized(x.Description, keyword))
                    .AsQueryable();
            }

            var totalRecords = recordsQuery.Count();
            var records = recordsQuery
                .Skip((pageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return Ok(new PagingResponse<VoucherGrantCampaignVM>
            {
                PageNumber = pageNumber,
                TotalRecords = totalRecords,
                Records = records.Select(x => BuildView(x, includeResults: false)).ToList()
            });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while paging voucher grant campaigns");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Tạo campaign cấp voucher mới.
    /// </summary>
    /// <param name="request">Thông tin campaign và rules nullable.</param>
    /// <returns>Campaign vừa tạo với đầy đủ thông tin liên kết.</returns>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] VoucherGrantCampaignCreateRequest request)
    {
        try
        {
            var validationError = ValidateRequest(request);
            if (validationError != null)
            {
                return BadRequest(_localizer[validationError].Value);
            }

            if (await _campaignService.IsDuplicateCode(NormalizeCode(request.Code) ?? string.Empty))
            {
                return Conflict(_localizer["voucher_grant_campaign_code_duplicate"].Value);
            }

            var voucher = _voucherService
                .GetMany(x => x.Id == request.VoucherId && x.Status != GeneralStatus.Deleted)
                .FirstOrDefault();
            if (voucher == null)
            {
                return NotFound(_localizer["voucher_grant_voucher_not_found"].Value);
            }

            if (request.BusinessStatus == BusinessStatus.Published && request.Rules == null)
            {
                return BadRequest(_localizer["voucher_grant_rules_required"].Value);
            }

            if (request.BusinessStatus == BusinessStatus.Published && voucher.Status != GeneralStatus.Active)
            {
                return BadRequest(_localizer["voucher_grant_voucher_inactive"].Value);
            }

            var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var entity = new VoucherGrantCampaign
            {
                Code = NormalizeCode(request.Code),
                Name = NormalizeText(request.Name),
                Description = request.Description?.Trim(),
                IsDefault = request.IsDefault ?? false,
                SortOrder = request.SortOrder ?? 0,
                VoucherId = voucher.Id,
                BusinessStatus = request.BusinessStatus,
                Status = GeneralStatus.Active,
                CreatedBy = actorUserId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = actorUserId
            };

            if (request.Rules != null)
            {
                var rules = MapRules(entity, request.Rules, actorUserId);
                entity.Rules = rules;
            }

            _campaignService.Add(entity);
            _campaignService.SaveChanges();
            return Ok(BuildView(entity, includeResults: true));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while creating voucher grant campaign");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Cập nhật campaign và rules nested khi campaign chưa bị khóa.
    /// </summary>
    /// <param name="id">Id campaign.</param>
    /// <param name="request">Thông tin campaign và rules nullable.</param>
    /// <returns>Campaign sau cập nhật với đầy đủ thông tin liên kết.</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] VoucherGrantCampaignUpdateRequest request)
    {
        try
        {
            var validationError = ValidateRequest(request);
            if (validationError != null)
            {
                return BadRequest(_localizer[validationError].Value);
            }

            var entity = _campaignService
                .GetMany(x => x.Id == id && x.Status != GeneralStatus.Deleted)
                .FirstOrDefault();
            if (entity == null)
            {
                return NotFound(_localizer["voucher_grant_campaign_not_found"].Value);
            }

            if (entity.BusinessStatus == BusinessStatus.Published
                || _resultService.GetMany(x => x.CampaignId == id).Any())
            {
                return Conflict(_localizer["voucher_grant_campaign_locked"].Value);
            }

            if (await _campaignService.IsDuplicateCode(NormalizeCode(request.Code) ?? string.Empty, id))
            {
                return Conflict(_localizer["voucher_grant_campaign_code_duplicate"].Value);
            }

            var voucher = _voucherService
                .GetMany(x => x.Id == request.VoucherId && x.Status != GeneralStatus.Deleted)
                .FirstOrDefault();
            if (voucher == null)
            {
                return NotFound(_localizer["voucher_grant_voucher_not_found"].Value);
            }

            if (request.BusinessStatus == BusinessStatus.Published && voucher.Status != GeneralStatus.Active)
            {
                return BadRequest(_localizer["voucher_grant_voucher_inactive"].Value);
            }

            var existingRules = _rulesService
                .GetMany(x => x.CampaignId == id && x.Status != GeneralStatus.Deleted)
                .FirstOrDefault();
            if (request.BusinessStatus == BusinessStatus.Published && request.Rules == null && existingRules == null)
            {
                return BadRequest(_localizer["voucher_grant_rules_required"].Value);
            }

            var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            entity.Code = NormalizeCode(request.Code);
            entity.Name = NormalizeText(request.Name);
            entity.Description = request.Description?.Trim();
            entity.IsDefault = request.IsDefault ?? false;
            entity.SortOrder = request.SortOrder ?? 0;
            entity.VoucherId = voucher.Id;
            entity.BusinessStatus = request.BusinessStatus;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = actorUserId;

            if (request.Rules != null)
            {
                if (existingRules == null)
                {
                    _rulesService.Add(MapRules(entity, request.Rules, actorUserId));
                }
                else
                {
                    ApplyRules(existingRules, request.Rules, actorUserId);
                    _rulesService.Update(existingRules);
                }
            }

            _campaignService.Update(entity);
            _campaignService.SaveChanges();
            return Ok(BuildView(entity, includeResults: true));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while updating voucher grant campaign {CampaignId}", id);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Soft delete campaign chưa phát sinh kết quả hoặc quyền voucher.
    /// </summary>
    /// <param name="id">Id campaign.</param>
    /// <returns>200 khi campaign và rules được xóa mềm.</returns>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            var entity = _campaignService
                .GetMany(x => x.Id == id && x.Status != GeneralStatus.Deleted)
                .FirstOrDefault();
            if (entity == null)
            {
                return NotFound(_localizer["voucher_grant_campaign_not_found"].Value);
            }

            if (_resultService.GetMany(x => x.CampaignId == id).Any()
                || _userVoucherService.GetMany(x => x.GrantCampaignId == id).Any())
            {
                return Conflict(_localizer["voucher_grant_campaign_locked"].Value);
            }

            entity.Status = GeneralStatus.Deleted;
            entity.UpdatedAt = DateTime.UtcNow;
            entity.UpdatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var rules = _rulesService.GetMany(x => x.CampaignId == id && x.Status != GeneralStatus.Deleted).ToList();
            foreach (var rule in rules)
            {
                rule.Status = GeneralStatus.Deleted;
                rule.UpdatedAt = DateTime.UtcNow;
                _rulesService.Update(rule);
            }

            _campaignService.Update(entity);
            _campaignService.SaveChanges();
            return Ok();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while deleting voucher grant campaign {CampaignId}", id);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Dựng response campaign cùng các liên kết nullable và summary kết quả.
    /// </summary>
    /// <param name="campaign">Entity campaign cần trả về.</param>
    /// <param name="includeResults">Cho biết có tải chi tiết từng kết quả hay không.</param>
    /// <returns>View model campaign đầy đủ thông tin liên kết.</returns>
    private VoucherGrantCampaignVM BuildView(VoucherGrantCampaign campaign, bool includeResults)
    {
        var voucher = _voucherService.GetMany(x => x.Id == campaign.VoucherId).AsNoTracking().FirstOrDefault();
        var rules = _rulesService.GetMany(x => x.CampaignId == campaign.Id && x.Status != GeneralStatus.Deleted)
            .AsNoTracking().FirstOrDefault();
        var results = includeResults
            ? _resultService.GetMany(x => x.CampaignId == campaign.Id).AsNoTracking().ToList()
            : new List<VoucherGrantCampaignResult>();
        var resultStatuses = includeResults
            ? results.Select(x => x.Status)
            : _resultService.GetMany(x => x.CampaignId == campaign.Id).AsNoTracking().Select(x => x.Status).ToList();
        var userIds = results.Select(x => x.UserId).Distinct().ToList();
        var users = new Dictionary<string, ApplicationUser>(StringComparer.Ordinal);
        var grants = new Dictionary<string, UserVoucher>(StringComparer.Ordinal);
        if (includeResults && userIds.Count > 0)
        {
            users = _userService.GetMany(x => userIds.Contains(x.Id))
                .AsNoTracking()
                .ToDictionary(x => x.Id, StringComparer.Ordinal);
            grants = _userVoucherService.GetMany(x => x.VoucherId == campaign.VoucherId && userIds.Contains(x.UserId))
                .AsNoTracking()
                .ToDictionary(x => x.UserId, StringComparer.Ordinal);
        }

        return new VoucherGrantCampaignVM
        {
            Id = campaign.Id,
            Code = campaign.Code,
            Name = campaign.Name,
            Description = campaign.Description,
            IsDefault = campaign.IsDefault,
            SortOrder = campaign.SortOrder,
            CreatedAt = campaign.CreatedAt,
            CreatedBy = campaign.CreatedBy,
            UpdatedAt = campaign.UpdatedAt,
            Status = campaign.Status,
            VoucherId = campaign.VoucherId,
            Voucher = voucher == null ? null : _mapper.Map<VoucherVM>(voucher),
            BusinessStatus = campaign.BusinessStatus,
            UpdatedBy = campaign.UpdatedBy,
            Rules = rules == null ? null : _mapper.Map<VoucherGrantRulesVM>(rules),
            Summary = BuildSummary(resultStatuses),
            Results = includeResults
                ? results.Select(x => MapResult(x, users, grants)).ToList()
                : null
        };
    }

    /// <summary>
    /// Tính thống kê kết quả theo trạng thái.
    /// </summary>
    /// <param name="resultStatuses">Các trạng thái kết quả của campaign.</param>
    /// <returns>Summary số lượng theo từng trạng thái.</returns>
    private static VoucherGrantCampaignResultSummaryVM BuildSummary(
        IEnumerable<VoucherGrantCampaignResultStatus> resultStatuses)
    {
        var statuses = resultStatuses.ToList();
        return new VoucherGrantCampaignResultSummaryVM
        {
            Total = statuses.Count,
            Pending = statuses.Count(x => x == VoucherGrantCampaignResultStatus.Pending),
            Granted = statuses.Count(x => x == VoucherGrantCampaignResultStatus.Granted),
            AlreadyGranted = statuses.Count(x => x == VoucherGrantCampaignResultStatus.AlreadyGranted),
            Skipped = statuses.Count(x => x == VoucherGrantCampaignResultStatus.Skipped),
            Failed = statuses.Count(x => x == VoucherGrantCampaignResultStatus.Failed)
        };
    }

    /// <summary>
    /// Chuyển một kết quả cấp voucher sang response an toàn cho API quản trị.
    /// </summary>
    /// <param name="result">Entity kết quả cấp.</param>
    /// <param name="users">User được tra theo id.</param>
    /// <param name="grants">Quyền voucher được tra theo user id.</param>
    /// <returns>Response kết quả kèm user và quyền voucher nullable.</returns>
    private static VoucherGrantCampaignResultVM MapResult(
        VoucherGrantCampaignResult result,
        IReadOnlyDictionary<string, ApplicationUser> users,
        IReadOnlyDictionary<string, UserVoucher> grants)
    {
        users.TryGetValue(result.UserId, out var user);
        grants.TryGetValue(result.UserId, out var grant);
        return new VoucherGrantCampaignResultVM
        {
            CampaignId = result.CampaignId,
            UserId = result.UserId,
            User = user == null ? null : new VoucherGrantUserVM
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                FullName = user.FullName,
                AvatarUrl = user.AvatarUrl,
                Status = user.Status,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                LastLoginAt = user.LastLoginAt
            },
            Status = result.Status,
            ReasonCode = result.ReasonCode,
            ProcessedAt = result.ProcessedAt,
            GrantedAt = result.GrantedAt,
            UserVoucher = grant == null ? null : new VoucherGrantUserVoucherVM
            {
                UserId = grant.UserId,
                VoucherId = grant.VoucherId,
                GrantCampaignId = grant.GrantCampaignId,
                ExpireAt = grant.ExpireAt,
                IsUsed = grant.IsUsed,
                UsedAt = grant.UsedAt,
                PaymentOrderId = grant.PaymentOrderId,
                CreatedAt = grant.CreatedAt,
                GrantedBy = grant.GrantedBy,
                GrantSource = grant.GrantSource,
                RevokedAt = grant.RevokedAt,
                RevokedBy = grant.RevokedBy,
                RevokeReason = grant.RevokeReason
            }
        };
    }

    /// <summary>
    /// Tạo entity rules từ payload nested của campaign.
    /// </summary>
    /// <param name="campaign">Campaign sở hữu rules.</param>
    /// <param name="request">Payload rules.</param>
    /// <param name="actorUserId">User thực hiện thao tác.</param>
    /// <returns>Entity rules đã được gán dữ liệu.</returns>
    private static VoucherGrantRules MapRules(
        VoucherGrantCampaign campaign,
        VoucherGrantCampaignRulesRequest request,
        string? actorUserId)
    {
        var rules = new VoucherGrantRules { Campaign = campaign, CampaignId = campaign.Id };
        ApplyRules(rules, request, actorUserId);
        rules.CreatedBy = actorUserId;
        return rules;
    }

    /// <summary>
    /// Gán payload rules vào entity và cập nhật audit fields.
    /// </summary>
    /// <param name="entity">Entity rules đích.</param>
    /// <param name="request">Payload rules.</param>
    /// <param name="actorUserId">User thực hiện thao tác.</param>
    private static void ApplyRules(
        VoucherGrantRules entity,
        VoucherGrantCampaignRulesRequest request,
        string? actorUserId)
    {
        entity.Code = NormalizeCode(request.Code);
        entity.Name = NormalizeText(request.Name);
        entity.Description = request.Description?.Trim();
        entity.RegisteredFromUtc = request.RegisteredFromUtc;
        entity.RegisteredToUtc = request.RegisteredToUtc;
        entity.EnrolledCourses = CloneRange(request.EnrolledCourses);
        entity.EnrolledExams = CloneRange(request.EnrolledExams);
        entity.EnrolledProductsTotal = CloneRange(request.EnrolledProductsTotal);
        entity.CertificateCount = CloneRange(request.CertificateCount);
        entity.PaidAmount = request.PaidAmount == null ? null : new VoucherGrantPaidAmountRule
        {
            Min = request.PaidAmount.Min,
            Max = request.PaidAmount.Max,
            PaidFromUtc = request.PaidAmount.PaidFromUtc,
            PaidToUtc = request.PaidAmount.PaidToUtc
        };
        entity.PublishedCourses = CloneRange(request.PublishedCourses);
        entity.PublishedExams = CloneRange(request.PublishedExams);
        entity.PublishedProductsTotal = CloneRange(request.PublishedProductsTotal);
        entity.Status = GeneralStatus.Active;
        entity.UpdatedAt = DateTime.UtcNow;
        if (entity.CreatedAt == default)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = actorUserId;
        }
    }

    /// <summary>
    /// Kiểm tra payload campaign trước khi ghi database.
    /// </summary>
    /// <param name="request">Payload campaign cần kiểm tra.</param>
    /// <returns>Localization key của lỗi hoặc null nếu hợp lệ.</returns>
    private static string? ValidateRequest(VoucherGrantCampaignCreateRequest? request)
    {
        if (request == null || request.VoucherId <= 0)
            return "invalid_request";
        if (request.Code?.Trim().Length > 50 || request.Name?.Trim().Length > 255)
            return "voucher_grant_campaign_invalid";
        if (request.BusinessStatus is not BusinessStatus.Draft and not BusinessStatus.Published)
            return "voucher_grant_campaign_invalid";
        return request.Rules == null ? null : ValidateRules(request.Rules);
    }

    /// <summary>
    /// Kiểm tra cấu trúc và giá trị của rules nested.
    /// </summary>
    /// <param name="request">Payload rules cần kiểm tra.</param>
    /// <returns>Localization key của lỗi hoặc null nếu hợp lệ.</returns>
    private static string? ValidateRules(VoucherGrantCampaignRulesRequest request)
    {
        if (request.Code?.Trim().Length > 50 || request.Name?.Trim().Length > 255)
            return "voucher_grant_rule_invalid";
        if ((request.RegisteredFromUtc.HasValue && request.RegisteredFromUtc.Value.Kind == DateTimeKind.Local)
            || (request.RegisteredToUtc.HasValue && request.RegisteredToUtc.Value.Kind == DateTimeKind.Local)
            || (request.PaidAmount?.PaidFromUtc.HasValue == true && request.PaidAmount.PaidFromUtc.Value.Kind == DateTimeKind.Local)
            || (request.PaidAmount?.PaidToUtc.HasValue == true && request.PaidAmount.PaidToUtc.Value.Kind == DateTimeKind.Local))
            return "voucher_grant_rule_invalid";
        if (!IsDateRangeValid(request.RegisteredFromUtc, request.RegisteredToUtc)
            || !IsRangeValid(request.EnrolledCourses)
            || !IsRangeValid(request.EnrolledExams)
            || !IsRangeValid(request.EnrolledProductsTotal)
            || !IsRangeValid(request.CertificateCount)
            || !IsRangeValid(request.PublishedCourses)
            || !IsRangeValid(request.PublishedExams)
            || !IsRangeValid(request.PublishedProductsTotal)
            || !IsPaidAmountValid(request.PaidAmount))
            return "voucher_grant_rule_invalid";
        return HasCondition(request) ? null : "voucher_grant_rule_required";
    }

    /// <summary>
    /// Kiểm tra rules có ít nhất một điều kiện nghiệp vụ.
    /// </summary>
    /// <param name="request">Payload rules.</param>
    /// <returns>True nếu có điều kiện.</returns>
    private static bool HasCondition(VoucherGrantCampaignRulesRequest request)
        => request.RegisteredFromUtc.HasValue || request.RegisteredToUtc.HasValue
            || request.EnrolledCourses != null || request.EnrolledExams != null
            || request.EnrolledProductsTotal != null || request.CertificateCount != null
            || request.PaidAmount != null || request.PublishedCourses != null
            || request.PublishedExams != null || request.PublishedProductsTotal != null;

    /// <summary>
    /// Kiểm tra khoảng thời gian có cận dưới nhỏ hơn cận trên.
    /// </summary>
    /// <param name="from">Cận dưới.</param>
    /// <param name="to">Cận trên.</param>
    /// <returns>True nếu khoảng hợp lệ.</returns>
    private static bool IsDateRangeValid(DateTime? from, DateTime? to)
        => !from.HasValue || !to.HasValue || from.Value < to.Value;

    /// <summary>
    /// Kiểm tra khoảng số nguyên không âm.
    /// </summary>
    /// <param name="range">Khoảng cần kiểm tra.</param>
    /// <returns>True nếu khoảng hợp lệ.</returns>
    private static bool IsRangeValid(VoucherGrantRange? range)
        => range == null || ((range.Min.HasValue || range.Max.HasValue)
            && (!range.Min.HasValue || range.Min.Value >= 0)
            && (!range.Max.HasValue || range.Max.Value >= 0)
            && (!range.Min.HasValue || !range.Max.HasValue || range.Min <= range.Max));

    /// <summary>
    /// Kiểm tra điều kiện số tiền và thời gian thanh toán.
    /// </summary>
    /// <param name="rule">Điều kiện thanh toán.</param>
    /// <returns>True nếu điều kiện hợp lệ.</returns>
    private static bool IsPaidAmountValid(VoucherGrantPaidAmountRule? rule)
        => rule == null || ((rule.Min.HasValue || rule.Max.HasValue || rule.PaidFromUtc.HasValue || rule.PaidToUtc.HasValue)
            && (!rule.Min.HasValue || rule.Min.Value >= 0)
            && (!rule.Max.HasValue || rule.Max.Value >= 0)
            && (!rule.Min.HasValue || !rule.Max.HasValue || rule.Min <= rule.Max)
            && IsDateRangeValid(rule.PaidFromUtc, rule.PaidToUtc));

    /// <summary>
    /// Sao chép khoảng điều kiện để tách payload khỏi entity.
    /// </summary>
    /// <param name="range">Khoảng cần sao chép.</param>
    /// <returns>Khoảng mới hoặc null.</returns>
    private static VoucherGrantRange? CloneRange(VoucherGrantRange? range)
        => range == null ? null : new VoucherGrantRange { Min = range.Min, Max = range.Max };

    /// <summary>
    /// Chuẩn hóa mã campaign hoặc rule.
    /// </summary>
    /// <param name="code">Mã đầu vào.</param>
    /// <returns>Mã uppercase đã trim hoặc null.</returns>
    private static string? NormalizeCode(string? code)
        => string.IsNullOrWhiteSpace(code) ? null : code.Trim().ToUpperInvariant();

    /// <summary>
    /// Chuẩn hóa text tùy chọn.
    /// </summary>
    /// <param name="value">Text đầu vào.</param>
    /// <returns>Text đã trim hoặc null.</returns>
    private static string? NormalizeText(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
