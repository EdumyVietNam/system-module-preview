using Presentation.Context.ViewModels;
using Presentation.Common.Constants;
using Presentation.Models;

namespace Presentation.SystemManagement.API.Helpers;

/// <summary>
/// Dựng các response dùng chung cho kết quả cấp voucher.
/// </summary>
internal static class VoucherGrantCampaignResultMapper
{
    /// <summary>
    /// Tính thống kê theo trạng thái kết quả.
    /// </summary>
    public static VoucherGrantCampaignResultSummaryVM BuildSummary(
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
    /// Chuyển một entity kết quả sang response an toàn cho API quản trị.
    /// </summary>
    public static VoucherGrantCampaignResultVM MapResult(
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
}
