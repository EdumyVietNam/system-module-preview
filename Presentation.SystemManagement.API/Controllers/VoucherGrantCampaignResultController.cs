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
using Presentation.SystemManagement.API.Helpers;

namespace Presentation.SystemManagement.API.Controllers;

/// <summary>
/// API read-only tra cứu kết quả cấp voucher theo campaign.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = AuthorizePolicies.AdminOrMaintainer)]
public sealed class VoucherGrantCampaignResultController : ControllerBase
{
    private readonly ILogger<VoucherGrantCampaignResultController> _logger;
    private readonly IStringLocalizer _localizer;
    private readonly IVoucherGrantCampaignResultService _resultService;
    private readonly IVoucherGrantCampaignService _campaignService;
    private readonly IUserService _userService;
    private readonly IUserVoucherService _userVoucherService;

    /// <summary>
    /// Khởi tạo controller tra cứu kết quả cấp voucher.
    /// </summary>
    public VoucherGrantCampaignResultController(
        ILogger<VoucherGrantCampaignResultController> logger,
        IStringLocalizerFactory stringLocalizerFactory,
        IVoucherGrantCampaignResultService resultService,
        IVoucherGrantCampaignService campaignService,
        IUserService userService,
        IUserVoucherService userVoucherService)
    {
        _logger = logger;
        _localizer = stringLocalizerFactory.Create(
            "VoucherGrantCampaignResultController",
            "Presentation.SystemManagement.API");
        _resultService = resultService;
        _campaignService = campaignService;
        _userService = userService;
        _userVoucherService = userVoucherService;
    }

    /// <summary>
    /// Lấy một kết quả theo khóa ghép campaign và user.
    /// </summary>
    [HttpGet("{campaignId:int}/{userId}")]
    public IActionResult GetById(int campaignId, string userId)
    {
        try
        {
            if (campaignId <= 0 || string.IsNullOrWhiteSpace(userId))
            {
                return BadRequest(_localizer["invalid_request"].Value);
            }

            var campaign = GetCampaign(campaignId);
            if (campaign == null)
            {
                return NotFound(_localizer["voucher_grant_campaign_not_found"].Value);
            }

            var result = _resultService
                .GetMany(x => x.CampaignId == campaignId && x.UserId == userId.Trim())
                .AsNoTracking()
                .FirstOrDefault();
            if (result == null)
            {
                return NotFound(_localizer["voucher_grant_result_not_found"].Value);
            }

            return Ok(MapResults(campaign, [result]).Single());
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Error occurred while fetching voucher grant campaign result {CampaignId}/{UserId}",
                campaignId,
                userId);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Phân trang kết quả trong một campaign.
    /// </summary>
    [HttpPost("[action]")]
    public IActionResult Pagination([FromBody] VoucherGrantCampaignResultPagingRequest request)
    {
        try
        {
            if (request == null || request.CampaignId <= 0)
            {
                return BadRequest(_localizer["invalid_request"].Value);
            }

            var campaign = GetCampaign(request.CampaignId);
            if (campaign == null)
            {
                return NotFound(_localizer["voucher_grant_campaign_not_found"].Value);
            }

            var userId = request.UserId?.Trim();
            var records = _resultService
                .GetMany(x => x.CampaignId == request.CampaignId
                    && (string.IsNullOrEmpty(userId) || x.UserId == userId)
                    && (!request.Status.HasValue || x.Status == request.Status.Value))
                .AsNoTracking()
                .OrderByDescending(x => x.ProcessedAt)
                .ThenBy(x => x.UserId)
                .ToList();

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                var users = LoadUsers(records);
                records = records
                    .Where(x => MatchesKeyword(x, users, keyword))
                    .ToList();
            }

            var pageNumber = Math.Max(1, request.PageNumber);
            var totalRecords = records.Count;
            var page = records
                .Skip((pageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            return Ok(new PagingResponse<VoucherGrantCampaignResultVM>
            {
                PageNumber = pageNumber,
                TotalRecords = totalRecords,
                Records = MapResults(campaign, page)
            });
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Error occurred while paging voucher grant campaign results for campaign {CampaignId}",
                request?.CampaignId);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    /// <summary>
    /// Lấy thống kê trạng thái kết quả của một campaign.
    /// </summary>
    [HttpGet("summary/{campaignId:int}")]
    public IActionResult Summary(int campaignId)
    {
        try
        {
            if (campaignId <= 0)
            {
                return BadRequest(_localizer["invalid_request"].Value);
            }

            if (GetCampaign(campaignId) == null)
            {
                return NotFound(_localizer["voucher_grant_campaign_not_found"].Value);
            }

            var statuses = _resultService
                .GetMany(x => x.CampaignId == campaignId)
                .AsNoTracking()
                .Select(x => x.Status)
                .ToList();
            return Ok(VoucherGrantCampaignResultMapper.BuildSummary(statuses));
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Error occurred while summarizing voucher grant campaign results for campaign {CampaignId}",
                campaignId);
            return StatusCode(500, _localizer["internal_server_error"].Value);
        }
    }

    private VoucherGrantCampaign? GetCampaign(int campaignId)
        => _campaignService
            .GetMany(x => x.Id == campaignId && x.Status != GeneralStatus.Deleted)
            .AsNoTracking()
            .FirstOrDefault();

    private List<VoucherGrantCampaignResultVM> MapResults(
        VoucherGrantCampaign campaign,
        IReadOnlyCollection<VoucherGrantCampaignResult> results)
    {
        if (results.Count == 0)
        {
            return [];
        }

        var userIds = results
            .Select(x => x.UserId)
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var users = _userService
            .GetMany(x => userIds.Contains(x.Id))
            .AsNoTracking()
            .ToDictionary(x => x.Id, StringComparer.Ordinal);
        var grants = _userVoucherService
            .GetMany(x => x.VoucherId == campaign.VoucherId && userIds.Contains(x.UserId),
                query => query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id))
            .AsNoTracking()
            .ToList()
            .GroupBy(x => x.UserId, StringComparer.Ordinal)
            .ToDictionary(x => x.Key, x => x.First(), StringComparer.Ordinal);

        return results
            .Select(x => VoucherGrantCampaignResultMapper.MapResult(x, users, grants))
            .ToList();
    }

    private Dictionary<string, ApplicationUser> LoadUsers(
        IEnumerable<VoucherGrantCampaignResult> results)
    {
        var userIds = results
            .Select(x => x.UserId)
            .Distinct(StringComparer.Ordinal)
            .ToList();
        return userIds.Count == 0
            ? new Dictionary<string, ApplicationUser>(StringComparer.Ordinal)
            : _userService
                .GetMany(x => userIds.Contains(x.Id))
                .AsNoTracking()
                .ToDictionary(x => x.Id, StringComparer.Ordinal);
    }

    private static bool MatchesKeyword(
        VoucherGrantCampaignResult result,
        IReadOnlyDictionary<string, ApplicationUser> users,
        string keyword)
    {
        users.TryGetValue(result.UserId, out var user);
        return VietnameseStringHelper.ContainsNormalized(result.UserId, keyword)
            || VietnameseStringHelper.ContainsNormalized(result.ReasonCode, keyword)
            || VietnameseStringHelper.ContainsNormalized(user?.UserName, keyword)
            || VietnameseStringHelper.ContainsNormalized(user?.Email, keyword)
            || VietnameseStringHelper.ContainsNormalized(user?.FullName, keyword);
    }
}
