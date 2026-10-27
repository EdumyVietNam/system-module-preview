using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Presentation.Common.Constants;
using Presentation.Services.Exceptions;
using Presentation.Services.Interfaces;

namespace Presentation.SystemManagement.API.Controllers;

/// <summary>
/// Controller điều phối cấp voucher hàng loạt theo campaign.
/// </summary>
[ApiController]
[Route("[controller]")]
public sealed class UserVoucherController : ControllerBase
{
    /// <summary>Logger của controller cấp voucher.</summary>
    private readonly ILogger<UserVoucherController> _logger;
    /// <summary>Localizer resource của controller.</summary>
    private readonly IStringLocalizer _localizer;
    /// <summary>Engine xử lý cấp voucher theo campaign.</summary>
    private readonly IVoucherGrantEngineService _grantEngineService;

    /// <summary>
    /// Khởi tạo controller cấp voucher.
    /// </summary>
    public UserVoucherController(
        ILogger<UserVoucherController> logger,
        IVoucherGrantEngineService grantEngineService,
        IStringLocalizerFactory stringLocalizerFactory)
    {
        _logger = logger;
        _grantEngineService = grantEngineService;
        _localizer = stringLocalizerFactory.Create("UserVoucherController", "Presentation.SystemManagement.API");
    }

    /// <summary>
    /// Đánh giá toàn bộ user và cấp voucher theo campaign trong một phiên xử lý.
    /// </summary>
    /// <param name="campaignId">Id campaign đã được cấu hình và Published.</param>
    /// <param name="cancellationToken">Token hủy request.</param>
    /// <returns>Thống kê cấp voucher theo từng trạng thái.</returns>
    [HttpPost("bulk-grants/{campaignId:int}")]
    [Authorize(Policy = AuthorizePolicies.AdminOnly)]
    public async Task<IActionResult> BulkGrantVouchersToUsers(
        int campaignId,
        CancellationToken cancellationToken)
    {
        var actorUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(actorUserId))
        {
            return Unauthorized(_localizer["voucher_grant_unauthorized"].Value);
        }

        try
        {
            var result = await _grantEngineService.ExecuteAsync(campaignId, actorUserId, cancellationToken);
            return Ok(result);
        }
        catch (VoucherGrantEngineException exception)
        {
            _logger.LogWarning(
                "Voucher grant campaign rejected. CampaignId: {CampaignId}, ErrorCode: {ErrorCode}",
                campaignId,
                exception.ErrorCode);
            return StatusCode(exception.StatusCode, _localizer[exception.ErrorCode].Value);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("Voucher grant campaign cancelled. CampaignId: {CampaignId}", campaignId);
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Voucher grant campaign failed. CampaignId: {CampaignId}", campaignId);
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                _localizer["voucher_grant_engine_unavailable"].Value);
        }
    }
}
