using Presentation.Models;
using Presentation.Common.Constants;
using Presentation.Context.ViewModels;
using Presentation.Repository.Interfaces;
using Presentation.Services.Interfaces;

namespace Presentation.Services.Services
{
    /// <summary>
    /// Triển khai các thao tác truy vấn và quản trị voucher.
    /// </summary>
    public class VoucherService : EntityServices<Voucher>, IVoucherService
    {
        /// <summary>
        /// Service thao tác với quyền voucher của user.
        /// </summary>
        private readonly IUserVoucherService _userVoucherService;
        /// <summary>
        /// Service đọc ledger reservation và usage của voucher.
        /// </summary>
        private readonly IVoucherUsageService _voucherUsageService;

        /// <summary>
        /// Khởi tạo service voucher cùng các service phụ thuộc.
        /// </summary>
        /// <param name="repository">Repository voucher.</param>
        /// <param name="userVoucherService">Service quyền voucher của user.</param>
        /// <param name="voucherUsageService">Service ledger usage voucher.</param>
        public VoucherService(
            IVoucherRepository repository,
            IUserVoucherService userVoucherService,
            IVoucherUsageService voucherUsageService) : base(repository)
        {
            _userVoucherService = userVoucherService ?? throw new ArgumentNullException(nameof(userVoucherService));
            _voucherUsageService = voucherUsageService ?? throw new ArgumentNullException(nameof(voucherUsageService));
        }

        /// <summary>
        /// Thu hồi tất cả quyền chưa dùng của voucher và giữ nguyên các quyền không thể thu hồi.
        /// </summary>
        /// <param name="voucherId">Id voucher cần xử lý.</param>
        /// <param name="actorUserId">Id người thực hiện thao tác.</param>
        /// <param name="reason">Lý do thu hồi.</param>
        /// <returns>Counters kết quả thu hồi.</returns>
        public VoucherRevokeResultVM RevokeAllUserVouchers(int voucherId, string actorUserId, string? reason)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(voucherId);
            ArgumentException.ThrowIfNullOrWhiteSpace(actorUserId);

            var grants = _userVoucherService
                .GetMany(x => x.VoucherId == voucherId)
                .ToList();

            var result = new VoucherRevokeResultVM { Total = grants.Count };
            if (grants.Count == 0)
            {
                return result;
            }

            var now = DateTime.UtcNow;
            var reservedUserIds = _voucherUsageService
                .GetMany(x => x.VoucherId == voucherId
                    && x.Status == VoucherUsageStatus.Reserved
                    && (x.ReservedUntil == null || x.ReservedUntil > now))
                .Select(x => x.UserId)
                .ToHashSet(StringComparer.Ordinal);

            var revoked = new List<UserVoucher>();
            foreach (var grant in grants)
            {
                if (grant.RevokedAt.HasValue)
                {
                    result.AlreadyRevoked++;
                    continue;
                }

                if (grant.IsUsed)
                {
                    result.SkippedUsed++;
                    continue;
                }

                if (reservedUserIds.Contains(grant.UserId))
                {
                    result.SkippedReserved++;
                    continue;
                }

                grant.RevokedAt = now;
                grant.RevokedBy = actorUserId;
                grant.RevokeReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();
                revoked.Add(grant);
            }

            if (revoked.Count > 0)
            {
                _userVoucherService.Update(revoked);
                _userVoucherService.SaveChanges();
            }

            result.Revoked = revoked.Count;
            return result;
        }
    }
}
