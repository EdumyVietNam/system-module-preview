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
/// API quản lý bộ điều kiện cấp voucher cho campaign.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
public class VoucherGrantRulesController : ControllerBase
{
    private readonly ILogger<VoucherGrantRulesController> _logger;
    private readonly IMapper _mapper;
    private readonly IStringLocalizer _localizer;
    private readonly IVoucherGrantRulesService _rulesService;
    private readonly IVoucherGrantCampaignService _campaignService;
    private readonly IVoucherGrantCampaignResultService _resultService;

    /// <summary>
    /// Khởi tạo controller quản lý bộ điều kiện cấp voucher.
    /// </summary>
    /// <param name="logger">Bộ ghi log.</param>
    /// <param name="mapper">Mapper entity và view model.</param>
    /// <param name="stringLocalizerFactory">Factory tạo localizer.</param>
    /// <param name="rulesService">Service bộ điều kiện.</param>
    /// <param name="campaignService">Service campaign.</param>
    /// <param name="resultService">Service kết quả campaign.</param>
    public VoucherGrantRulesController(
        ILogger<VoucherGrantRulesController> logger,
        IMapper mapper,
        IStringLocalizerFactory stringLocalizerFactory,
        IVoucherGrantRulesService rulesService,
        IVoucherGrantCampaignService campaignService,
        IVoucherGrantCampaignResultService resultService)
    {
        _logger = logger;
        _mapper = mapper;
        _rulesService = rulesService;
        _campaignService = campaignService;
        _resultService = resultService;
        _localizer = stringLocalizerFactory.Create("VoucherGrantRulesController", "Presentation.SystemManagement.API");
    }

    /// <summary>
    /// Lấy các bộ điều kiện đang hoạt động.
    /// </summary>
    [HttpGet]
    public IActionResult GetActive()
    {
        try
        {
            var records = _rulesService.GetMany(x => x.Status == GeneralStatus.Active)
                .AsNoTracking().OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id).ToList();
            return Ok(_mapper.Map<List<VoucherGrantRulesVM>>(records));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while fetching active voucher grant rules");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Lấy chi tiết một bộ điều kiện chưa bị xóa mềm.
    /// </summary>
    /// <param name="voucherGrantRuleId">Id bộ điều kiện.</param>
    [HttpGet("{voucherGrantRuleId:int}")]
    public IActionResult GetById(int voucherGrantRuleId)
    {
        try
        {
            var entity = _rulesService.GetMany(x => x.Id == voucherGrantRuleId && x.Status != GeneralStatus.Deleted)
                .AsNoTracking().FirstOrDefault();
            return entity == null
                ? NotFound(_localizer["voucher_grant_rule_not_found"].Value)
                : Ok(_mapper.Map<VoucherGrantRulesVM>(entity));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while fetching voucher grant rule {RuleId}", voucherGrantRuleId);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Phân trang các bộ điều kiện theo keyword, campaign và trạng thái.
    /// </summary>
    /// <param name="request">Bộ lọc và thông tin phân trang.</param>
    [HttpPost("[action]")]
    public IActionResult Pagination([FromBody] VoucherGrantRulesPagingRequest request)
    {
        try
        {
            if (request == null) return BadRequest(_localizer["invalid_request"].Value);
            var pageNumber = Math.Max(1, request.PageNumber);
            var query = _rulesService.GetMany(x => x.Status != GeneralStatus.Deleted
                    && (!request.CampaignId.HasValue || x.CampaignId == request.CampaignId.Value)
                    && (!request.Status.HasValue || x.Status == request.Status.Value))
                .AsNoTracking().OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id);

            var recordsQuery = query.AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                recordsQuery = recordsQuery.AsEnumerable().Where(x =>
                    VietnameseStringHelper.ContainsNormalized(x.Code, keyword)
                    || VietnameseStringHelper.ContainsNormalized(x.Name, keyword)
                    || VietnameseStringHelper.ContainsNormalized(x.Description, keyword)).AsQueryable();
            }

            var totalRecords = recordsQuery.Count();
            var records = recordsQuery.Skip((pageNumber - 1) * request.PageSize).Take(request.PageSize).ToList();
            return Ok(new PagingResponse<VoucherGrantRulesVM>
            {
                Records = _mapper.Map<List<VoucherGrantRulesVM>>(records),
                TotalRecords = totalRecords,
                PageNumber = pageNumber
            });
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while paging voucher grant rules");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Tạo bộ điều kiện cho một campaign chưa có rule.
    /// </summary>
    /// <param name="request">Dữ liệu bộ điều kiện.</param>
    [HttpPost]
    public IActionResult Create([FromBody] VoucherGrantRulesCreateRequest request)
    {
        try
        {
            var validationError = ValidateRequest(request);
            if (validationError != null) return BadRequest(_localizer[validationError].Value);
            if (!_campaignService.GetMany(x => x.Id == request.CampaignId && x.Status != GeneralStatus.Deleted).Any())
                return NotFound(_localizer["voucher_grant_campaign_not_found"].Value);
            if (_rulesService.GetMany(x => x.CampaignId == request.CampaignId).Any())
                return Conflict(_localizer["voucher_grant_rule_duplicate"].Value);

            var entity = MapToEntity(request);
            entity.Status = GeneralStatus.Active;
            entity.CreatedAt = DateTime.UtcNow;
            entity.CreatedBy = User.Identity?.Name;
            _rulesService.Add(entity);
            _rulesService.SaveChanges();
            return Ok(_mapper.Map<VoucherGrantRulesVM>(entity));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while creating voucher grant rule");
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Cập nhật bộ điều kiện khi campaign chưa Published và chưa có kết quả.
    /// </summary>
    /// <param name="id">Id bộ điều kiện.</param>
    /// <param name="request">Dữ liệu cập nhật.</param>
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] VoucherGrantRulesUpdateRequest request)
    {
        try
        {
            var validationError = ValidateRequest(request);
            if (validationError != null) return BadRequest(_localizer[validationError].Value);
            var entity = _rulesService.GetMany(x => x.Id == id && x.Status != GeneralStatus.Deleted).FirstOrDefault();
            if (entity == null) return NotFound(_localizer["voucher_grant_rule_not_found"].Value);
            if (entity.CampaignId != request.CampaignId)
                return BadRequest(_localizer["voucher_grant_rule_campaign_immutable"].Value);
            var campaign = _campaignService.GetMany(x => x.Id == entity.CampaignId).FirstOrDefault();
            if (campaign == null) return NotFound(_localizer["voucher_grant_campaign_not_found"].Value);
            if (campaign.BusinessStatus == BusinessStatus.Published
                || _resultService.GetMany(x => x.CampaignId == entity.CampaignId).Any())
                return Conflict(_localizer["voucher_grant_rule_locked"].Value);

            ApplyRequest(entity, request);
            entity.UpdatedAt = DateTime.UtcNow;
            _rulesService.Update(entity);
            _rulesService.SaveChanges();
            return Ok(_mapper.Map<VoucherGrantRulesVM>(entity));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while updating voucher grant rule {RuleId}", id);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Soft delete bộ điều kiện chưa bị khóa bởi vòng đời campaign.
    /// </summary>
    /// <param name="id">Id bộ điều kiện.</param>
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        try
        {
            var entity = _rulesService.GetMany(x => x.Id == id && x.Status != GeneralStatus.Deleted).FirstOrDefault();
            if (entity == null) return NotFound(_localizer["voucher_grant_rule_not_found"].Value);
            var campaign = _campaignService.GetMany(x => x.Id == entity.CampaignId).FirstOrDefault();
            if (campaign == null) return NotFound(_localizer["voucher_grant_campaign_not_found"].Value);
            if (campaign.BusinessStatus == BusinessStatus.Published
                || _resultService.GetMany(x => x.CampaignId == entity.CampaignId).Any())
                return Conflict(_localizer["voucher_grant_rule_locked"].Value);

            entity.Status = GeneralStatus.Deleted;
            entity.UpdatedAt = DateTime.UtcNow;
            _rulesService.Update(entity);
            _rulesService.SaveChanges();
            return Ok();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Error occurred while deleting voucher grant rule {RuleId}", id);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Kiểm tra dữ liệu điều kiện trước khi ghi database.
    /// </summary>
    private static string? ValidateRequest(VoucherGrantRulesCreateRequest? request)
    {
        if (request == null || request.CampaignId <= 0) return "invalid_request";
        if (request.Code?.Trim().Length > 50 || request.Name?.Trim().Length > 255)
            return "voucher_grant_rule_invalid";
        if ((request.RegisteredFromUtc.HasValue && request.RegisteredFromUtc.Value.Kind == DateTimeKind.Local)
            || (request.RegisteredToUtc.HasValue && request.RegisteredToUtc.Value.Kind == DateTimeKind.Local)
            || (request.PaidAmount?.PaidFromUtc.HasValue == true && request.PaidAmount.PaidFromUtc.Value.Kind == DateTimeKind.Local)
            || (request.PaidAmount?.PaidToUtc.HasValue == true && request.PaidAmount.PaidToUtc.Value.Kind == DateTimeKind.Local))
            return "voucher_grant_rule_invalid";
        if (!IsDateRangeValid(request.RegisteredFromUtc, request.RegisteredToUtc)
            || !IsRangeValid(request.EnrolledCourses) || !IsRangeValid(request.EnrolledExams)
            || !IsRangeValid(request.EnrolledProductsTotal) || !IsRangeValid(request.CertificateCount)
            || !IsRangeValid(request.PublishedCourses) || !IsRangeValid(request.PublishedExams)
            || !IsRangeValid(request.PublishedProductsTotal) || !IsPaidAmountValid(request.PaidAmount))
            return "voucher_grant_rule_invalid";

        var hasCondition = request.RegisteredFromUtc.HasValue || request.RegisteredToUtc.HasValue
            || request.EnrolledCourses != null || request.EnrolledExams != null
            || request.EnrolledProductsTotal != null || request.CertificateCount != null
            || request.PaidAmount != null || request.PublishedCourses != null
            || request.PublishedExams != null || request.PublishedProductsTotal != null;
        return hasCondition ? null : "voucher_grant_rule_required";
    }

    /// <summary>
    /// Kiểm tra khoảng thời gian theo cận trái đóng, cận phải mở.
    /// </summary>
    private static bool IsDateRangeValid(DateTime? from, DateTime? to)
        => !from.HasValue || !to.HasValue || from.Value < to.Value;

    /// <summary>
    /// Kiểm tra khoảng số nguyên không âm.
    /// </summary>
    private static bool IsRangeValid(VoucherGrantRange? range)
        => range == null || ((range.Min.HasValue || range.Max.HasValue)
            && (!range.Min.HasValue || range.Min.Value >= 0)
            && (!range.Max.HasValue || range.Max.Value >= 0)
            && (!range.Min.HasValue || !range.Max.HasValue || range.Min <= range.Max));

    /// <summary>
    /// Kiểm tra điều kiện tổng tiền và thời gian thanh toán.
    /// </summary>
    private static bool IsPaidAmountValid(VoucherGrantPaidAmountRule? rule)
        => rule == null || ((!rule.Min.HasValue || rule.Min.Value >= 0)
            && (!rule.Max.HasValue || rule.Max.Value >= 0)
            && (!rule.Min.HasValue || !rule.Max.HasValue || rule.Min <= rule.Max)
            && IsDateRangeValid(rule.PaidFromUtc, rule.PaidToUtc)
            && (rule.Min.HasValue || rule.Max.HasValue || rule.PaidFromUtc.HasValue || rule.PaidToUtc.HasValue));

    /// <summary>
    /// Chuyển request tạo mới thành entity.
    /// </summary>
    private static VoucherGrantRules MapToEntity(VoucherGrantRulesCreateRequest request)
    {
        var entity = new VoucherGrantRules();
        ApplyRequest(entity, request);
        return entity;
    }

    /// <summary>
    /// Gán dữ liệu request vào entity mà không thay đổi khóa liên kết.
    /// </summary>
    private static void ApplyRequest(VoucherGrantRules entity, VoucherGrantRulesCreateRequest request)
    {
        entity.CampaignId = request.CampaignId;
        entity.Code = string.IsNullOrWhiteSpace(request.Code) ? null : request.Code.Trim().ToUpperInvariant();
        entity.Name = string.IsNullOrWhiteSpace(request.Name) ? null : request.Name.Trim();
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
    }

    /// <summary>
    /// Sao chép một khoảng điều kiện để tránh dùng trực tiếp object request.
    /// </summary>
    private static VoucherGrantRange? CloneRange(VoucherGrantRange? range)
        => range == null ? null : new VoucherGrantRange { Min = range.Min, Max = range.Max };
}
